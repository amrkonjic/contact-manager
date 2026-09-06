import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ContactService } from '../services/contact.service';
import { Contact } from '../models/contact.model';

@Component({
  selector: 'app-contact-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './contact-list.html',
  styleUrl: './contact-list.css'
})
export class ContactList implements OnInit {
  contacts = signal<Contact[]>([]);
  totalCount = signal(0);

  constructor(private contactService: ContactService) {}

  ngOnInit(): void {
    this.contactService.getAll().subscribe(result => {
      this.contacts.set(result.items);
      this.totalCount.set(result.totalCount);
    });
  }
}