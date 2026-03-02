using System;

class Pessoa
{
    
    //metodo 01
    public void apresentar()
    {
        Console.WriteLine("ola");
    }
    //metod 02
    public void apresentar(string Nome)
    {
        Console.WriteLine("ola"+Nome);
        
    }
    //metodo 03
    public void apresentar(string Nome, int Idade)
    {
        Console.WriteLine("ola "+Nome+" voce tem"+Idade+" anos");
    }
}