public class Ejemplo11
{
    //int[] numeros = { 1, 2, 3, 4, 5 };
    int[] numeros = Enumerable.Range(1, 5).ToArray();

    public Ejemplo11()
    {
        var numMayorA_3 = numeros.Where(r => r > 3).ToArray();

    }

}
