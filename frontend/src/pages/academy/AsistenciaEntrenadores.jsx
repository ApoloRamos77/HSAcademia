import { useCallback, useEffect, useMemo, useState } from 'react';
import { UserCheck, UserX, Clock, FileMinus, CalendarCheck, MapPin, Users, CheckCircle2, AlertTriangle, CalendarClock } from 'lucide-react';
import toast from 'react-hot-toast';
import api from '../../api/axios';
import AppLayout from '../../components/AppLayout';
import { useAuth } from '../../context/AuthContext';
import { todayISO } from '../../utils/dates';
import { StudentAvatar } from '../../components/students/StudentPhoto';
import SessionFilters, { defaultRange, dayTitle, groupByDay } from '../../components/attendance/SessionFilters';

const STATUS = [
  { value: 1, label: 'Presente', icon: UserCheck, color: '#10b981' },
  { value: 3, label: 'Tarde', icon: Clock, color: '#f59e0b' },
  { value: 2, label: 'Falta', icon: UserX, color: '#ef4444' },
  { value: 4, label: 'Justificada', icon: FileMinus, color: '#6366f1' },
];
const MONTHS = ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'];
const isReplaceable = (status) => status === 2 || status === 4;

/** Estado de la sesión para la lista: marcada, pendiente (pasó sin marcar), hoy, próxima o sin asistencia. */
const stateOf = s => s.status ? 'taken' : s.noAttendance ? 'none' : s.upcoming ? 'upcoming' : s.date === todayISO() ? 'today' : 'pending';
const STATE = {
  taken: { label: 'Marcada', icon: CheckCircle2 },
  pending: { label: 'Pendiente', icon: AlertTriangle },
  today: { label: 'Hoy · abierta', icon: CalendarClock },
  upcoming: { label: 'Próxima', icon: CalendarClock },
  none: { label: 'Sin asistencia', icon: CalendarClock },
};

/** Asistencia de entrenadores por sesión (rango de fechas, estado) y resumen mensual de sesiones dictadas. */
export default function AsistenciaEntrenadores() {
  const { user } = useAuth();
  const now = new Date();
  const [tab, setTab] = useState('mark');
  const [[from, to], setRange] = useState(defaultRange);
  const [preset, setPreset] = useState('recent');
  const [filter, setFilter] = useState('all');
  const [search, setSearch] = useState('');
  const [sessions, setSessions] = useState([]);
  const [trainers, setTrainers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [savingId, setSavingId] = useState(null);
  const [year, setYear] = useState(now.getFullYear());
  const [month, setMonth] = useState(now.getMonth() + 1);
  const [report, setReport] = useState([]);

  const isAdmin = user?.role === 'AcademyAdmin';
  const selectable = trainers.filter(t => isAdmin || t.id !== user?.userId);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const [s, t] = await Promise.all([
        api.get('/staff-attendance/sessions', { params: { from, to } }),
        api.get('/staff-attendance/trainers'),
      ]);
      setSessions(s.data);
      setTrainers(t.data);
    } catch (err) {
      toast.error(err.response?.data?.message || 'No se pudieron cargar las sesiones.');
    } finally { setLoading(false); }
  }, [from, to]);

  useEffect(() => { if (tab === 'mark') load(); }, [tab, load]);

  useEffect(() => {
    if (tab !== 'report') return;
    api.get('/staff-attendance/report', { params: { year, month } })
      .then(r => setReport(r.data))
      .catch(err => toast.error(err.response?.data?.message || 'No se pudo cargar el reporte.'));
  }, [tab, year, month]);

  const save = async (session, patch) => {
    const next = { status: session.status, staffId: session.staffId, substituteStaffId: session.substituteStaffId, ...patch };
    if (!next.status) return;
    setSavingId(session.eventId);
    try {
      await api.post('/staff-attendance/sessions', {
        records: [{
          eventId: session.eventId,
          status: next.status,
          staffId: next.staffId || null,
          substituteStaffId: isReplaceable(next.status) ? next.substituteStaffId || null : null,
          notes: session.notes || null,
        }],
      });
      await load();
    } catch (err) {
      toast.error(err.response?.data?.message || 'No se pudo guardar.');
    } finally { setSavingId(null); }
  };

  const searched = useMemo(() => {
    const q = search.trim().toLowerCase();
    return q ? sessions.filter(s => `${s.title} ${s.categoryName} ${s.staffName || ''}`.toLowerCase().includes(q)) : sessions;
  }, [sessions, search]);
  const count = k => searched.filter(s => stateOf(s) === k).length;
  const statuses = [
    { key: 'all', label: 'Todas', count: searched.length },
    { key: 'pending', label: 'Pendientes', count: count('pending'), pending: true },
    { key: 'today', label: 'Hoy', count: count('today') },
    { key: 'taken', label: 'Marcadas', count: count('taken') },
    { key: 'upcoming', label: 'Próximas', count: count('upcoming') },
  ];
  const visible = filter === 'all' ? searched : searched.filter(s => stateOf(s) === filter);

  return (
    <AppLayout title="Asistencia de entrenadores">
      <div className="att-page">
        <div className="att-head">
          <div>
            <h2 className="page-title"><CalendarCheck size={24} /> Asistencia de entrenadores</h2>
            <p>Registra quién dictó cada sesión. Cada marca se guarda al tocarla.</p>
          </div>
        </div>

        <div className="tabs" style={{ maxWidth: 400 }}>
          <button className={`tab-pill ${tab === 'mark' ? 'active' : ''}`} onClick={() => setTab('mark')}>Sesiones</button>
          <button className={`tab-pill ${tab === 'report' ? 'active' : ''}`} onClick={() => setTab('report')}>Resumen mensual</button>
        </div>

        {tab === 'mark' ? (
          <>
            <SessionFilters from={from} to={to} preset={preset} onRange={(f, t, p) => { setRange([f, t]); setPreset(p); }}
              statuses={statuses} status={filter} onStatus={setFilter}>
              <div className="form-group">
                <label>Buscar</label>
                <input className="form-control" placeholder="Sesión, categoría o entrenador" value={search} onChange={e => setSearch(e.target.value)} />
              </div>
            </SessionFilters>

            {loading ? (
              <div className="card att-empty"><div className="spinner" style={{ margin: '0 auto' }} /></div>
            ) : visible.length === 0 ? (
              <div className="card att-empty">{sessions.length === 0 ? 'No hay sesiones en tus categorías para este rango.' : 'Ninguna sesión coincide con los filtros.'}</div>
            ) : groupByDay(visible).map(g => (
              <div className="att-day" key={g.date}>
                <div className="att-day-title">{dayTitle(g.date)} {g.date === todayISO() && <span className="att-today-tag">Hoy</span>}</div>
                {g.items.map(s => {
                  const state = stateOf(s);
                  const st = STATE[state];
                  const Icon = st.icon;
                  const disabled = !!s.blockedReason || savingId === s.eventId;
                  return (
                    <div key={s.eventId} className={`att-session s-${state}`} style={{ gridTemplateColumns: 'none', display: 'block' }}>
                      <div className="att-staff-row">
                        <div className="att-time"><strong>{s.startTime}</strong></div>
                        <div className="att-info">
                          <div style={{ display: 'flex', justifyContent: 'space-between', gap: 10, flexWrap: 'wrap' }}>
                            <div className="att-title">{s.title}</div>
                            <span className={`att-badge s-${state}`}><Icon size={13} /> {st.label}</span>
                          </div>
                          <div className="att-meta">
                            {s.categoryName && <span><Users size={13} /> {s.categoryName}</span>}
                            {s.headquarterName && s.headquarterName !== '-' && <span><MapPin size={13} /> {s.headquarterName}</span>}
                          </div>
                          {s.blockedReason && <div style={{ fontSize: 12, color: '#b45309', marginTop: 6 }}>{s.blockedReason}</div>}
                          <div className="att-staff-controls">
                            {s.staffName ? (
                              <div className="flex items-center gap-2" style={{ minWidth: 0 }}>
                                <StudentAvatar photoUrl={s.staffAvatarUrl} firstName={s.staffName.split(' ')[0]} lastName={s.staffName.split(' ').slice(1).join(' ')} size={30} />
                                <span style={{ fontWeight: 600, fontSize: 14 }}>{s.staffName}</span>
                              </div>
                            ) : (
                              <select className="form-control" disabled={disabled} value="" aria-label="Quién dictó la sesión"
                                onChange={e => e.target.value && save(s, { staffId: e.target.value, status: s.status || 1 })}>
                                <option value="">¿Quién dictó?</option>
                                {selectable.map(t => <option key={t.id} value={t.id}>{t.name}</option>)}
                              </select>
                            )}
                            <div className="att-marks">
                              {STATUS.map(b => {
                                const BIcon = b.icon;
                                return (
                                  <button key={b.value} type="button" title={b.label} aria-label={b.label} aria-pressed={s.status === b.value}
                                    disabled={disabled || !s.staffId} className={`att-mark ${s.status === b.value ? 'active' : ''}`} style={{ '--mark-color': b.color }}
                                    onClick={() => save(s, { status: b.value })}>
                                    <BIcon size={15} /><span>{b.label}</span>
                                  </button>
                                );
                              })}
                            </div>
                            {isReplaceable(s.status) && (
                              <select className="form-control" disabled={disabled} value={s.substituteStaffId || ''} aria-label="Reemplazo"
                                onChange={e => save(s, { substituteStaffId: e.target.value })}>
                                <option value="">Sin reemplazo</option>
                                {selectable.filter(t => t.id !== s.staffId).map(t => <option key={t.id} value={t.id}>{t.name}</option>)}
                              </select>
                            )}
                          </div>
                          {s.markedByName && <div style={{ fontSize: 11.5, color: 'var(--text-muted)', marginTop: 6 }}>Marcó {s.markedByName}</div>}
                        </div>
                      </div>
                    </div>
                  );
                })}
              </div>
            ))}
          </>
        ) : (
          <>
            <div className="card">
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(130px, 200px))', gap: 12 }}>
                <div className="form-group" style={{ marginBottom: 0 }}>
                  <label>Mes</label>
                  <select className="form-control" value={month} onChange={e => setMonth(parseInt(e.target.value, 10))}>
                    {MONTHS.map((m, i) => <option key={m} value={i + 1}>{m}</option>)}
                  </select>
                </div>
                <div className="form-group" style={{ marginBottom: 0 }}>
                  <label>Año</label>
                  <input type="number" className="form-control" value={year} onChange={e => setYear(parseInt(e.target.value, 10) || now.getFullYear())} />
                </div>
              </div>
            </div>
            <div className="card">
              {report.length === 0 ? (
                <p style={{ color: 'var(--text-muted)' }}>Sin sesiones en este mes.</p>
              ) : (
                <div className="table-wrap">
                  <table>
                    <thead><tr><th>Entrenador</th><th>Programadas</th><th>Dictadas</th><th>Tardanzas</th><th>Faltas</th><th>Justificadas</th><th>Reemplazos hechos</th><th>Sin marcar</th></tr></thead>
                    <tbody>
                      {report.map(r => (
                        <tr key={r.staffId}>
                          <td style={{ fontWeight: 600 }}>{r.name}</td>
                          <td>{r.programmed}</td><td><strong>{r.dictated}</strong></td><td>{r.late}</td><td>{r.absent}</td><td>{r.excused}</td><td>{r.substitutions}</td><td>{r.unmarked}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
              <p style={{ fontSize: 12, color: 'var(--text-muted)', marginTop: 8 }}>Dictadas incluye los reemplazos. Solo cuenta sesiones ya iniciadas.</p>
            </div>
          </>
        )}
      </div>
    </AppLayout>
  );
}
