export interface Vehicle {
  vehicleID: number;
  vehicleNumber: string;
  vehicleType: string;
  chassisNumber: string;
  engineNumber: string;
  manufacturingYear: number;
  loadCarryingCapacity: string;
  make: string;
  modelNumber: string;
  bodyType: string;
  organisationName: string;
  deviceID: string;
}

export interface User {
  userID: number;
  name: string;
  password: string;
  mobileNumber: string;
  organization: string;
  address: string;
  email: string;
  location: string;
  photoPath: string;
  vehicles: Vehicle[];
}
