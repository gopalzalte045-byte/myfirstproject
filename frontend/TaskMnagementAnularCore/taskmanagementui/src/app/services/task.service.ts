import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';


@Injectable({
  providedIn: 'root'
})
export class TaskService {
    apiUrl = 'https://localhost:7208/api/Task';

   constructor(private http: HttpClient) {}

    getAll() {
    return this.http.get<any[]>(this.apiUrl);
  }

  create(task: any) {
    return this.http.post(this.apiUrl, task);
  }

  update(id: number, task: any) {
    return this.http.put(`${this.apiUrl}/${id}`, task);
  }

  delete(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
