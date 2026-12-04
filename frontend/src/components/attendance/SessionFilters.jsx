import { todayISO } from '../../utils/dates';
import './attendance.css';

/** Suma días a una fecha AAAA-MM-DD (sin zona horaria). */
export const addDays = (iso, n) => {
  const d = new Date(`${iso}T00:00:00Z`);
  d.setUTCDate(d.getUTCDate() + n);
  return d.toISOString().slice(0, 10);
};

/** Rangos rápidos. El predeterminado ("recent") son los últimos 30 días y los próximos 7. */
export const PRESETS = [
  { key: 'today', label: 'Hoy', range: t => [t, t] },
  { key: 'week', label: 'Esta semana', range: t => { const d = new Date(`${t}T00:00:00Z`); const mon = addDays(t, -((d.getUTCDay() + 6) % 7)); return [mon, addDays(mon, 6)]; } },
  { key: 'month', label: 'Este mes', range: t => { const [y, m] = t.split('-').map(Number); return [`${t.slice(0, 8)}01`, new Date(Date.UTC(y, m, 0)).toISOString().slice(0, 10)]; } },
  { key: 'recent', label: 'Últimos 30 días', range: t => [addDays(t, -30), addDays(t, 7)] },
];

export const defaultRange = () => PRESETS.find(p => p.key === 'recent').range(todayISO());

/** "Jueves 03 dic." a partir de AAAA-MM-DD. */
export const dayTitle = iso => new Date(`${iso}T12:00:00Z`).toLocaleDateString('es-PE', { weekday: 'long', day: '2-digit', month: 'short', year: iso.slice(0, 4) === todayISO().slice(0, 4) ? undefined : 'numeric', timeZone: 'UTC' });

/** Agrupa una lista ya ordenada por fecha en [{ date, items }]. */
export const groupByDay = list => {
  const groups = [];
  for (const s of list) {
    const last = groups[groups.length - 1];
    if (last && last.date === s.date) last.items.push(s); else groups.push({ date: s.date, items: [s] });
  }
  return groups;
};

/**
 * Filtros comunes: rangos rápidos, Desde/Hasta, campos extra (sede, categoría, búsqueda) y chips de estado con contador.
 * statuses: [{ key, label, count, pending? }]
 */
export default function SessionFilters({ from, to, preset, onRange, children, statuses, status, onStatus }) {
  const today = todayISO();
  return (
    <div className="card att-filters">
      <div className="att-presets">
        {PRESETS.map(p => (
          <button key={p.key} type="button" className={`att-preset ${preset === p.key ? 'active' : ''}`}
            onClick={() => { const [f, t] = p.range(today); onRange(f, t, p.key); }}>{p.label}</button>
        ))}
      </div>
      <div className="att-filter-grid">
        <div className="form-group">
          <label>Desde</label>
          <input type="date" className="form-control" value={from} max={to}
            onChange={e => e.target.value && onRange(e.target.value, to < e.target.value ? e.target.value : to, null)} />
        </div>
        <div className="form-group">
          <label>Hasta</label>
          <input type="date" className="form-control" value={to} min={from}
            onChange={e => e.target.value && onRange(from > e.target.value ? e.target.value : from, e.target.value, null)} />
        </div>
        {children}
      </div>
      <div className="att-status-bar" role="group" aria-label="Estado">
        {statuses.map(s => (
          <button key={s.key} type="button" className={`att-chip ${status === s.key ? 'active' : ''} ${s.pending && s.count > 0 ? 'is-pending' : ''}`}
            onClick={() => onStatus(s.key)}>
            {s.label} <span className="att-count">{s.count}</span>
          </button>
        ))}
      </div>
    </div>
  );
}
