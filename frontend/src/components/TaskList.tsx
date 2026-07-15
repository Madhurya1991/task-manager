import type { Task, TaskStatus } from '../types/task';
import { TaskCard } from './TaskCard';

interface TaskListProps {
  tasks: Task[];
  totalCount: number;
  page: number;
  pageSize: number;
  statusFilter?: TaskStatus;
  onStatusChange: (id: string, status: TaskStatus) => void;
  onEdit: (task: Task) => void;
  onDelete: (id: string) => void;
  onPageChange: (page: number) => void;
}

export function TaskList({ tasks, totalCount, page, pageSize, statusFilter, onStatusChange, onEdit, onDelete, onPageChange }: TaskListProps) {
  const totalPages = Math.ceil(totalCount / pageSize);

  if (tasks.length === 0) {
    return (
      <div style={{ textAlign: 'center', padding: '60px 0', color: '#9ca3af' }}>
        <div style={{ fontSize: 40, marginBottom: 12 }}>📋</div>
        <p style={{ margin: 0, fontSize: 16 }}>
          {statusFilter ? 'No tasks match this filter.' : 'No tasks yet. Create one to get started!'}
        </p>
      </div>
    );
  }

  return (
    <div>
      <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
        {tasks.map((task) => (
          <TaskCard key={task.id} task={task} onStatusChange={onStatusChange} onEdit={onEdit} onDelete={onDelete} />
        ))}
      </div>
      {totalPages > 1 && (
        <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', gap: 12, marginTop: 24 }}>
          <button
            onClick={() => onPageChange(page - 1)}
            disabled={page === 1}
            style={paginationBtnStyle(page === 1)}
          >
            ← Prev
          </button>
          <span style={{ fontSize: 14, color: '#6b7280' }}>Page {page} of {totalPages}</span>
          <button
            onClick={() => onPageChange(page + 1)}
            disabled={page === totalPages}
            style={paginationBtnStyle(page === totalPages)}
          >
            Next →
          </button>
        </div>
      )}
    </div>
  );
}

const paginationBtnStyle = (disabled: boolean): React.CSSProperties => ({
  padding: '6px 16px', borderRadius: 6, border: '1px solid #d1d5db',
  background: disabled ? '#f9fafb' : '#fff', color: disabled ? '#9ca3af' : '#374151',
  cursor: disabled ? 'not-allowed' : 'pointer', fontSize: 13,
});
