public class Evento

{
    string nome;
    int ingressosVendidos;
    int capacidadeMaxima;
    int vagasDisponiveis;

    public Evento(string nome, int capacidadeMaxima)
    {
        this.nome = nome;
        this.capacidadeMaxima = capacidadeMaxima;
        this.ingressosVendidos = ingressosVendidos;
        ingressosVendidos = 0;
    }

//método de venda 
    public void VenderIngressos(int quantidade)
    {

        if (quantidade <= capacidadeMaxima - ingressosVendidos)
        {
            ingressosVendidos = ingressosVendidos + quantidade;
            vagasDisponiveis = capacidadeMaxima - ingressosVendidos;
            Console.WriteLine($"Ingressos Vendidos: {ingressosVendidos}");
        }

        else
        {
            Console.WriteLine("Limite de venda de ingressos excedida!");
        }

    }

    public void Resumo()
    {
        Console.WriteLine("---------- RESUMO ----------");
        Console.WriteLine($"Evento: {nome}");
        Console.WriteLine($"Ingressos vendidos: {ingressosVendidos}");
        Console.WriteLine($"Vagas disponíveis: {vagasDisponiveis}");
    }
}

Evento SuicidioColetivo = new Evento("Suicídio Coletivo", 300);
SuicidioColetivo.VenderIngressos(230);
SuicidioColetivo.Resumo();