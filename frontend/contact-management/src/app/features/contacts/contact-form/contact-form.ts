import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormArray, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ContactService } from '../services/contact.service';
import { Contact, CreateContact } from '../models/contact.model';

@Component({
  selector: 'app-contact-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './contact-form.html',
  styleUrl: './contact-form.css'
})
export class ContactForm implements OnInit {
  form: FormGroup;
  isEditMode = signal(false);
  contactId: number | null = null;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private contactService: ContactService
  ) {
    this.form = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      street: [''],
      city: [''],
      postalCode: [''],
      country: [''],
      description: [''],
      phoneNumbers: this.fb.array([]),
      emails: this.fb.array([]),
      tags: ['']
    });
  }

  get phoneNumbers(): FormArray {
    return this.form.get('phoneNumbers') as FormArray;
  }

  get emails(): FormArray {
    return this.form.get('emails') as FormArray;
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');

    if (idParam) {
      this.isEditMode.set(true);
      this.contactId = Number(idParam);

      this.contactService.getById(this.contactId).subscribe(contact => {
        this.form.patchValue({
          firstName: contact.firstName,
          lastName: contact.lastName,
          street: contact.street,
          city: contact.city,
          postalCode: contact.postalCode,
          country: contact.country,
          description: contact.description,
          tags: contact.tags.map(t => t.name).join(', ')
        });

        contact.phoneNumbers.forEach(p =>
          this.phoneNumbers.push(this.fb.group({ type: [p.type], value: [p.value] }))
        );
        contact.emails.forEach(e =>
          this.emails.push(this.fb.group({ type: [e.type], value: [e.value] }))
        );
      });
    }
  }

  addPhone(): void {
    this.phoneNumbers.push(this.fb.group({ type: [''], value: [''] }));
  }

  removePhone(index: number): void {
    this.phoneNumbers.removeAt(index);
  }

  addEmail(): void {
    this.emails.push(this.fb.group({ type: [''], value: [''] }));
  }

  removeEmail(index: number): void {
    this.emails.removeAt(index);
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.value;
    const dto: CreateContact = {
      firstName: raw.firstName,
      lastName: raw.lastName,
      street: raw.street,
      city: raw.city,
      postalCode: raw.postalCode,
      country: raw.country,
      description: raw.description,
      phoneNumbers: raw.phoneNumbers,
      emails: raw.emails,
      tags: raw.tags
        ? raw.tags.split(',').map((t: string) => t.trim()).filter((t: string) => t.length > 0)
        : []
    };

    if (this.isEditMode() && this.contactId) {
      this.contactService.update(this.contactId, dto).subscribe(() => {
        this.router.navigate(['/contacts', this.contactId]);
      });
    } else {
      this.contactService.create(dto).subscribe(created => {
        this.router.navigate(['/contacts', created.id]);
      });
    }
  }
}