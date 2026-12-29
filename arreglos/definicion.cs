/* Un arreglo se define por el tipo al inicio, en este caso string, seguido de 
dos corchetes [] luego sigue el nombre, es una variable, al final la palabra new 
seguido del tipo y entre corchetes su longitud [5], este array puede almacenar 5 
elementos. */

string[] beers = new string[5];

/* Para asignar un valor indicamos la posición o mejor dicho el índice del 
array, los arrays siempre comienzan en 0*/

beers[0] = "Erdinger";
beers[1] = "Delirium";
beers[2] = "Minerva";
beers[3] = "Corona";
beers[4] = "Paulaner";

Console.WriteLine($"La primer cerveza del array es: {beers[0]}");
