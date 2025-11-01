import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UserService } from '../services/user.service';
import { VehicleService } from '../services/vehicle.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  totalUsers = 0;
  totalVehicles = 0;
  currentYear: number = new Date().getFullYear();

  constructor(
    private userService: UserService,
    private vehicleService: VehicleService
  ) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    //  Get total users
    this.userService.getUsers().subscribe({
      next: (data) => {
        this.totalUsers = Array.isArray(data) ? data.length : 0;
      },
      error: (err) => console.error('Error fetching users:', err)
    });

    //  Get total vehicles (handle both API formats)
    this.vehicleService.getVehicles().subscribe({
      next: (data) => {
        if (Array.isArray(data)) {
          this.totalVehicles = data.length;
        } else if (data && Array.isArray(data.vehicles)) {
          this.totalVehicles = data.vehicles.length;
        } else {
          this.totalVehicles = 0;
        }
      },
      error: (err) => console.error('Error fetching vehicles:', err)
    });
  }
}
