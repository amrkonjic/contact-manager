import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ContactService } from '../services/contact.service';
import { Contact } from '../models/contact.model';

@Component({
  selector: 'app-contact-detail',
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './contact-detail.html',
  styleUrl: './contact-detail.css'
})
export class ContactDetail implements OnInit {
  contact = signal<Contact | null>(null);
  notFound = signal(false);
  newTagName = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private contactService: ContactService
  ) {}

  ngOnInit(): void {
    this.loadContact();
  }

  loadContact(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.contactService.getById(id).subscribe({
      next: (contact) => this.contact.set(contact),
      error: () => this.notFound.set(true)
    });
  }

  onDelete(): void {
    const current = this.contact();
    if (!current) return;

    const confirmed = confirm(
      `Sigurno želiš obrisati kontakt ${current.firstName} ${current.lastName}?`
    );
    if (!confirmed) return;

    this.contactService.delete(current.id).subscribe(() => {
      this.router.navigate(['/contacts']);
    });
  }

  onAddTag(): void {
    const current = this.contact();
    const name = this.newTagName.trim();
    if (!current || !name) return;

    this.contactService.addTag(current.id, name).subscribe(() => {
      this.newTagName = '';
      this.loadContact(); // osvježi kontakt da se novi tag pojavi
    });
  }

  onRemoveTag(tagName: string): void {
    const current = this.contact();
    if (!current) return;

    this.contactService.removeTag(current.id, tagName).subscribe(() => {
      this.loadContact();
    });
  }
}