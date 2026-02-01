import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TaskService } from '../services/task.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-taskscomp',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './taskscomp.component.html',
  styleUrls: ['./taskscomp.component.css']
})
export class TaskscompComponent implements OnInit {

  tasks: any[] = [];

  taskForm = {
    title: '',
    description: '',
    isCompleted: false
  };

  editId: number | null = null;

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks() {
    this.taskService.getAll().subscribe(res => {
      this.tasks = res;
    });
  }

  saveTask() {
    if (!this.taskForm.title || this.taskForm.title.trim().length < 3) {
      Swal.fire('Validation Error', 'Title must be at least 3 characters', 'error');
      return;
    }

    if (!this.taskForm.description) {
      Swal.fire('Validation Error', 'Description is required', 'error');
      return;
    }

    if (this.editId === null) {
      this.taskService.create(this.taskForm).subscribe(() => {
        Swal.fire('Success', 'Task added successfully', 'success');
        this.resetForm();
        this.loadTasks();
      });
    } else {
      this.taskService.update(this.editId, this.taskForm).subscribe(() => {
        Swal.fire('Success', 'Task updated successfully', 'success');
        this.resetForm();
        this.loadTasks();
      });
    }
  }

  editTask(task: any) {
    this.editId = task.id;
    this.taskForm = {
      title: task.title,
      description: task.description,
      isCompleted: task.isCompleted
    };
  }

  deleteTask(id: number) {
    Swal.fire({
      title: 'Are you sure?',
      icon: 'warning',
      showCancelButton: true
    }).then(result => {
      if (result.isConfirmed) {
        this.taskService.delete(id).subscribe(() => {
          Swal.fire('Deleted!', 'Task deleted successfully', 'success');
          this.loadTasks();
        });
      }
    });
  }

  resetForm() {
    this.taskForm = { title: '', description: '', isCompleted: false };
    this.editId = null;
  }
}
