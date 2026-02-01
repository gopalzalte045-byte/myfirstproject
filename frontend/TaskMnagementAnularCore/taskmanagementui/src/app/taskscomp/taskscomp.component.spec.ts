import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TaskscompComponent } from './taskscomp.component';

describe('TaskscompComponent', () => {
  let component: TaskscompComponent;
  let fixture: ComponentFixture<TaskscompComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TaskscompComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TaskscompComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
