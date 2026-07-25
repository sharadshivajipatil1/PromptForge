import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-guest-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="card">
      <h2>Guest Login</h2>
      <p>Enter your reservation code to continue.</p>
      <form (ngSubmit)="submit()">
        <input [(ngModel)]="reservationCode" name="reservationCode" placeholder="RES-8842" />
        <button type="submit">Sign in</button>
      </form>
      <a routerLink="/staff/login">Staff login</a>
    </div>
  `
})
export class GuestLoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  reservationCode = '';

  submit(): void {
    this.auth.guestLogin(this.reservationCode).subscribe({
      next: () => this.router.navigate(['/guest/dashboard']),
      error: () => alert('Invalid reservation code')
    });
  }
}
