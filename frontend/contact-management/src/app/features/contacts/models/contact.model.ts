export interface PhoneNumber {
  id: number;
  type: string;
  value: string;
}

export interface Email {
  id: number;
  type: string;
  value: string;
}

export interface Tag {
  id: number;
  name: string;
}

export interface Contact {
  id: number;
  firstName: string;
  lastName: string;
  street: string | null;
  city: string | null;
  postalCode: string | null;
  country: string | null;
  description: string | null;
  phoneNumbers: PhoneNumber[];
  emails: Email[];
  tags: Tag[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface CreatePhoneNumber {
  type: string;
  value: string;
}

export interface CreateEmail {
  type: string;
  value: string;
}

export interface CreateContact {
  firstName: string;
  lastName: string;
  street?: string;
  city?: string;
  postalCode?: string;
  country?: string;
  description?: string;
  phoneNumbers: CreatePhoneNumber[];
  emails: CreateEmail[];
  tags: string[];
}