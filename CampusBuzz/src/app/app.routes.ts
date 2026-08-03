import { Routes } from '@angular/router';
import { AddEventComponent } from './pages/add-event/add-event.component';
import { EditEventComponent } from './pages/edit-event/edit-event.component';
import { EventListingComponent } from './pages/event-listing/event-listing.component';

export const routes: Routes = [
    {path: '',redirectTo:'event-listing',pathMatch:'full'}, //set event listing page as default page
    {path:'event-listing',component:EventListingComponent},
    {path:'add-event',component:AddEventComponent},
    {path:'edit-event/:id',component:EditEventComponent}
];
