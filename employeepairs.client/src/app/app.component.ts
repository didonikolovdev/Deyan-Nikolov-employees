import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';

interface EmployeePair {
  employeeID1: number,
  employeeID2: number,
  projectID: number,
  daysWorked: number,
  longestTogether: boolean
}


@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {


  public employeepairs: EmployeePair[] = [];
  public errorMessage: string = '';

  constructor(private http: HttpClient) {}

  ngOnInit() { }


  onFileSelected(event: any) {
    const file: File = event.target.files[0];

    if (file) {
      const formData = new FormData();
      // "file" here must match the parameter name in your C# controller
      formData.append("file", file, file.name);

      this.employeepairs.length = 0;

      this.http.post<EmployeePair[]>('/employeepairing/upload', formData)
        .subscribe({
          next: (response) => {
            this.employeepairs = response;
            this.errorMessage = '';
          },
          error: (error) => this.errorMessage = error.error
        });
    }
  }

  title = 'employeepairs.client';
}
