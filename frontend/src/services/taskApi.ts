import axios from 'axios';
import type { Task, TaskStatus, PagedResult, CreateTaskPayload, UpdateTaskPayload } from '../types/task';

const api = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' },
});

// Central error extraction so callers get a clean message
api.interceptors.response.use(
  (res) => res,
  (error) => {
    const message =
      error.response?.data?.error ||
      error.response?.data?.title ||
      error.message ||
      'An unexpected error occurred.';
    return Promise.reject(new Error(message));
  }
);

export const taskApi = {
  getAll: (page = 1, pageSize = 10, status?: TaskStatus) =>
    api.get<PagedResult<Task>>('/tasks', { params: { page, pageSize, status } }).then((r) => r.data),

  getById: (id: string) =>
    api.get<Task>(`/tasks/${id}`).then((r) => r.data),

  create: (payload: CreateTaskPayload) =>
    api.post<Task>('/tasks', payload).then((r) => r.data),

  update: (id: string, payload: UpdateTaskPayload) =>
    api.patch<Task>(`/tasks/${id}`, payload).then((r) => r.data),

  delete: (id: string) =>
    api.delete(`/tasks/${id}`).then(() => undefined),
};
