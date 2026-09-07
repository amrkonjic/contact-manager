import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ContactService } from '../services/contact.service';
import { Contact } from '../models/contact.model';

@Component({
  selector: 'app-contact-detail',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './contact-detail.html',
  styleUrl: './contact-detail.css'
})
export class ContactDetail implements OnInit {
  contact = signal<Contact | null>(null);
  notFound = signal(false);

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private contactService: ContactService
  ) {}

  ngOnInit(): void {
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
}