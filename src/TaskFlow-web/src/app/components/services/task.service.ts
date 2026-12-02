import { Injectable } from "@angular/core"; //Permite ao Ang reconhecer esta classe para outras partes da app
import { HttpClient } from "@angular/common/http"; //Permite fazer pedidos HTTP para o backend

@Injectable({
  providedIn: 'root' //App inteira
})
export class TaskService {
private readonly apiUrl = 'http://localhost:5052/api/task';

constructor(private http: HttpClient) {}
}