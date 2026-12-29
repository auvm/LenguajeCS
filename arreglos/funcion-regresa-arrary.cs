/* Definimos una función Generate que regresa un array int[],
   esta funcuón recibe como parámetro la longitud que deseamos
*/

int[] Generate(int length){
    //Creamos un array interno con la longitud recibida
    int[] numbers = new int[length];

    //Repetimos hasta llegar a la longitud recibida
    for(int i = 0; i < length; i++){
        /* Vamos llenando el array con el valor que tiene i + 1,
           el resultado de i + 1 se guarda en el array
        */
        numbers[i] = i + 1;
    }

    //Regresamos el array con los valores
    return numbers;
}

//Ejecutamos la función y tendremos un array ya con valores
int[] numbers = Generate(10);

//Podemos recorrer el array generado
for(int i = 0; i < numbers.Length; i++){
    Console.WriteLine(numbers[i]);
}