import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { Alert, Pressable, StyleSheet, Text, View } from 'react-native';
import { Minus, Plus } from 'lucide-react-native';
import { api, errorMessage } from '../../api/client';
import type { EncounterFinance, MatchResult } from '../../api/types';
import { useAuth } from '../../auth/AuthContext';
import { money } from '../../utils/format';
import { Badge, Banner, Button, Card, Chips, Empty, Loading, Row, Screen, SectionTitle } from '../../components/ui';
import { colors, font, radius, spacing } from '../../theme';

type Player = MatchResult['players'][number];
type PayFilter = 'pending' | 'paid' | 'all';
type Payer = { studentId: string; studentName: string; fees: string[]; amount: number; paid: number; debtIds: string[] };

// Marca de la lista de asistencia del partido (la misma que se ve en la web).
const ATTENDANCE: Record<number, { text: string; tone: 'success' | 'warning' | 'danger' | 'info' }> = {
  1: { text: 'Presente', tone: 'success' },
  3: { text: 'Tarde', tone: 'warning' },
  2: { text: 'Falta', tone: 'danger' },
  4: { text: 'Justificado', tone: 'info' },
};

function Stepper({ value, onChange, min = 0, max = 99, label }: { value: number; onChange: (v: number) => void; min?: number; max?: number; label: string }) {
  return (
    <View style={{ alignItems: 'center', gap: 2 }}>
      <Text style={font.tiny}>{label}</Text>
      <Row style={{ gap: 4 }}>
        <Pressable style={styles.step} onPress={() => onChange(Math.max(min, value - 1))} accessibilityLabel={`Restar ${label}`} hitSlop={4}><Minus size={16} color={colors.primaryDark} /></Pressable>
        <Text style={styles.stepValue}>{value}</Text>
        <Pressable style={styles.step} onPress={() => onChange(Math.min(max, value + 1))} accessibilityLabel={`Sumar ${label}`} hitSlop={4}><Plus size={16} color={colors.primaryDark} /></Pressable>
      </Row>
    </View>
  );
}

/** Resultado del partido y estadística por jugador, cargados desde el celular al terminar el encuentro. */
export default function MatchScreen({ route, navigation }: any) {
  const { eventId } = route.params;
  const [data, setData] = useState<MatchResult | null>(null);
  const [gf, setGf] = useState(0);
  const [ga, setGa] = useState(0);
  const [players, setPlayers] = useState<Player[]>([]);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  // Cobros y gastos del encuentro. Solo encuentros de torneo y con permiso. Lista de los que asistieron (a quienes se
  // cobra) con "Cobrar": abre Cobrar con solo las deudas de este encuentro marcadas. Al volver se actualiza.
  const { can } = useAuth();
  const canCollect = can('collections.collect');
  const [finance, setFinance] = useState<EncounterFinance | null>(null);
  const [payFilter, setPayFilter] = useState<PayFilter>('pending');
  const loadFinance = useCallback(() => {
    if (!can('collections.view')) return;
    api.get<EncounterFinance>(`/tournaments/matches/${eventId}/finance`).then(r => setFinance(r.data)).catch(() => setFinance(null));
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [eventId]);
  useEffect(() => {
    loadFinance();
    return navigation.addListener('focus', loadFinance);
  }, [navigation, loadFinance]);
  const payers = useMemo(() => {
    const map = new Map<string, Payer>();
    (finance?.charges ?? []).filter(c => c.status === 1).forEach(c => {
      const p = map.get(c.studentId) ?? { studentId: c.studentId, studentName: c.studentName, fees: [], amount: 0, paid: 0, debtIds: [] };
      p.fees.push(c.feeName);
      p.amount += c.amount;
      p.paid += Math.min(c.amount, c.amountPaid);
      if (!c.isPaid && c.paymentRecordId) p.debtIds.push(c.paymentRecordId);
      map.set(c.studentId, p);
    });
    return [...map.values()].sort((a, b) => a.studentName.localeCompare(b.studentName));
  }, [finance]);
  const owes = (p: Payer) => p.amount - p.paid > 0.004;
  const shownPayers = payers.filter(p => payFilter === 'all' || (payFilter === 'pending' ? owes(p) : !owes(p)));
  const collect = (p: Payer) => navigation.navigate('FieldPayment', {
    student: { id: p.studentId, firstName: p.studentName, lastName: '' },
    debtIds: p.debtIds,
  });

  useEffect(() => {
    navigation.setOptions({ title: route.params.title ?? 'Partido' });
    api.get<MatchResult>(`/sports/matches/${eventId}`).then(r => {
      setData(r.data);
      setGf(r.data.goalsFor ?? 0);
      setGa(r.data.goalsAgainst ?? 0);
      setPlayers(r.data.players);
    }).catch(e => setError(errorMessage(e)));
  }, [eventId, navigation, route.params.title]);

  const update = (id: string, patch: Partial<Player>) => setPlayers(ps => ps.map(p => (p.studentId === id ? { ...p, ...patch } : p)));

  const save = async () => {
    setSaving(true);
    setError(null);
    try {
      await api.put(`/sports/matches/${eventId}`, {
        goalsFor: gf, goalsAgainst: ga,
        players: players.filter(p => p.played).map(p => ({
          studentId: p.studentId, isStarter: p.isStarter, minutes: p.minutes, goals: p.goals, assists: p.assists,
          yellowCards: p.yellowCards, redCards: p.redCards, rating: p.rating ?? null,
        })),
      });
      Alert.alert('Resultado guardado', 'Las estadísticas ya se ven en la ficha de cada jugador.');
      navigation.goBack();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  };

  if (!data && !error) return <Loading />;

  return (
    <Screen>
      {error && <Banner tone="danger" text={error} />}
      {data && (
        <>
          <Card>
            <Text style={[font.small, { textAlign: 'center' }]}>{data.opponent ? `vs. ${data.opponent}` : 'Marcador'}</Text>
            <Row style={{ justifyContent: 'space-around', marginTop: spacing.sm }}>
              <Stepper label="A favor" value={gf} onChange={setGf} />
              <Text style={{ fontSize: 28, fontWeight: '700', color: colors.text }}>{gf} - {ga}</Text>
              <Stepper label="En contra" value={ga} onChange={setGa} />
            </Row>
          </Card>
          {finance && (
            <Card>
              <Text style={font.h3}>Cobros del encuentro</Text>
              {finance.lines.length === 0 ? (
                <Text style={[font.small, { marginTop: 4 }]}>Aún no hay cobros: se generan al tomar la lista.</Text>
              ) : finance.lines.map(l => (
                <Text key={l.feeName} style={[font.body, { marginTop: 4 }]}>{l.feeName}: {l.count} jugador(es) · cargado {money(l.charged)}</Text>
              ))}
              <Row style={{ justifyContent: 'space-between', marginTop: spacing.sm, flexWrap: 'wrap', gap: spacing.sm }}>
                <Text style={font.small}>Cobrado <Text style={{ fontWeight: '700', color: colors.success }}>{money(finance.collected)}</Text></Text>
                <Text style={font.small}>Por cobrar <Text style={{ fontWeight: '700', color: colors.warning }}>{money(finance.pending)}</Text></Text>
                <Text style={font.small}>Gastos <Text style={{ fontWeight: '700' }}>{money(finance.expenses)}</Text></Text>
              </Row>
              {payers.length > 0 && (
                <View style={{ marginTop: spacing.sm }}>
                  <Text style={font.tiny}>Asistieron {payers.length}{finance.notCharged > 0 ? ` · sin cobro ${finance.notCharged} (faltó o exonerado)` : ''}</Text>
                  <Chips<PayFilter> value={payFilter} onChange={setPayFilter} options={[
                    { value: 'pending', label: `Por cobrar (${payers.filter(owes).length})` },
                    { value: 'paid', label: `Pagados (${payers.filter(p => !owes(p)).length})` },
                    { value: 'all', label: `Todos (${payers.length})` },
                  ]} />
                  {shownPayers.length === 0 ? (
                    <Text style={[font.small, { marginTop: 4 }]}>{payFilter === 'pending' ? 'Todos pagaron este encuentro.' : 'Nadie en esta lista.'}</Text>
                  ) : shownPayers.map(p => (
                    <Row key={p.studentId} style={styles.payer}>
                      <View style={{ flex: 1 }}>
                        <Text style={[font.body, { fontWeight: '600' }]}>{p.studentName}</Text>
                        <Text style={font.tiny}>{p.fees.join(' · ')} · {money(p.amount)}{p.paid > 0 && owes(p) ? ` · abonó ${money(p.paid)}` : ''}</Text>
                      </View>
                      {!owes(p) ? <Badge tone="success" text="Pagado" />
                        : canCollect && p.debtIds.length > 0
                          ? <Button compact title={`Cobrar ${money(p.amount - p.paid)}`} onPress={() => collect(p)} />
                          : <Badge tone="warning" text={`Debe ${money(p.amount - p.paid)}`} />}
                    </Row>
                  ))}
                </View>
              )}
              {(finance.expenseItems ?? []).length > 0 && (
                <Text style={[font.tiny, { marginTop: 4 }]}>Gastos: {finance.expenseItems!.map(e => `${e.description} ${money(e.amount)}`).join(' · ')}</Text>
              )}
              <Text style={[font.tiny, { marginTop: 4 }]}>Resultado del encuentro: {money(finance.result)}</Text>
            </Card>
          )}

          <SectionTitle title="Jugadores" />
          {data.attendanceTaken ? (
            <Text style={font.small}>
              Asistencia: {players.filter(p => p.attendanceStatus === 1 || p.attendanceStatus === 3).length} llegaron · {players.filter(p => p.attendanceStatus === 2).length} faltaron
              {players.some(p => !p.attendanceStatus) ? ` · ${players.filter(p => !p.attendanceStatus).length} sin marcar` : ''}
            </Text>
          ) : (
            <Text style={font.small}>Aún no se tomó la lista de este partido.</Text>
          )}
          {!data.resultSaved && data.attendanceTaken && (
            <Banner tone="info" text='Resultado sin guardar: marcamos "Jugó" a quienes llegaron según la lista. Ajusta y toca "Guardar resultado".' />
          )}
          {players.length === 0 ? <Card><Empty text="No hay jugadores convocados." /></Card> : players.map(p => (
            <Card key={p.studentId} style={{ padding: spacing.md, opacity: p.played ? 1 : 0.65 }}>
              <Pressable onPress={() => update(p.studentId, { played: !p.played, minutes: !p.played && p.minutes === 0 ? 60 : p.minutes })}>
                <Row style={{ justifyContent: 'space-between' }}>
                  <View style={{ flex: 1 }}>
                    <Text style={font.h3}>{p.studentName}</Text>
                    <Text style={font.tiny}>{p.category}{p.called ? ' · convocado' : ''}</Text>
                    {data.attendanceTaken && (
                      <View style={{ marginTop: 4, alignSelf: 'flex-start' }}>
                        {p.attendanceStatus && ATTENDANCE[p.attendanceStatus]
                          ? <Badge tone={ATTENDANCE[p.attendanceStatus].tone} text={ATTENDANCE[p.attendanceStatus].text} />
                          : <Badge tone="muted" text="Sin marcar" />}
                      </View>
                    )}
                  </View>
                  <View style={[styles.toggle, p.played && { backgroundColor: colors.accentDark, borderColor: colors.accentDark }]}>
                    <Text style={[styles.toggleText, p.played && { color: colors.white }]}>{p.played ? 'Jugó' : 'No jugó'}</Text>
                  </View>
                </Row>
              </Pressable>
              {p.played && (
                <View style={{ marginTop: spacing.md, gap: spacing.sm }}>
                  <Row style={{ justifyContent: 'space-between' }}>
                    <Stepper label="Min" value={p.minutes} max={200} onChange={v => update(p.studentId, { minutes: v })} />
                    <Stepper label="Goles" value={p.goals} onChange={v => update(p.studentId, { goals: v })} />
                    <Stepper label="Asist." value={p.assists} onChange={v => update(p.studentId, { assists: v })} />
                  </Row>
                  <Row style={{ justifyContent: 'space-between' }}>
                    <Pressable onPress={() => update(p.studentId, { isStarter: !p.isStarter })} style={[styles.toggle, p.isStarter && { backgroundColor: colors.primaryDark, borderColor: colors.primaryDark }]}>
                      <Text style={[styles.toggleText, p.isStarter && { color: colors.white }]}>Titular</Text>
                    </Pressable>
                    <Stepper label="TA" value={p.yellowCards} max={2} onChange={v => update(p.studentId, { yellowCards: v })} />
                    <Stepper label="TR" value={p.redCards} max={1} onChange={v => update(p.studentId, { redCards: v })} />
                    <Stepper label="Nota" value={p.rating ?? 0} max={10} onChange={v => update(p.studentId, { rating: v === 0 ? null : v })} />
                  </Row>
                </View>
              )}
            </Card>
          ))}
          <Button title="Guardar resultado" onPress={save} loading={saving} />
        </>
      )}
    </Screen>
  );
}

const styles = StyleSheet.create({
  payer: { paddingVertical: spacing.sm, borderTopWidth: StyleSheet.hairlineWidth, borderTopColor: colors.border, gap: spacing.sm },
  step: { width: 32, height: 32, borderRadius: radius.sm, borderWidth: 1, borderColor: colors.border, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.primaryLight },
  stepValue: { minWidth: 24, textAlign: 'center', fontSize: 16, fontWeight: '700', color: colors.text },
  toggle: { paddingHorizontal: 12, paddingVertical: 6, borderRadius: radius.pill, borderWidth: 1, borderColor: colors.border, alignSelf: 'center' },
  toggleText: { fontSize: 13, fontWeight: '700', color: colors.textSecondary },
});
