import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TaskscompComponent } from './taskscomp/taskscomp.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet,TaskscompComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'taskmanagementui';
}
