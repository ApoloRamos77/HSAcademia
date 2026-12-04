import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import toast from 'react-hot-toast';
import {
  CalendarCheck, BarChart2, UserCheck, UserX, Clock, FileMinus, MapPin, Users, User,
  CheckCircle2, AlertTriangle, Lock, CalendarClock, Search, X, Save, Trophy
} from 'lucide-react';
import api from '../../api/axios';
import AppLayout from '../../components/AppLayout';
import { useAuth } from '../../context/AuthContext';
import CheckoutModal from '../../components/finances/CheckoutModal';
import { StudentAvatar } from '../../components/students/StudentPhoto';
import SessionFilters, { defaultRange, dayTitle, groupByDay } from '../../components/attendance/SessionFilters';
import { todayISO } from '../../utils/dates';

const MARKS = [
  { value: 1, label: 'Presente', icon: UserCheck, color: '#10b981' },
  { value: 3, label: 'Tarde', icon: Clock, color: '#f59e0b' },
  { value: 2, label: 'Falta', icon: UserX, color: '#ef4444' },
  { value: 4, label: 'Justificado', icon: FileMinus, color: '#6366f1' },
];

export const SESSION_STATUS = {
  taken: { label: 'Tomada', icon: CheckCircle2 },
  pending: { label: 'Pendiente', icon: AlertTriangle },
  today: { label: 'Hoy · abierta', icon: CalendarClock },
  upcoming: { label: 'Próxima', icon: CalendarClock },
  closed: { label: 'Cerrada', icon: Lock },
  none: { label: 'Sin asistencia', icon: CalendarClock },
};

/** Asistencia de alumnos por sesión del calendario: lista con rango de fechas y estado, y hoja para marcar. */
export default function Asistencia() {
  const navigate = useNavigate();
  const [[from, to], setRange] = useState(defaultRange);
  const [preset, setPreset] = useState('recent');
  const [sede, setSede] = useState('');
  const [category, setCategory] = useState('');
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState('all');
  const [sessions, setSessions] = useState([]);
  const [categories, setCategories] = useState([]);
  const [sedes, setSedes] = useState([]);
  const [loading, setLoading] = useState(true);
  const [open, setOpen] = useState(null); // sesión abierta en la hoja

  useEffect(() => {
    Promise.all([api.get('/academy-config/categories'), api.get('/academy-config/headquarters')])
      .then(([c, h]) => { setCategories(c.data); setSedes(h.data); })
      .catch(() => {});
  }, []);

  // silent: actualiza la lista (por ejemplo, tras guardar) sin mostrar el indicador de carga.
  const load = useCallback(async (silent = false) => {
    if (silent !== true) setLoading(true);
    try {
      const params = { from, to };
      if (sede) params.headquarterId = sede;
      if (category) params.categoryId = category;
      setSessions((await api.get('/attendance/sessions', { params })).data);
    } catch (err) {
      toast.error(err.response?.data?.message || 'No se pudieron cargar las sesiones.');
    } finally { setLoading(false); }
  }, [from, to, sede, category]);

  useEffect(() => { load(); }, [load]);

  const searched = useMemo(() => {
    const q = search.trim().toLowerCase();
    return q ? sessions.filter(s => `${s.title} ${s.categoryName} ${s.teacherName || ''}`.toLowerCase().includes(q)) : sessions;
  }, [sessions, search]);

  const counts = useMemo(() => ({
    all: searched.length,
    pending: searched.filter(s => s.status === 'pending').length,
    today: searched.filter(s => s.status === 'today').length,
    taken: searched.filter(s => s.status === 'taken' || s.status === 'closed').length,
    upcoming: searched.filter(s => s.status === 'upcoming').length,
  }), [searched]);

  const visible = useMemo(() => searched.filter(s =>
    status === 'all' ? true : status === 'taken' ? (s.status === 'taken' || s.status === 'closed') : s.status === status), [searched, status]);

  const statuses = [
    { key: 'all', label: 'Todas', count: counts.all },
    { key: 'pending', label: 'Pendientes', count: counts.pending, pending: true },
    { key: 'today', label: 'Hoy', count: counts.today },
    { key: 'taken', label: 'Tomadas', count: counts.taken },
    { key: 'upcoming', label: 'Próximas', count: counts.upcoming },
  ];

  return (
    <AppLayout title="Asistencia">
      <div className="att-page">
        <div className="att-head">
          <div>
            <h2 className="page-title"><CalendarCheck size={24} /> Asistencia de alumnos</h2>
            <p>Elige una sesión del calendario para tomar o revisar su asistencia.</p>
          </div>
          <button className="btn btn-ghost btn-sm" onClick={() => navigate('/academy/asistencia-metricas')} style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
            <BarChart2 size={15} /> Ver métricas
          </button>
        </div>

        <SessionFilters from={from} to={to} preset={preset}
          onRange={(f, t, p) => { setRange([f, t]); setPreset(p); }}
          statuses={statuses} status={status} onStatus={setStatus}>
          <div className="form-group">
            <label>Sede</label>
            <select className="form-control" value={sede} onChange={e => setSede(e.target.value)}>
              <option value="">Todas las sedes</option>
              {sedes.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>
          </div>
          <div className="form-group">
            <label>Categoría</label>
            <select className="form-control" value={category} onChange={e => setCategory(e.target.value)}>
              <option value="">Todas las categorías</option>
              {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </div>
          <div className="form-group">
            <label>Buscar</label>
            <input className="form-control" placeholder="Sesión, categoría o profesor" value={search} onChange={e => setSearch(e.target.value)} />
          </div>
        </SessionFilters>

        {loading ? (
          <div className="card att-empty"><div className="spinner" style={{ margin: '0 auto' }} /></div>
        ) : visible.length === 0 ? (
          <div className="card att-empty">
            <CalendarCheck size={40} style={{ opacity: .3, margin: '0 auto 10px', display: 'block' }} />
            {sessions.length === 0
              ? <>No hay sesiones programadas en este rango. Revisa el <a style={{ color: 'var(--primary-dark)', cursor: 'pointer', textDecoration: 'underline' }} onClick={() => navigate('/academy/calendario')}>Calendario</a>.</>
              : 'Ninguna sesión coincide con los filtros.'}
          </div>
        ) : groupByDay(visible).map(g => (
          <div className="att-day" key={g.date}>
            <div className="att-day-title">{dayTitle(g.date)} {g.date === todayISO() && <span className="att-today-tag">Hoy</span>}</div>
            {g.items.map(s => <SessionRow key={s.eventId} s={s} onOpen={() => setOpen(s)} />)}
          </div>
        ))}
      </div>

      {open && <AttendanceSheet session={open} onClose={() => setOpen(null)} onSaved={() => load(true)} />}
    </AppLayout>
  );
}

function SessionRow({ s, onOpen }) {
  const st = SESSION_STATUS[s.status] || SESSION_STATUS.upcoming;
  const Icon = st.icon;
  const attended = s.present + s.late;
  const action = s.status === 'taken' || s.status === 'closed' ? 'Ver' : s.status === 'upcoming' || s.status === 'none' ? 'Ver lista' : 'Tomar';
  return (
    <div className={`att-session clickable s-${s.status}`} onClick={onOpen} role="button" tabIndex={0}
      onKeyDown={e => (e.key === 'Enter' || e.key === ' ') && onOpen()}>
      <div className="att-time"><strong>{s.startTime}</strong><span>{s.endTime}</span></div>
      <div className="att-info">
        <div className="att-title">{s.type !== 1 && <Trophy size={14} style={{ display: 'inline', marginRight: 4, color: '#f59e0b' }} />}{s.title}</div>
        <div className="att-meta">
          {s.categoryName && <span><Users size={13} /> {s.categoryName}</span>}
          {s.headquarterName && <span><MapPin size={13} /> {s.headquarterName}</span>}
          {s.teacherName && <span><User size={13} /> {s.teacherName}</span>}
        </div>
        {s.marked > 0 && (
          <div className="att-progress">
            <div className="att-bar" title={`${s.present} presentes, ${s.late} tarde, ${s.absent} faltas, ${s.excused} justificados`}>
              {[[s.present, '#10b981'], [s.late, '#f59e0b'], [s.absent, '#ef4444'], [s.excused, '#6366f1']].map(([n, c], i) =>
                n > 0 && <i key={i} style={{ width: `${(n / Math.max(s.expected, s.marked)) * 100}%`, background: c }} />)}
            </div>
            <span><b>{attended}</b>/{Math.max(s.expected, s.marked)} asistieron{s.marked < s.expected ? ` · ${s.expected - s.marked} sin marcar` : ''}</span>
          </div>
        )}
      </div>
      <div className="att-side">
        <span className={`att-badge s-${s.status}`}><Icon size={13} /> {st.label}</span>
        <button type="button" className={`btn btn-sm ${action === 'Tomar' ? 'btn-primary' : 'btn-ghost'}`} onClick={e => { e.stopPropagation(); onOpen(); }}>{action}</button>
      </div>
    </div>
  );
}

/** Hoja con la lista de alumnos de una sesión: marcar, observaciones, cobro de sesión, reabrir y guardar. */
function AttendanceSheet({ session, onClose, onSaved }) {
  const { user, can } = useAuth();
  const isAdmin = user?.role === 'AcademyAdmin';
  const canCollect = can('collections.collect');
  const [students, setStudents] = useState([]);
  const [initial, setInitial] = useState('');
  const [loading, setLoading] = useState(true);
  const [blocked, setBlocked] = useState(null);
  const [saving, setSaving] = useState(false);
  const [query, setQuery] = useState('');
  const [closed, setClosed] = useState(session.attendanceClosed);
  const [reason, setReason] = useState('');
  const [checkout, setCheckout] = useState(null);
  const [charging, setCharging] = useState(null);
  const [notesOpen, setNotesOpen] = useState(() => new Set());
  const loadSeq = useRef(0); // solo vale la respuesta de la última carga (no pisa marcas hechas mientras llega otra)

  // silent: recarga tras guardar sin vaciar la lista en pantalla.
  const load = useCallback(async (silent = false) => {
    if (!silent) setLoading(true);
    setBlocked(null);
    const seq = ++loadSeq.current;
    try {
      const { data } = await api.get(`/attendance/event/${session.eventId}`);
      if (seq !== loadSeq.current) return;
      setStudents(data);
      setInitial(JSON.stringify(data.map(s => [s.studentId, s.status, s.notes || ''])));
    } catch (err) {
      if (err.response?.status === 409) setBlocked(err.response.data?.message ?? 'Lista aún no disponible.');
      else toast.error(err.response?.data?.message || 'No se pudo cargar la lista.');
    } finally { setLoading(false); }
  }, [session.eventId]);

  useEffect(() => { load(); }, [load]);

  const dirty = JSON.stringify(students.map(s => [s.studentId, s.status, s.notes || ''])) !== initial;
  const windowReason = !closed && session.blockReason && session.blockReason !== 'La lista está cerrada.' ? session.blockReason : null;
  const readOnly = closed || !!windowReason;

  const close = () => { if (!dirty || window.confirm('Tienes marcas sin guardar. ¿Cerrar de todos modos?')) onClose(); };
  const setMark = (id, status) => setStudents(prev => prev.map(s => s.studentId === id ? { ...s, status } : s));
  const setNote = (id, notes) => setStudents(prev => prev.map(s => s.studentId === id ? { ...s, notes } : s));
  const fillUnmarked = status => setStudents(prev => prev.map(s => s.status ? s : { ...s, status }));

  const save = async () => {
    const records = students.filter(s => s.status).map(s => ({ studentId: s.studentId, status: s.status, notes: s.notes || '' }));
    if (records.length === 0) { toast.error('Marca la asistencia de al menos un alumno.'); return; }
    setSaving(true);
    try {
      await api.post('/attendance/event', { eventId: session.eventId, records });
      toast.success('Asistencia guardada');
      await load(true);
      onSaved();
    } catch (err) {
      toast.error(err.response?.data?.message || 'No se pudo guardar la asistencia.');
    } finally { setSaving(false); }
  };

  const reopen = async () => {
    if (reason.trim().length < 5) { toast.error('Indica el motivo de la reapertura.'); return; }
    try {
      await api.post(`/attendance/events/${session.eventId}/reopen`, { reason: reason.trim() });
      toast.success('Lista reabierta.');
      setClosed(false); setReason('');
      onSaved(); load(true);
    } catch (err) { toast.error(err.response?.data?.message || 'No se pudo reabrir la lista.'); }
  };

  const markCharged = (id, paid) => setStudents(prev => prev.map(x => x.studentId === id
    ? { ...x, status: x.status === 3 ? 3 : 1, sessionCharged: true, sessionPaid: paid || x.sessionPaid } : x));

  const chargeSession = async s => {
    if (!window.confirm(`¿Cobrar la sesión a ${s.firstName} ${s.lastName}? Quedará marcado Presente.`)) return;
    setCharging(s.studentId);
    try {
      const { data } = await api.post('/finances/sessions/charge', { studentId: s.studentId, eventId: session.eventId });
      markCharged(s.studentId, data.amount <= 0);
      if (data.amount <= 0) toast.success('Sesión registrada: se cubrió con su saldo a favor o no tiene monto por cobrar.');
      else setCheckout({ studentId: s.studentId, debtIds: [data.debtId] });
    } catch (err) { toast.error(err.response?.data?.message || 'No se pudo cobrar la sesión.'); }
    finally { setCharging(null); }
  };

  const c = { 1: 0, 2: 0, 3: 0, 4: 0 };
  students.forEach(s => { if (s.status) c[s.status]++; });
  const unmarked = students.filter(s => !s.status).length;
  const q = query.trim().toLowerCase();
  const shown = q ? students.filter(s => `${s.firstName} ${s.lastName}`.toLowerCase().includes(q)) : students;

  return (
    <>
    <div className="modal-overlay" onClick={close}>
      <div className="modal att-sheet" onClick={e => e.stopPropagation()} role="dialog" aria-label={`Asistencia de ${session.title}`}>
        <div className="att-sheet-head">
          <div style={{ display: 'flex', justifyContent: 'space-between', gap: 10 }}>
            <div style={{ minWidth: 0 }}>
              <h3>{session.title}</h3>
              <div className="att-meta" style={{ marginTop: 6 }}>
                <span><CalendarClock size={13} /> {dayTitle(session.date)} · {session.startTime}–{session.endTime}</span>
                {session.categoryName && <span><Users size={13} /> {session.categoryName}</span>}
                {session.headquarterName && <span><MapPin size={13} /> {session.headquarterName}</span>}
              </div>
            </div>
            <button className="btn-icon" onClick={close} aria-label="Cerrar"><X size={18} /></button>
          </div>
          {students.length > 0 && (
            <div className="att-sheet-counts">
              <span>Presentes <b>{c[1]}</b></span><span>Tarde <b>{c[3]}</b></span><span>Faltas <b>{c[2]}</b></span>
              <span>Justificados <b>{c[4]}</b></span><span>Sin marcar <b>{unmarked}</b></span><span>Total <b>{students.length}</b></span>
            </div>
          )}
        </div>

        {(closed || windowReason || blocked) && (
          <div style={{ padding: '10px 22px 0' }}>
            {closed ? (
              <div className="alert alert-warning" style={{ alignItems: 'center', flexWrap: 'wrap', gap: 10, marginBottom: 0 }}>
                <Lock size={16} /> <strong>Esta lista está cerrada.</strong>
                {isAdmin || can('attendance.reopen') ? (
                  <>
                    <input className="form-control" style={{ flex: '1 1 220px', fontSize: 13 }} maxLength={300} placeholder="Motivo de la reapertura (obligatorio)"
                      aria-label="Motivo de la reapertura" value={reason} onChange={e => setReason(e.target.value)} />
                    <button className="btn btn-sm btn-primary" onClick={reopen}>Reabrir lista</button>
                  </>
                ) : <span style={{ fontSize: 13 }}>Solo un administrador puede reabrirla.</span>}
              </div>
            ) : (
              <div className="alert alert-warning" style={{ marginBottom: 0 }}><AlertTriangle size={16} /> {blocked || windowReason}</div>
            )}
          </div>
        )}

        {!readOnly && students.length > 0 && (
          <div className="att-sheet-tools">
            <div style={{ position: 'relative', flex: '1 1 180px', maxWidth: 260 }}>
              <Search size={14} style={{ position: 'absolute', left: 10, top: '50%', transform: 'translateY(-50%)', color: 'var(--text-muted)' }} />
              <input className="form-control" style={{ paddingLeft: 30, maxWidth: 'none' }} placeholder="Buscar alumno" value={query} onChange={e => setQuery(e.target.value)} />
            </div>
            <button className="btn btn-sm btn-ghost" disabled={!unmarked} onClick={() => fillUnmarked(1)}><UserCheck size={14} /> Sin marcar → Presente</button>
            <button className="btn btn-sm btn-ghost" disabled={!unmarked} onClick={() => fillUnmarked(2)} style={{ color: '#ef4444' }}><UserX size={14} /> Sin marcar → Falta</button>
          </div>
        )}

        <div className="att-sheet-body">
          {loading ? <div className="att-empty"><div className="spinner" style={{ margin: '0 auto' }} /></div>
            : blocked ? null
            : students.length === 0 ? <div className="att-empty">Esta sesión no tiene alumnos.</div>
            : shown.map(s => (
              <div className="att-student" key={s.studentId}>
                <div className="att-student-name">
                  <StudentAvatar photoUrl={s.avatarUrl} firstName={s.firstName} lastName={s.lastName} size={36} />
                  <div style={{ minWidth: 0 }}>
                    <strong>{s.lastName}, {s.firstName}</strong>
                    {s.markedVia && (
                      <div className="att-student-sub">{s.markedVia}{s.markedByName ? ` · ${s.markedByName}` : ''}
                        {s.markedAt ? ` · ${new Date(s.markedAt).toLocaleTimeString('es-PE', { hour: '2-digit', minute: '2-digit' })}` : ''}</div>
                    )}
                    {s.billingPlan === 'PerSession' && s.sessionBillable !== false && (
                      <div style={{ marginTop: 4 }}>
                        {s.sessionPaid ? <span className="badge badge-success" style={{ fontSize: 11 }}>💲 Sesión pagada</span>
                          : canCollect && !readOnly ? (
                            <button type="button" className="btn btn-sm btn-ghost" disabled={charging === s.studentId}
                              style={{ fontSize: 12, padding: '2px 8px', color: 'var(--warning)', border: '1px solid var(--warning)' }} onClick={() => chargeSession(s)}>
                              💲 {s.sessionCharged ? 'Cobrar (cargada)' : 'Cobrar sesión'}{s.sessionFee ? ` · S/ ${Number(s.sessionFee).toFixed(2)}` : ''}
                            </button>
                          ) : <span className="att-student-sub">💲 Paga por sesión</span>}
                      </div>
                    )}
                  </div>
                </div>
                <div className="att-marks">
                  {MARKS.map(m => {
                    const Icon = m.icon;
                    return (
                      <button key={m.value} type="button" title={m.label} aria-label={m.label} aria-pressed={s.status === m.value} disabled={readOnly}
                        className={`att-mark ${s.status === m.value ? 'active' : ''}`} style={{ '--mark-color': m.color }}
                        onClick={() => setMark(s.studentId, m.value)}>
                        <Icon size={15} /><span>{m.label}</span>
                      </button>
                    );
                  })}
                </div>
                {!readOnly && !(s.status && s.status !== 1) && !s.notes && !notesOpen.has(s.studentId) && (
                  <button type="button" className="att-student-sub" style={{ background: 'none', border: 0, padding: 0, cursor: 'pointer', textAlign: 'left', gridColumn: '1 / -1', color: 'var(--primary-dark)' }}
                    onClick={() => setNotesOpen(prev => new Set(prev).add(s.studentId))}>+ Agregar observación</button>
                )}
                {(s.status && s.status !== 1) || s.notes || notesOpen.has(s.studentId) ? (
                  <div className="att-note">
                    <input className="form-control" placeholder="Observación (opcional)" value={s.notes || ''} disabled={readOnly}
                      onChange={e => setNote(s.studentId, e.target.value)} />
                  </div>
                ) : null}
              </div>
            ))}
        </div>

        <div className="att-sheet-foot">
          <span style={{ fontSize: 13, color: 'var(--text-muted)' }}>{saving ? 'Guardando…' : dirty ? 'Cambios sin guardar' : readOnly ? 'Solo lectura' : 'Sin cambios'}</span>
          <div style={{ display: 'flex', gap: 8 }}>
            <button className="btn btn-ghost" onClick={close}>Cerrar</button>
            {!readOnly && !blocked && students.length > 0 && (
              <button className="btn btn-primary" onClick={save} disabled={saving || !dirty}><Save size={15} /> {saving ? 'Guardando...' : 'Guardar asistencia'}</button>
            )}
          </div>
        </div>
      </div>
    </div>
    {checkout && (
      <CheckoutModal open onClose={() => setCheckout(null)} initialStudentId={checkout.studentId} initialDebtIds={checkout.debtIds}
        onDone={() => { markCharged(checkout.studentId, true); setCheckout(null); }} />
    )}
    </>
  );
}
