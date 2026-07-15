import type { TaskStatus } from '../types/task';

const STATUS_STYLES: Record<TaskStatus, string> = {
  Todo: 'background:#e5e7eb;color:#374151',
  InProgress: 'background:#dbeafe;color:#1d4ed8',
  Done: 'background:#dcfce7;color:#15803d',
};

const STATUS_LABELS: Record<TaskStatus, string> = {
  Todo: 'To Do',
  InProgress: 'In Progress',
  Done: 'Done',
};

export function StatusBadge({ status }: { status: TaskStatus }) {
  return (
    <span style={{ ...parseStyle(STATUS_STYLES[status]), padding: '2px 10px', borderRadius: 12, fontSize: 12, fontWeight: 600 }}>
      {STATUS_LABELS[status]}
    </span>
  );
}

function parseStyle(style: string): React.CSSProperties {
  return Object.fromEntries(style.split(';').map((s) => s.split(':').map((v) => v.trim())).filter((p) => p.length === 2).map(([k, v]) => [k.replace(/-([a-z])/g, (_, c) => c.toUpperCase()), v]));
}
