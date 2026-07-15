import { useState } from 'react';
import { useTasks } from '../hooks/useTasks';
import { TaskList } from '../components/TaskList';
import { TaskForm } from '../components/TaskForm';
import type { Task, TaskStatus } from '../types/task';

const STATUS_FILTER_OPTIONS: { value: TaskStatus | ''; label: string }[] = [
  { value: '', label: 'All statuses' },
  { value: 'Todo', label: 'To Do' },
  { value: 'InProgress', label: 'In Progress' },
  { value: 'Done', label: 'Done' },
];

export function TasksPage() {
  const [showForm, setShowForm] = useState(false);
  const [editingTask, setEditingTask] = useState<Task | null>(null);
  const {
    tasks, totalCount, page, pageSize, statusFilter, loading, error,
    setPage, setStatusFilter, createTask, updateTask, deleteTask,
  } = useTasks(10);

  const handleStatusChange = async (id: string, status: TaskStatus) => {
    try { await updateTask(id, { status }); }
    catch (err) { alert(err instanceof Error ? err.message : 'Failed to update task.'); }
  };

  const handleEditSubmit = async (payload: { title: string; description?: string }) => {
    if (editingTask) await updateTask(editingTask.id, payload);
  };

  // Confirmation happens inline in TaskCard before this is called.
  const handleDelete = async (id: string) => {
    try { await deleteTask(id); }
    catch (err) { alert(err instanceof Error ? err.message : 'Failed to delete task.'); }
  };

  return (
    <div style={{ maxWidth: 680, margin: '0 auto', padding: '40px 20px', fontFamily: 'system-ui, -apple-system, sans-serif' }}>
      {/* Header */}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 28 }}>
        <div>
          <h1 style={{ margin: 0, fontSize: 26, fontWeight: 800, color: '#111827' }}>Task Manager</h1>
          <p style={{ margin: '4px 0 0', fontSize: 14, color: '#6b7280' }}>
            {totalCount} task{totalCount !== 1 ? 's' : ''} total
          </p>
        </div>
        <button
          onClick={() => setShowForm(true)}
          style={{ padding: '10px 20px', background: '#2563eb', color: '#fff', border: 'none', borderRadius: 8, fontSize: 14, fontWeight: 600, cursor: 'pointer' }}
        >
          + New Task
        </button>
      </div>

      {/* Filter */}
      <div style={{ marginBottom: 20 }}>
        <label style={{ fontSize: 13, fontWeight: 600, color: '#374151', marginRight: 8 }} htmlFor="status-filter">
          Status
        </label>
        <select
          id="status-filter"
          value={statusFilter ?? ''}
          onChange={(e) => setStatusFilter((e.target.value || undefined) as TaskStatus | undefined)}
          style={{ padding: '6px 10px', borderRadius: 6, border: '1px solid #d1d5db', fontSize: 13, background: '#fff' }}
        >
          {STATUS_FILTER_OPTIONS.map((opt) => (
            <option key={opt.value} value={opt.value}>{opt.label}</option>
          ))}
        </select>
      </div>

      {/* States */}
      {loading && <p style={{ textAlign: 'center', color: '#9ca3af', padding: '40px 0' }}>Loading tasks…</p>}
      {error && !loading && (
        <div style={{ background: '#fef2f2', border: '1px solid #fecaca', borderRadius: 8, padding: '12px 16px', color: '#dc2626', fontSize: 14, marginBottom: 16 }}>
          {error}
        </div>
      )}

      {!loading && (
        <TaskList
          tasks={tasks}
          totalCount={totalCount}
          page={page}
          pageSize={pageSize}
          statusFilter={statusFilter}
          onStatusChange={handleStatusChange}
          onEdit={setEditingTask}
          onDelete={handleDelete}
          onPageChange={setPage}
        />
      )}

      {showForm && (
        <TaskForm onSubmit={createTask} onClose={() => setShowForm(false)} />
      )}

      {editingTask && (
        <TaskForm task={editingTask} onSubmit={handleEditSubmit} onClose={() => setEditingTask(null)} />
      )}
    </div>
  );
}
