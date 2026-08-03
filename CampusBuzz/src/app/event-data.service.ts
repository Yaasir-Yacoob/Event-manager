import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { event } from "./event-model";

@Injectable({
    providedIn :'root',
})
export class EventDataService{
    private apiURL ='https://localhost:7081/api/Event';
    constructor(private http:HttpClient){ }

    GetAllEvents():Observable<event[]>{
        return this.http.get<event[]>(this.apiURL);
    }
    GetEventById(id : number):Observable<event>{
        return this.http.get<event>(`${this.apiURL}/${id}`);
    }
    UpdateEvent(id : number,UpdatedEvent: event):Observable<any>{
        return this.http.put(`${this.apiURL}/${id}`,UpdatedEvent);
    }
    DeleteEvent(id:number):Observable<any>{
        return this.http.delete(`${this.apiURL}/${id}`);
    }
    AddEvent(newEvent : event):Observable<event>{
        return this.http.post<event>(this.apiURL, newEvent);
    }
}