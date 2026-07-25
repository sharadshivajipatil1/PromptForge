import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_BASE_URL = 'http://localhost:5189/api';
import { ForecastSummary, RecommendationItem, TaskSummary } from '../models/app.models';

@Injectable({ providedIn: 'root' })
export class GuestService {
  private readonly http = inject(HttpClient);

  getRecommendations(): Observable<RecommendationItem[]> {
    return this.http.get<RecommendationItem[]>(`${API_BASE_URL}/personalization/me`);
  }

  sendChat(message: string): Observable<{ replyInGuestLanguage: string }> {
    return this.http.post<{ replyInGuestLanguage: string }>(`${API_BASE_URL}/chat`, { message });
  }

  sendOtp(reservationCode: string): Observable<{ demoOtp?: string }> {
    return this.http.post<{ demoOtp?: string }>(`${API_BASE_URL}/checkin/send-otp`, { reservationCode });
  }

  verifyOtp(otp: string): Observable<{ verified: boolean }> {
    return this.http.post<{ verified: boolean }>(`${API_BASE_URL}/checkin/verify-otp`, { otp });
  }

  checkIn(reservationCode: string): Observable<{ isCheckedIn: boolean }> {
    return this.http.post<{ isCheckedIn: boolean }>(`${API_BASE_URL}/checkin`, { reservationCode, guestId: '' });
  }

  checkOut(): Observable<{ isCheckedIn: boolean }> {
    return this.http.post<{ isCheckedIn: boolean }>(`${API_BASE_URL}/checkin/checkout`, {});
  }
}
