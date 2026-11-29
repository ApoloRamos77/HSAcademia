import React, { useState } from 'react';
import { Alert, Text, View } from 'react-native';
import { Cake, CalendarDays, Dumbbell, MapPin, Trophy } from 'lucide-react-native';
import { api, errorMessage } from '../../api/client';
import type { MobileEvent, MyCall, MyEncounter, MyTournament } from '../../api/types';
import { Badge, Banner, Button, Card, Empty, Loading, Row, Screen, SectionTitle } from '../../components/ui';
import { useApi } from '../../hooks/useApi';
import { colors, font, spacing } from '../../theme';
import { eventLabel, longDay, todayISO } from '../../utils/format';
import { useFamily } from './FamilyContext';
import StudentPicker from './StudentPicker';

export function EventIcon({ type, size = 18 }: { type: string; size?: number }) {
  if (type === 'Tournament') return <Trophy color={colors.warning} size={size} />;
  if (type === 'Birthday') return <Cake color={colors.accentDark} size={size} />;
  return <Dumbbell color={colors.primaryDark} size={size} />;
}

export const EVENT_TYPE_LABEL: Record<string, string> = { Training: 'Entrenamiento', Tournament: 'Partido', Birthday: 'Cumpleaños', Other: 'Evento' };

/** Estados de partido que la familia debe notar (programado no se muestra). */
export const MATCH_STATUS: Record<number, { text: string; tone: 'success' | 'warning' | 'danger' | 'muted' }> = {
  2: { text: 'Jugado', tone: 'muted' },
  3: { text: 'Postergado', tone: 'warning' },
  4: { text: 'Suspendido', tone: 'danger' },
  5: { text: 'W.O. a favor', tone: 'success' },
  6: { text: 'W.O. en contra', tone: 'danger' },
};

/** "Fecha 3 · citación 08:15" para la tarjeta de un partido. */
export function matchExtra(round?: string | null, callTime?: string | null) {
  const parts = [round, callTime ? `citación ${callTime}` : null].filter(Boolean);
  return parts.length ? parts.join(' · ') : null;
}

const timeOfIso = (iso?: string | null) => (iso ? iso.slice(11, 16) : null);

/** "Jugado 2-1" cuando hay marcador. */
export function matchBadgeText(status?: number | null, gf?: number | null, ga?: number | null) {
  const base = status ? MATCH_STATUS[status]?.text : undefined;
  if (!base) return undefined;
  return status === 2 && gf != null && ga != null ? `${base} ${gf}-${ga}` : base;
}

const ATTENDANCE: Record<string, { text: string; tone: 'success' | 'warning' | 'danger' | 'muted' }> = {
  present: { text: 'Asistió', tone: 'success' },
  late: { text: 'Tarde', tone: 'warning' },
  absent: { text: 'Faltó', tone: 'danger' },
  excused: { text: 'Justificado', tone: 'muted' },
};

function resultOf(e: MyEncounter): { text: string; tone: 'success' | 'warning' | 'danger' | 'muted' } | null {
  if (e.matchStatus === 5) return { text: 'Ganó (W.O.)', tone: 'success' };
  if (e.matchStatus === 6) return { text: 'Perdió (W.O.)', tone: 'danger' };
  if (e.matchStatus === 3) return { text: 'Postergado', tone: 'warning' };
  if (e.matchStatus === 4) return { text: 'Suspendido', tone: 'danger' };
  if (e.goalsFor == null || e.goalsAgainst == null) return null;
  const score = `${e.goalsFor}-${e.goalsAgainst}`;
  if (e.goalsFor > e.goalsAgainst) return { text: `Ganó ${score}`, tone: 'success' };
  if (e.goalsFor < e.goalsAgainst) return { text: `Perdió ${score}`, tone: 'danger' };
  return { text: `Empató ${score}`, tone: 'muted' };
}

function EncounterRow({ e }: { e: MyEncounter }) {
  const day = `${e.startTime.slice(8, 10)}/${e.startTime.slice(5, 7)}`;
  const att = e.attendance ? ATTENDANCE[e.attendance] : null;
  const res = resultOf(e);
  return (
    <View style={{ paddingVertical: spacing.sm, borderTopWidth: 1, borderTopColor: colors.border, gap: 4 }}>
      <Text style={[font.small, { fontWeight: '600' }]}>
        {day} {e.timePending ? '· hora por definir' : timeOfIso(e.startTime)}{e.category ? ` · ${e.category}` : ''}{e.opponent ? ` vs ${e.opponent}` : ''}
      </Text>
      {(e.round || e.location) && <Text style={font.tiny}>{[e.round, e.location].filter(Boolean).join(' · ')}</Text>}
      <Row style={{ flexWrap: 'wrap', gap: 6 }}>
        {att && <Badge tone={att.tone} text={att.text} />}
        {res && <Badge tone={res.tone} text={res.text} />}
        {e.chargeLines.map(l => <Badge key={l} tone="muted" text={l} />)}
      </Row>
    </View>
  );
}

export default function AgendaScreen() {
  const { student } = useFamily();
  const [busy, setBusy] = useState<string | null>(null);
  const [openEncounters, setOpenEncounters] = useState<string | null>(null);
  const { data, loading, refreshing, refresh, setData } = useApi(async () => {
    if (!student) return null;
    const [events, calls, tournaments] = await Promise.all([
      api.get<MobileEvent[]>('/calendar/mobile/events', { params: { categoryId: student.categoryId, studentId: student.id } }).then(r => r.data),
      api.get<MyCall[]>('/calendar/mobile/my-calls').then(r => r.data).catch(() => [] as MyCall[]),
      api.get<MyTournament[]>('/tournaments/mobile/mine', { params: { studentId: student.id } }).then(r => r.data).catch(() => [] as MyTournament[]),
    ]);
    return { events, calls, tournaments };
  }, [student?.id]);

  // La respuesta se envía una sola vez: después queda fija y solo el entrenador o la academia la corrigen.
  const send = async (call: MyCall, isConfirmed: boolean) => {
    setBusy(call.callId);
    try {
      await api.put(`/calendar/mobile/calls/${call.callId}/confirm`, { isConfirmed });
      setData(d => d && ({ ...d, calls: d.calls.map(c => (c.callId === call.callId ? { ...c, isConfirmed } : c)) }));
    } catch (e) {
      Alert.alert('No se pudo responder', errorMessage(e));
      refresh();
    } finally {
      setBusy(null);
    }
  };
  const answer = (call: MyCall, isConfirmed: boolean) => {
    Alert.alert(
      isConfirmed ? '¿Confirmas que asistirá?' : '¿Confirmas que no asistirá?',
      `${call.studentName} · ${call.title}

Una vez enviada, la respuesta no se puede cambiar desde la app. Si luego necesitas cambiarla, avisa a tu entrenador.`,
      [
        { text: 'Cancelar', style: 'cancel' },
        { text: isConfirmed ? 'Sí, asistirá' : 'Sí, no asistirá', style: isConfirmed ? 'default' : 'destructive', onPress: () => send(call, isConfirmed) },
      ],
    );
  };

  const authorize = (t: MyTournament) => {
    Alert.alert(
      `Autorizar a ${t.studentName}`,
      `${t.authorizationText ?? 'Autorizo su participación en el torneo.'}\n\nTorneo: ${t.name}`,
      [
        { text: 'Cancelar', style: 'cancel' },
        {
          text: 'Acepto',
          onPress: async () => {
            setBusy(t.tournamentId);
            try {
              await api.post(`/tournaments/mobile/${t.tournamentId}/authorize`, { studentId: t.studentId });
              setData(d => d && ({ ...d, tournaments: d.tournaments.map(x => (x.tournamentId === t.tournamentId && x.studentId === t.studentId ? { ...x, authorized: true } : x)) }));
            } catch (e) {
              Alert.alert('No se pudo autorizar', errorMessage(e));
            } finally {
              setBusy(null);
            }
          },
        },
      ],
    );
  };

  if (loading && !data) return <Loading />;
  const today = todayISO();
  const calls = (data?.calls ?? []).filter(c => c.studentId === student?.id);
  const upcoming = (data?.events ?? []).filter(e => e.date >= today).sort((a, b) => (a.date + (a.startTime ?? '')).localeCompare(b.date + (b.startTime ?? '')));
  const byDay = upcoming.reduce<Record<string, MobileEvent[]>>((acc, e) => { (acc[e.date] ||= []).push(e); return acc; }, {});
  const days = Object.keys(byDay).slice(0, 21);

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <StudentPicker />

      {(data?.tournaments ?? []).length > 0 && (
        <>
          <SectionTitle title="Torneos" />
          {(data?.tournaments ?? []).map(t => (
            <Card key={`${t.tournamentId}-${t.studentId}`}>
              <Row style={{ justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <View style={{ flex: 1 }}>
                  <Text style={font.h3}>{t.name}</Text>
                  <Text style={font.small}>{t.teamName}{t.shirtNumber != null ? ` · camiseta ${t.shirtNumber}` : ''}</Text>
                  {t.record.played > 0 && (
                    <Text style={[font.small, { fontWeight: '600' }]}>
                      {t.record.played} PJ · {t.record.won}G {t.record.drawn}E {t.record.lost}P · {t.record.points} pts
                    </Text>
                  )}
                  {t.lastResults[0] && (
                    <Text style={font.tiny}>
                      Último: {t.lastResults[0].round ? `${t.lastResults[0].round} · ` : ''}{t.lastResults[0].goalsFor}-{t.lastResults[0].goalsAgainst}
                      {t.lastResults[0].opponent ? ` vs ${t.lastResults[0].opponent}` : ''}
                    </Text>
                  )}
                  {t.nextMatch && <Text style={font.tiny}>Próximo: {t.nextMatch}</Text>}
                  {(t.encounters?.length ?? 0) > 0 && (
                    <Text style={[font.small, { color: colors.primaryDark, fontWeight: '700', marginTop: spacing.xs }]}
                      onPress={() => setOpenEncounters(o => (o === t.tournamentId ? null : t.tournamentId))}>
                      {openEncounters === t.tournamentId ? 'Ocultar mis encuentros' : `Ver mis encuentros (${t.encounters!.length})`}
                    </Text>
                  )}
                </View>
                <Trophy color={colors.warning} size={18} />
              </Row>
              {(t.tournamentChargeLines?.length ?? 0) > 0 && (
                <View style={{ marginTop: spacing.sm }}>
                  <Text style={[font.small, { fontWeight: '700' }]}>Cobros del torneo</Text>
                  <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 6, marginTop: 4 }}>
                    {t.tournamentChargeLines!.map(l => <Badge key={l} tone={/pendiente|pagó S/.test(l) ? 'warning' : 'muted'} text={l} />)}
                  </View>
                  <Text style={[font.tiny, { marginTop: 2 }]}>Los cobros de cada encuentro están en "Ver mis encuentros".</Text>
                </View>
              )}
              {t.suspendedFor && <View style={{ marginTop: spacing.sm }}><Banner tone="danger" text={`Suspendido · ${t.suspendedFor}`} /></View>}
              {t.missingDocuments.length > 0 && (
                <View style={{ marginTop: spacing.sm }}><Banner tone="warning" text={`Falta entregar: ${t.missingDocuments.join(', ')}`} /></View>
              )}
              {t.requiresAuthorization && !t.authorized && (
                <View style={{ marginTop: spacing.sm, gap: spacing.sm }}>
                  <Banner tone="info" text="La academia pide tu autorización para este torneo." />
                  <Button compact title="Leer y autorizar" loading={busy === t.tournamentId} onPress={() => authorize(t)} />
                </View>
              )}
              {t.requiresAuthorization && t.authorized && <View style={{ marginTop: spacing.sm }}><Badge tone="success" text="Autorizado" /></View>}
              {openEncounters === t.tournamentId && (
                <View style={{ marginTop: spacing.sm }}>
                  {[...(t.encounters ?? [])].reverse().map(e => <EncounterRow key={e.eventId} e={e} />)}
                </View>
              )}
            </Card>
          ))}
        </>
      )}

      {calls.length > 0 && (
        <>
          <SectionTitle title="Convocatorias" />
          {calls.map(c => (
            <Card key={c.callId}>
              <Row style={{ justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <View style={{ flex: 1 }}>
                  <Text style={font.h3}>{c.title}{c.opponent && !c.title.includes(' vs ') ? ` vs. ${c.opponent}` : ''}</Text>
                  <Text style={font.small}>{eventLabel(c.startTime)}{c.location ? ` · ${c.location}` : ''}</Text>
                  {matchExtra(c.round, timeOfIso(c.callTime)) && <Text style={[font.small, { fontWeight: '600' }]}>{matchExtra(c.round, timeOfIso(c.callTime))}</Text>}
                </View>
                {c.matchStatus && MATCH_STATUS[c.matchStatus] && <Badge tone={MATCH_STATUS[c.matchStatus].tone} text={MATCH_STATUS[c.matchStatus].text} />}
                {c.isConfirmed === true && <Badge tone="success" text="Asistirá" />}
                {c.isConfirmed === false && <Badge tone="danger" text="No asistirá" />}
                {c.isConfirmed === null && <Badge tone="warning" text="Por confirmar" />}
              </Row>
              {c.isConfirmed === null ? (
                <Row style={{ marginTop: spacing.md }}>
                  <Button compact title="Asistirá" variant="secondary" style={{ flex: 1 }}
                    loading={busy === c.callId} onPress={() => answer(c, true)} />
                  <Button compact title="No asistirá" variant="ghost" style={{ flex: 1 }}
                    disabled={busy === c.callId} onPress={() => answer(c, false)} />
                </Row>
              ) : (
                <Text style={[font.tiny, { marginTop: spacing.sm }]}>Respuesta enviada. Si necesitas cambiarla, avisa a tu entrenador.</Text>
              )}
            </Card>
          ))}
        </>
      )}

      <SectionTitle title="Próximas actividades" />
      {days.length === 0 ? (
        <Card><Empty icon={<CalendarDays color={colors.textMuted} />} text="No hay actividades programadas." /></Card>
      ) : days.map(day => (
        <View key={day} style={{ gap: spacing.sm }}>
          <Text style={[font.small, { fontWeight: '700', textTransform: 'capitalize', color: day === today ? colors.primaryDark : colors.textSecondary }]}>
            {day === today ? 'Hoy · ' : ''}{longDay(day)}
          </Text>
          {byDay[day].map(e => (
            <Card key={e.id} style={{ padding: spacing.md }}>
              <Row>
                <EventIcon type={e.type} />
                <View style={{ flex: 1 }}>
                  <Text style={font.h3}>{e.title}</Text>
                  <Text style={font.small}>
                    {EVENT_TYPE_LABEL[e.type] ?? 'Evento'}{e.startTime && !e.allDay ? ` · ${e.startTime}${e.endTime ? `–${e.endTime}` : ''}` : ''}
                  </Text>
                  {matchExtra(e.round, e.callTime) && <Text style={[font.small, { fontWeight: '600' }]}>{matchExtra(e.round, e.callTime)}</Text>}
                  {e.location && <Row style={{ marginTop: 2 }}><MapPin color={colors.textMuted} size={12} /><Text style={font.tiny}>{e.location}</Text></Row>}
                </View>
                {e.matchStatus && MATCH_STATUS[e.matchStatus] && <Badge tone={MATCH_STATUS[e.matchStatus].tone} text={matchBadgeText(e.matchStatus, e.goalsFor, e.goalsAgainst)!} />}
              </Row>
            </Card>
          ))}
        </View>
      ))}
    </Screen>
  );
}
