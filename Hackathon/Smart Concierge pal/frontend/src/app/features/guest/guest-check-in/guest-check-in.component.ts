import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GuestService } from '../../../core/services/guest.service';

@Component({
  selector: 'app-guest-check-in',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card">
      <h2>Guest Check-In</h2>
      <input [(ngModel)]="reservationCode" placeholder="Reservation code" />
      <button (click)="sendOtp()">Send OTP</button>
      <input [(ngModel)]="otp" placeholder="OTP" />
      <button (click)="verifyOtp()">Verify OTP</button>
      <button (click)="checkIn()">Complete Check-In</button>
      <p *ngIf="message">{{ message }}</p>
    </div>
  `
})
export class GuestCheckInComponent {
  private readonly guestService = inject(GuestService);
  reservationCode = '';
  otp = '';
  message = '';

  sendOtp(): void {
    this.guestService.sendOtp(this.reservationCode).subscribe((response) => {
      this.message = response.demoOtp ? `Demo OTP: ${response.demoOtp}` : 'OTP sent';
    });
  }

  verifyOtp(): void {
    this.guestService.verifyOtp(this.otp).subscribe((response) => {
      this.message = response.verified ? 'OTP verified' : 'OTP failed';
    });
  }

  checkIn(): void {
    this.guestService.checkIn(this.reservationCode).subscribe((response) => {
      this.message = response.isCheckedIn ? 'Checked in successfully' : 'Check-in failed';
    });
  }
}
