string[] names = new string[3];

names[0] = "Héctor";
names[1] = "Pedro";
names[2] = "Ana";

/*Iniicamos una variable i en 0 y la comparamos con la longitud del array: Un 
array tiene una propiedad que nos regresa su tamaño llamada "Length". 
Incrementamos i++ hasta que sea igual al tamaño del array. Recordemos que los 
array comienzan en 0*/

for (int i = 0; i < names.Length; i++){
    
    /*Para mostrar la información ponemos la variable i en [], la varíable i se 
    irá incrementando en cada iteración*/
    
    Console.WriteLine(names[i]);
}
