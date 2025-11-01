import { Routes } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { UsersComponent } from './users/users.component';
import { VehiclesComponent } from './vehicles/vehicles.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'users', component: UsersComponent },
  { path: 'vehicles', component: VehiclesComponent },
   { path: 'vehicles/add', component: VehiclesComponent },
    { path: 'users/add', component: UsersComponent },
];
