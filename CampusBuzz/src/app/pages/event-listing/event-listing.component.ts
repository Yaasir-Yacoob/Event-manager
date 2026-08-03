import { Component } from '@angular/core';
import { OnInit } from '@angular/core';
import { EventDataService } from '../../event-data.service';
import {MatCardModule} from '@angular/material/card'; 
import { event } from '../../event-model';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatButton } from "@angular/material/button";

@Component({
  selector: 'app-event-listing',
  imports: [RouterModule, MatCardModule, CommonModule, MatButton],
  templateUrl: './event-listing.component.html',
  styleUrl: './event-listing.component.css'
})
export class EventListingComponent implements OnInit{
  events:event[]=[];
 constructor(private eventserv:EventDataService){}

   ngOnInit(): void 
  {
   this.eventserv.GetAllEvents().subscribe(data=>{this.events=data.reverse();})
  }

 deleteEvent(id:number):void
 {
    this.eventserv.DeleteEvent(id).subscribe({
      next: ()=>
    {
        this.events=this.events.filter(e=>e.id !==id);
        alert("Event deleted successfully");
    },
    error: (err)=>
    {
      console.error("error deleting event",err);
      alert("Error deleting this event.");
    }
  })
 }
}
