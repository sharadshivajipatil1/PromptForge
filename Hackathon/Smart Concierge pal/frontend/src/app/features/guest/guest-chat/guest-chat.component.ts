import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GuestService } from '../../../core/services/guest.service';

@Component({
  selector: 'app-guest-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card">
      <h2>Guest Chat</h2>
      <textarea [(ngModel)]="message" placeholder="Ask about amenities, dining, or services"></textarea>
      <button (click)="sendMessage()">Send</button>
      <p *ngIf="reply">{{ reply }}</p>
    </div>
  `
})
export class GuestChatComponent {
  private readonly guestService = inject(GuestService);
  message = '';
  reply = '';

  sendMessage(): void {
    this.guestService.sendChat(this.message).subscribe((response) => {
      this.reply = response.replyInGuestLanguage;
    });
  }
}
