import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { VehicleService } from '../services/vehicle.service';

@Component({
  selector: 'app-vehicles',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './vehicles.component.html',
  styleUrls: ['./vehicles.component.css']
})
export class VehiclesComponent implements OnInit {
  vehicles: any[] = [];
  vehicle: any = this.emptyVehicle(); // form model
  isEditMode = false;

  //  Search
  keyword: string = '';
  totalCount: number = 0;
  page: number = 1;
  pageSize: number = 5;

  Math = Math; //  Allow use of Math in HTML

  constructor(private vehicleService: VehicleService) {}

  ngOnInit(): void {
    this.loadVehicles();
  }

  // Load vehicles 
  loadVehicles(): void {
    this.vehicleService.getVehicles().subscribe({
      next: (response) => {
        console.log(' Vehicles API Response:', response);

        //  Extract the vehicles array safely
        const vehicles = Array.isArray(response)
          ? response
          : response.vehicles || [];

        //  Apply client-side search
        let filtered = vehicles;
        if (this.keyword.trim()) {
          const k = this.keyword.toLowerCase();
          filtered = vehicles.filter((v: any) =>
            v.vehicleNumber?.toLowerCase().includes(k) ||
            v.vehicleType?.toLowerCase().includes(k) ||
            v.makeOfVehicle?.toLowerCase().includes(k) ||
            v.modelNumber?.toLowerCase().includes(k) ||
            v.organisationName?.toLowerCase().includes(k)
          );
        }

        // Handle pagination
        this.totalCount = filtered.length;
        const start = (this.page - 1) * this.pageSize;
        this.vehicles = filtered.slice(start, start + this.pageSize);
      },
      error: (err) => console.error(' Error fetching vehicles:', err)
    });
  }

  //  Search handler
  onSearchChange(): void {
    this.page = 1;
    this.loadVehicles();
  }

  //  Page navigation
  changePage(newPage: number): void {
    if (newPage < 1 || newPage > Math.ceil(this.totalCount / this.pageSize)) return;
    this.page = newPage;
    this.loadVehicles();
  }

  //  Empty form model
  emptyVehicle() {
    return {
      vehicleID: 0,
      vehicleNumber: '',
      vehicleType: '',
      chassisNumber: '',
      engineNumber: '',
      manufacturingYear: '',
      loadCarryingCapacity: '',
      makeOfVehicle: '', 
      modelNumber: '',
      bodyType: '',
      organisationName: '',
      deviceID: '',
      userID: 0
    };
  }

  //  Add or Update vehicle
  saveVehicle(): void {
    if (this.isEditMode) {
      this.vehicleService.updateVehicle(this.vehicle.vehicleID, this.vehicle).subscribe({
        next: () => {
          alert(' Vehicle updated successfully!');
          this.loadVehicles();
          this.cancelEdit();
        },
        error: (err) => console.error(' Error updating vehicle:', err)
      });
    } else {
      this.vehicleService.addVehicle(this.vehicle).subscribe({
        next: () => {
          alert(' Vehicle added successfully!');
          this.loadVehicles();
          this.vehicle = this.emptyVehicle();
        },
        error: (err) => console.error('Error adding vehicle:', err)
      });
    }
  }

  // Edit handler
  editVehicle(v: any): void {
    this.vehicle = { ...v };
    this.isEditMode = true;
  }

  // Cancel edit
  cancelEdit(): void {
    this.isEditMode = false;
    this.vehicle = this.emptyVehicle();
  }

  // Delete
  deleteVehicle(id: number): void {
    if (confirm('Are you sure you want to delete this vehicle?')) {
      this.vehicleService.deleteVehicle(id).subscribe({
        next: () => {
          alert(' Vehicle deleted successfully!');
          this.loadVehicles();
        },
        error: (err) => console.error(' Error deleting vehicle:', err)
      });
    }
  }
}
