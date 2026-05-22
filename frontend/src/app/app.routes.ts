import { Routes } from '@angular/router';
import { AuthGuard } from './shared/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'dashboard',
    canActivate: [AuthGuard],
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'students',
    canActivate: [AuthGuard],
    data: { roles: ['Admin', 'Faculty'] },
    loadComponent: () => import('./features/students/students-list/students-list.component').then(m => m.StudentsListComponent)
  },
  {
    path: 'students/:id',
    canActivate: [AuthGuard],
    loadComponent: () => import('./features/students/student-detail/student-detail.component').then(m => m.StudentDetailComponent)
  },
  {
    path: 'courses',
    canActivate: [AuthGuard],
    loadComponent: () => import('./features/courses/courses-list/courses-list.component').then(m => m.CoursesListComponent)
  },
  {
    path: 'departments',
    canActivate: [AuthGuard],
    data: { roles: ['Admin', 'DepartmentHead'] },
    loadComponent: () => import('./features/departments/departments-list/departments-list.component').then(m => m.DepartmentsListComponent)
  },
  {
    path: 'access-denied',
    loadComponent: () => import('./shared/pages/access-denied/access-denied.component').then(m => m.AccessDeniedComponent)
  },
  {
    path: '**',
    redirectTo: 'dashboard'
  }
];