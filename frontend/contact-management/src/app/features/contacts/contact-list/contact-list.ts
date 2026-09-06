import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ContactService } from '../services/contact.service';
import { Contact } from '../models/contact.model';

@Component({
  selector: 'app-contact-list',
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './contact-list.html',
  styleUrl: './contact-list.css'
})
export class ContactList implements OnInit {
  contacts = signal<Contact[]>([]);
  totalCount = signal(0);

  search = '';
  tag = '';
  page = 1;
  pageSize = 2;
  sortBy = 'lastName';
  sortDescending = false;

  get totalPages(): number {
    return Math.ceil(this.totalCount() / this.pageSize) || 1;
  }

  constructor(private contactService: ContactService) {}

  ngOnInit(): void {
    this.loadContacts();
  }

  loadContacts(): void {
    this.contactService.getAll({
      search: this.search || undefined,
      tag: this.tag || undefined,
      page: this.page,
      pageSize: this.pageSize,
      sortBy: this.sortBy,
      sortDescending: this.sortDescending
    }).subscribe(result => {
      this.contacts.set(result.items);
      this.totalCount.set(result.totalCount);
    });
  }

  onSearchChange(): void {
    this.page = 1; 
    this.loadContacts();
  }

  onSortChange(field: string): void {
    if (this.sortBy === field) {
      this.sortDescending = !this.sortDescending;
    } else {
      this.sortBy = field;
      this.sortDescending = false;
    }
    this.loadContacts();
  }

  nextPage(): void {
    if (this.page < this.totalPages) {
      this.page++;
      this.loadContacts();
    }
  }

  prevPage(): void {
    if (this.page > 1) {
      this.page--;
      this.loadContacts();
    }
  }
}