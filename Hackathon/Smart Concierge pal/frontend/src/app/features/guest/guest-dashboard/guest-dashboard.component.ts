import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { GuestService } from '../../../core/services/guest.service';

@Component({
  selector: 'app-guest-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="card">
      <h2>Guest Dashboard</h2>
      <p>Personalized recommendations will appear here after check-in.</p>
      <nav>
        <a routerLink="/guest/check-in">Check in</a> |
        <a routerLink="/guest/chat">Chat</a>
      </nav>
      <ul>
        <li *ngFor="let item of recommendations">{{ item.title }} - {{ item.description }}</li>
      </ul>
    </div>
  `
})
export class GuestDashboardComponent {
  private readonly guestService = inject(GuestService);
  recommendations: Array<{ id: string; title: string; description: string; category: string }> = [];

  ngOnInit(): void {
    this.guestService.getRecommendations().subscribe((items) => (this.recommendations = items));
  }
}
