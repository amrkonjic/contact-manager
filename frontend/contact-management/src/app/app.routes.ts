import { Routes } from '@angular/router';
import { ContactList } from './features/contacts/contact-list/contact-list';
import { ContactDetail } from './features/contacts/contact-detail/contact-detail';
import { ContactForm } from './features/contacts/contact-form/contact-form';

export const routes: Routes = [
  { path: '', redirectTo: 'contacts', pathMatch: 'full' },
  { path: 'contacts', component: ContactList },
  { path: 'contacts/new', component: ContactForm },
  { path: 'contacts/:id', component: ContactDetail },
  { path: 'contacts/:id/edit', component: ContactForm },
];