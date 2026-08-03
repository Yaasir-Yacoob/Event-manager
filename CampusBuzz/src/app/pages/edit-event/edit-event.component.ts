import { Component } from '@angular/core';
import { EventDataService } from '../../event-data.service';
import { event } from '../../event-model';
import { CommonModule } from '@angular/common';
import { RouterModule,ActivatedRoute,Router } from '@angular/router';
import {FormsModule} from '@angular/forms';
import { OnInit } from '@angular/core';
import {MatButtonModule} from '@angular/material/button';
import {MatInputModule} from '@angular/material/input';
import {MatFormFieldModule} from '@angular/material/form-field';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-edit-event',
  imports: [RouterModule,CommonModule,MatFormFieldModule,MatInputModule,FormsModule,MatButtonModule,MatCardModule],
  templateUrl: './edit-event.component.html',
  styleUrl: './edit-event.component.css'
})
export class EditEventComponent implements OnInit { 

 Event: event={id:0,eventTitle:'',eventPrice:0,eventLocation:''};
 constructor(private eventserv:EventDataService, private router: Router ,private route:ActivatedRoute){}

 ngOnInit() : void
 {
  const id=Number(this.route.snapshot.paramMap.get('id'));
  if (id)
    {
       this.eventserv.GetEventById(id).subscribe({
            next: (data)=>
        {
            this.Event=data;
        },
        error:(err)=> console.error("Error fetching the event details",err)
    })
  }
 }
 Submit(): void 
 {
    this.eventserv.UpdateEvent(this.Event.id, this.Event).subscribe({
      next: () =>
     {
        alert("Event successfully updated!");
        this.router.navigate(['/event-listing']); 
      },
      error: (err) => 
      {
        alert("Failed to save changes.");
      }
    });
  }
}
