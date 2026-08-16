public class evento
{

    public string nome;
    public int capacidadeMaxima;
    public int ingressosVendidos;
    public int vagasRestantes;

    public evento(string nome, int capacidadeMaxima)
    {
        ingressosVendidos = 0;
        this.ingressosVendidos = ingressosVendidos;
        this.capacidadeMaxima = capacidadeMaxima;
        this.nome = nome;
        this.vagasRestantes = vagasRestantes;
    }

    public void venderIngressos(int ingressosVendidos)
    {

         this.ingressosVendidos = ingressosVendidos;

         int vagasRestantes = capacidadeMaxima - ingressosVendidos;

        if (ingressosVendidos < capacidadeMaxima)
        {
            vagasRestantes = capacidadeMaxima - ingressosVendidos;
            Console.WriteLine($"{ingressosVendidos} ingressos vendidos");
            Console.WriteLine($"{vagasRestantes} vagas restantes");
        }

        else
        {
            Console.WriteLine("Limite de vagas atingido! Tente vender um número menor de ingressos.");
        }    
    }

    public void exibirResumo()
    {

         int vagasRestantes = capacidadeMaxima - ingressosVendidos;

        Console.WriteLine("----------------Resumo-----------------");
        Console.WriteLine($"Evento: {nome}");
        Console.WriteLine($"Ingressos Vendidos: {ingressosVendidos}");
        Console.WriteLine($"Vagas restantes: {vagasRestantes}");
        Console.WriteLine("----------------Resumo-----------------");
    }
}

evento suicidioColetivo = new evento("Suicídio Coletivo", 300);
suicidioColetivo.venderIngressos(23);
suicidioColetivo.exibirResumo();

//código incompleto
//o código ta uma bosta. Se você colocar mais de 300, ele ainda vai armazenar na quantidade de ingressosVendidos mesmo que exceda o limite de vagas
//e em vagasRestantes, ele deixa mostrar número negativo, tipo -10 vagasRestantes