import { useState } from 'react';
import toast from 'react-hot-toast';
import api from '../api/axios';
import { useAuth } from '../context/AuthContext';

const OPTIONS = [
  { value: 'true', label: 'Confirmado', color: '#10b981' },
  { value: 'false', label: 'No va', color: '#ef4444' },
  { value: 'null', label: 'Pendiente', color: '#f59e0b' },
];

/**
 * Respuesta de un convocado. La familia responde una sola vez desde la app (luego queda fija); quien gestiona
 * eventos la corrige aquí cuando la familia avisa un cambio (queda en auditoría). Sin permiso solo se muestra.
 */
export default function CallAnswerSelect({ call, onChanged }) {
  const { can } = useAuth();
  const [saving, setSaving] = useState(false);
  const current = OPTIONS.find(o => o.value === String(call.isConfirmed)) || OPTIONS[2];

  if (!can('events.manage')) {
    return <span style={{ color: current.color, fontWeight: 'bold' }}>{current.label}</span>;
  }

  const change = async e => {
    const value = e.target.value;
    if (value === String(call.isConfirmed)) return;
    setSaving(true);
    try {
      const isConfirmed = value === 'null' ? null : value === 'true';
      await api.put(`/calendar/calls/${call.id}/answer`, { isConfirmed });
      toast.success('Respuesta corregida');
      onChanged?.({ ...call, isConfirmed });
    } catch (err) {
      toast.error(err?.response?.data?.message || 'No se pudo cambiar la respuesta');
    } finally {
      setSaving(false);
    }
  };

  return (
    <select className="form-control" value={current.value} onChange={change} disabled={saving}
      aria-label={`Respuesta de ${call.studentName}`}
      style={{ color: current.color, fontWeight: 600, minWidth: 130, width: 'auto' }}>
      {OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
    </select>
  );
}
