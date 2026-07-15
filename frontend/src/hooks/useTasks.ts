import { useState, useEffect, useCallback } from 'react';
import { taskApi } from '../services/taskApi';
import type { Task, TaskStatus, CreateTaskPayload, UpdateTaskPayload } from '../types/task';

interface UseTasksResult {
  tasks: Task[];
  totalCount: number;
  page: number;
  pageSize: number;
  statusFilter: TaskStatus | undefined;
  loading: boolean;
  error: string | null;
  setPage: (page: number) => void;
  setStatusFilter: (status: TaskStatus | undefined) => void;
  createTask: (payload: CreateTaskPayload) => Promise<void>;
  updateTask: (id: string, payload: UpdateTaskPayload) => Promise<void>;
  deleteTask: (id: string) => Promise<void>;
}

export function useTasks(pageSize = 10): UseTasksResult {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [statusFilter, setStatusFilterState] = useState<TaskStatus | undefined>(undefined);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchTasks = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const result = await taskApi.getAll(page, pageSize, statusFilter);
      setTasks(result.items);
      setTotalCount(result.totalCount);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load tasks.');
    } finally {
      setLoading(false);
    }
  }, [page, pageSize, statusFilter]);

  useEffect(() => { fetchTasks(); }, [fetchTasks]);

  const setStatusFilter = (status: TaskStatus | undefined) => {
    setStatusFilterState(status);
    setPage(1); // filtering invalidates the current page
  };

  const createTask = async (payload: CreateTaskPayload) => {
    await taskApi.create(payload);
    // If we're not on page 1, jump back so the new task is visible
    if (page !== 1) setPage(1);
    else await fetchTasks();
  };

  const updateTask = async (id: string, payload: UpdateTaskPayload) => {
    const updated = await taskApi.update(id, payload);
    // A status change can move the task out of the active filter — refetch rather than
    // leaving a stale row in place.
    if (statusFilter && updated.status !== statusFilter) {
      await fetchTasks();
    } else {
      setTasks((prev) => prev.map((t) => (t.id === id ? updated : t)));
    }
  };

  const deleteTask = async (id: string) => {
    await taskApi.delete(id);
    await fetchTasks();
  };

  return { tasks, totalCount, page, pageSize, statusFilter, loading, error, setPage, setStatusFilter, createTask, updateTask, deleteTask };
}
