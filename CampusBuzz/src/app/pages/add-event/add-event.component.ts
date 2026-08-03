import { Component } from '@angular/core';
import { EventDataService } from '../../event-data.service';
import { event } from '../../event-model';
import { CommonModule } from '@angular/common';
import { RouterModule,Router } from '@angular/router';
import {FormsModule} from '@angular/forms';
import {MatButtonModule} from '@angular/material/button';
import {MatInputModule} from '@angular/material/input';
import {MatFormFieldModule} from '@angular/material/form-field';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-add-event',
  imports: [RouterModule,CommonModule,MatFormFieldModule,MatInputModule,FormsModule,MatButtonModule,MatCardModule],
  templateUrl: './add-event.component.html',
  styleUrl: './add-event.component.css'
})
export class AddEventComponent {

Event: event={id:0,eventTitle:'',eventPrice:0,eventLocation:''};
 constructor(private eventserv:EventDataService, private router: Router ){}

 Submit(): void {
    this.eventserv.AddEvent(this.Event).subscribe({
      next: () => {
        alert("Event successfully created!");
        this.router.navigate(['/event-listing']); 
      },
      error: (err) => {
        alert("Failed to create the event.");
      }
    });
  }
}
