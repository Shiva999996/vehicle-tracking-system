import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../services/user.service';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.css']
})
export class UsersComponent implements OnInit {
  users: any[] = [];
  user: any = {}; // Holds form data
  isEditMode = false;

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  /** Load all users */
  loadUsers(): void {
    this.userService.getUsers().subscribe({
      next: (data) => {
        this.users = data;
        console.log('Users loaded:', data);
      },
      error: (err) => console.error('Error fetching users:', err)
    });
  }

  /* Add or update user */
  saveUser(): void {
    if (!this.user.name || !this.user.password) {
      alert('Please fill required fields: Name and Password');
      return;
    }

    if (this.isEditMode) {
      this.userService.updateUser(this.user.userID, this.user).subscribe({
        next: () => {
          this.loadUsers();
          this.cancelEdit();
        },
        error: (err) => console.error('Error updating user:', err)
      });
    } else {
      this.userService.addUser(this.user).subscribe({
        next: () => {
          this.loadUsers();
          this.user = {};
        },
        error: (err) => console.error('Error adding user:', err)
      });
    }
  }

  /* Edit selected user */
  editUser(u: any): void {
    this.user = { ...u };
    this.isEditMode = true;
  }

  /*  Cancel editing */
  cancelEdit(): void {
    this.user = {};
    this.isEditMode = false;
  }

  /* Delete user */
  deleteUser(id: number): void {
    if (confirm('Are you sure you want to delete this user?')) {
      this.userService.deleteUser(id).subscribe({
        next: () => this.loadUsers(),
        error: (err) => console.error('Error deleting user:', err)
      });
    }
  }
}
