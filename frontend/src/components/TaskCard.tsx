import { useState } from 'react';
import type { Task, TaskStatus } from '../types/task';
import { StatusBadge } from './StatusBadge';

interface TaskCardProps {
  task: Task;
  onStatusChange: (id: string, status: TaskStatus) => void;
  onEdit: (task: Task) => void;
  onDelete: (id: string) => void;
}

const NEXT_STATUS: Record<TaskStatus, TaskStatus | null> = {
  Todo: 'InProgress',
  InProgress: 'Done',
  Done: null,
};

const STATUS_BUTTON_LABEL: Record<TaskStatus, string | null> = {
  Todo: '▶ Start',
  InProgress: '✓ Complete',
  Done: null,
};

export function TaskCard({ task, onStatusChange, onEdit, onDelete }: TaskCardProps) {
  const [confirmingDelete, setConfirmingDelete] = useState(false);
  const nextStatus = NEXT_STATUS[task.status as TaskStatus];
  const buttonLabel = STATUS_BUTTON_LABEL[task.status as TaskStatus];

  return (
    <div style={{ border: '1px solid #e5e7eb', borderRadius: 8, padding: '16px 20px', background: '#fff', display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 12 }}>
      <div style={{ flex: 1, minWidth: 0 }}>
        <div style={{ display: 'flex', alignItems: 'center', gap: 10, marginBottom: 6, flexWrap: 'wrap' }}>
          <span style={{ fontWeight: 600, fontSize: 15, color: task.status === 'Done' ? '#9ca3af' : '#111827', textDecoration: task.status === 'Done' ? 'line-through' : 'none' }}>
            {task.title}
          </span>
          <StatusBadge status={task.status as TaskStatus} />
        </div>
        {task.description && (
          <p style={{ margin: 0, fontSize: 13, color: '#6b7280', whiteSpace: 'pre-wrap', wordBreak: 'break-word' }}>
            {task.description}
          </p>
        )}
        <p style={{ margin: '8px 0 0', fontSize: 11, color: '#9ca3af' }}>
          Created {new Date(task.createdAt).toLocaleDateString()}
        </p>
      </div>
      <div style={{ display: 'flex', gap: 8, flexShrink: 0 }}>
        {confirmingDelete ? (
          <>
            <span style={{ fontSize: 12, color: '#374151', alignSelf: 'center' }}>Delete?</span>
            <button
              onClick={() => onDelete(task.id)}
              aria-label="Confirm delete"
              style={{ padding: '6px 12px', fontSize: 12, borderRadius: 6, border: '1px solid #ef4444', background: '#ef4444', color: '#fff', cursor: 'pointer', fontWeight: 500 }}
            >
              Yes
            </button>
            <button
              onClick={() => setConfirmingDelete(false)}
              aria-label="Cancel delete"
              style={{ padding: '6px 12px', fontSize: 12, borderRadius: 6, border: '1px solid #d1d5db', background: '#f9fafb', cursor: 'pointer', fontWeight: 500 }}
            >
              No
            </button>
          </>
        ) : (
          <>
            {nextStatus && buttonLabel && (
              <button
                onClick={() => onStatusChange(task.id, nextStatus)}
                style={{ padding: '6px 12px', fontSize: 12, borderRadius: 6, border: '1px solid #d1d5db', background: '#f9fafb', cursor: 'pointer', fontWeight: 500 }}
              >
                {buttonLabel}
              </button>
            )}
            <button
              onClick={() => onEdit(task)}
              aria-label="Edit task"
              style={{ padding: '6px 12px', fontSize: 12, borderRadius: 6, border: '1px solid #d1d5db', background: '#f9fafb', cursor: 'pointer', fontWeight: 500 }}
            >
              Edit
            </button>
            <button
              onClick={() => setConfirmingDelete(true)}
              aria-label="Delete task"
              style={{ padding: '6px 10px', fontSize: 13, borderRadius: 6, border: '1px solid #fecaca', background: '#fff5f5', color: '#ef4444', cursor: 'pointer' }}
            >
              ✕
            </button>
          </>
        )}
      </div>
    </div>
  );
}
