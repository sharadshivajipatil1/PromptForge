import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ForecastSummary, TaskSummary } from '../models/app.models';

const API_BASE_URL = 'http://localhost:5189/api';

@Injectable({ providedIn: 'root' })
export class StaffService {
  private readonly http = inject(HttpClient);

  getTasks(): Observable<TaskSummary[]> {
    return this.http.get<TaskSummary[]>(`${API_BASE_URL}/dashboard/tasks`);
  }

  createTask(payload: { description: string; type: string; roomNumber?: string; slaMinutes?: number }): Observable<TaskSummary> {
    return this.http.post<TaskSummary>(`${API_BASE_URL}/dashboard/tasks`, payload);
  }

  completeTask(taskId: string): Observable<TaskSummary> {
    return this.http.post<TaskSummary>(`${API_BASE_URL}/dashboard/tasks/${taskId}/complete`, {});
  }

  getForecast(): Observable<ForecastSummary> {
    return this.http.get<ForecastSummary>(`${API_BASE_URL}/dashboard/forecast`);
  }
}
