import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Contact,
  PagedResult,
  CreateContact
} from '../models/contact.model';

@Injectable({
  providedIn: 'root'
})
export class ContactService {

  private readonly baseUrl = 'http://localhost:5027/api/contacts';

  constructor(private http: HttpClient) {}

  getAll(params?: {
    search?: string;
    tag?: string;
    page?: number;
    pageSize?: number;
    sortBy?: string;
    sortDescending?: boolean;
  }): Observable<PagedResult<Contact>> {

    let httpParams = new HttpParams();

    if (params?.search) {
      httpParams = httpParams.set('search', params.search);
    }

    if (params?.tag) {
      httpParams = httpParams.set('tag', params.tag);
    }

    if (params?.page) {
      httpParams = httpParams.set('page', params.page);
    }

    if (params?.pageSize) {
      httpParams = httpParams.set('pageSize', params.pageSize);
    }

    if (params?.sortBy) {
      httpParams = httpParams.set('sortBy', params.sortBy);
    }

    if (params?.sortDescending !== undefined) {
      httpParams = httpParams.set(
        'sortDescending',
        params.sortDescending
      );
    }

    return this.http.get<PagedResult<Contact>>(
      this.baseUrl,
      { params: httpParams }
    );
  }

  getById(id: number): Observable<Contact> {
    return this.http.get<Contact>(
      `${this.baseUrl}/${id}`
    );
  }

  create(contact: CreateContact): Observable<Contact> {
    return this.http.post<Contact>(
      this.baseUrl,
      contact
    );
  }

  update(
    id: number,
    contact: CreateContact
  ): Observable<void> {
    return this.http.put<void>(
      `${this.baseUrl}/${id}`,
      contact
    );
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/${id}`
    );
  }

  addTag(contactId: number, tagName: string): Observable<void> {
  return this.http.post<void>(
    `${this.baseUrl}/${contactId}/tags`,
    JSON.stringify(tagName),
    { headers: { 'Content-Type': 'application/json' } }
  );
}

  removeTag(
    contactId: number,
    tagName: string
  ): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/${contactId}/tags/${encodeURIComponent(tagName)}`
    );
  }
}