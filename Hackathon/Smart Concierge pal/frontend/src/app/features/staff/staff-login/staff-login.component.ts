import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-staff-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="card">
      <h2>Staff Login</h2>
      <form (ngSubmit)="submit()">
        <input [(ngModel)]="username" name="username" placeholder="Username" />
        <input [(ngModel)]="password" name="password" type="password" placeholder="Password" />
        <button type="submit">Sign in</button>
      </form>
      <a routerLink="/guest/login">Guest login</a>
    </div>
  `
})
export class StaffLoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  username = '';
  password = '';

  submit(): void {
    this.auth.staffLogin(this.username, this.password).subscribe({
      next: () => this.router.navigate(['/staff/tasks']),
      error: () => alert('Invalid staff credentials')
    });
  }
}
