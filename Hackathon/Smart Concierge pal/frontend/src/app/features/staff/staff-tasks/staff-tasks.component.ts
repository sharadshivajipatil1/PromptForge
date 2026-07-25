import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StaffService } from '../../../core/services/staff.service';
import { StaffSignalRService } from '../../../core/services/staff-signalr.service';
import { ActivityEvent, TaskSummary } from '../../../core/models/app.models';

@Component({
  selector: 'app-staff-tasks',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card" style="display:grid; gap: 16px;">
      <div style="display:flex; justify-content:space-between; align-items:center;">
        <div>
          <h2>Live Task Dashboard</h2>
          <p>AI-prioritized operations queue with live updates.</p>
        </div>
        <button type="button" (click)="refreshTasks()">Refresh</button>
      </div>

      <div style="display:flex; gap:12px; flex-wrap:wrap; align-items:center;">
        <label>
          Status
          <select [(ngModel)]="statusFilter">
            <option value="">All</option>
            <option value="Pending">Pending</option>
            <option value="Completed">Completed</option>
          </select>
        </label>
        <label>
          Priority
          <select [(ngModel)]="priorityFilter">
            <option value="">All</option>
            <option value="High">High</option>
            <option value="Medium">Medium</option>
            <option value="Low">Low</option>
          </select>
        </label>
        <label>
          Sort by
          <select [(ngModel)]="sortField">
            <option value="priority">Priority</option>
            <option value="createdAt">Created</option>
            <option value="description">Description</option>
          </select>
        </label>
        <label>
          <input type="checkbox" [(ngModel)]="showOnlyOpen" /> Open only
        </label>
      </div>

      <form (ngSubmit)="createTask()" style="display:flex; gap:8px; flex-wrap:wrap;">
        <input [(ngModel)]="newTask.description" name="description" placeholder="Task description" required />
        <input [(ngModel)]="newTask.roomNumber" name="roomNumber" placeholder="Room number" />
        <select [(ngModel)]="newTask.type" name="type">
          <option value="Housekeeping">Housekeeping</option>
          <option value="Maintenance">Maintenance</option>
          <option value="GuestRequest">Guest Request</option>
          <option value="RoomService">Room Service</option>
        </select>
        <input [(ngModel)]="newTask.slaMinutes" name="slaMinutes" type="number" min="10" placeholder="SLA min" />
        <button type="submit">Create task</button>
      </form>

      <table style="width:100%; border-collapse:collapse;">
        <thead>
          <tr>
            <th style="text-align:left;">Task</th>
            <th>Status</th>
            <th>Priority</th>
            <th>Room</th>
            <th>Created</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let task of filteredTasks">
            <td>{{ task.description }}</td>
            <td>{{ task.status }}</td>
            <td>{{ task.priority }}</td>
            <td>{{ task.roomNumber || '—' }}</td>
            <td>{{ task.createdAt || '—' }}</td>
            <td>
              <button *ngIf="task.status !== 'Completed'" type="button" (click)="completeTask(task.id)">Complete</button>
            </td>
          </tr>
        </tbody>
      </table>

      <div class="card">
        <h3>Activity stream</h3>
        <ul>
          <li *ngFor="let event of activityEvents">
            <strong>{{ event.agentName }}</strong> — {{ event.message }}
            <div>{{ event.timestamp | date:'short' }}</div>
          </li>
        </ul>
      </div>
    </div>
  `
})
export class StaffTasksComponent implements OnInit {
  private readonly staffService = inject(StaffService);
  private readonly signalRService = inject(StaffSignalRService);

  tasks: TaskSummary[] = [];
  activityEvents: ActivityEvent[] = [];
  statusFilter = '';
  priorityFilter = '';
  sortField = 'priority';
  showOnlyOpen = true;
  newTask = { description: '', roomNumber: '', type: 'Housekeeping', slaMinutes: 20 };

  ngOnInit(): void {
    this.refreshTasks();
    this.signalRService.connect().then(() => {
      this.signalRService.tasks$.subscribe((tasks) => {
        this.tasks = tasks;
      });
      this.signalRService.activity$.subscribe((events) => {
        this.activityEvents = events;
      });
    });
  }

  get filteredTasks(): TaskSummary[] {
    const filtered = this.tasks.filter((task) => {
      const matchesStatus = !this.statusFilter || task.status === this.statusFilter;
      const matchesPriority = !this.priorityFilter || task.priority === this.priorityFilter;
      const matchesOpen = !this.showOnlyOpen || task.status !== 'Completed';
      return matchesStatus && matchesPriority && matchesOpen;
    });

    return filtered.sort((a, b) => {
      if (this.sortField === 'description') {
        return a.description.localeCompare(b.description);
      }
      if (this.sortField === 'createdAt') {
        return (a.createdAt ?? '').localeCompare(b.createdAt ?? '');
      }
      const priorityOrder = { High: 0, Medium: 1, Low: 2 } as Record<string, number>;
      return priorityOrder[a.priority] - priorityOrder[b.priority];
    });
  }

  refreshTasks(): void {
    this.staffService.getTasks().subscribe((result: TaskSummary[]) => {
      this.tasks = result;
    });
  }

  createTask(): void {
    if (!this.newTask.description.trim()) {
      return;
    }

    this.staffService.createTask({
      description: this.newTask.description,
      type: this.newTask.type,
      roomNumber: this.newTask.roomNumber || undefined,
      slaMinutes: this.newTask.slaMinutes
    }).subscribe(() => {
      this.newTask = { description: '', roomNumber: '', type: 'Housekeeping', slaMinutes: 20 };
      this.refreshTasks();
    });
  }

  completeTask(taskId: string): void {
    this.staffService.completeTask(taskId).subscribe(() => this.refreshTasks());
  }
}
