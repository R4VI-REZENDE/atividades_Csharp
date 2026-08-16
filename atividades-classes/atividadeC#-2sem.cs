string resposta;

do {

    Console.WriteLine("---Calculadora Infinita---");
    Console.WriteLine("Qual operação deseja realizar?");
    Console.WriteLine("1- Soma");
    Console.WriteLine("2- Subtração");
    Console.WriteLine("3- Multiplicação");
    Console.WriteLine("4- Divisão");

    int operacao = Convert.ToInt32(Console.ReadLine());

    if (operacao == 1) {
    Console.WriteLine("Ok! Agora escolha os números que deseja somar\n\nPrimeiro número:");
    int num1 = Convert.ToInt32(Console.ReadLine());
    
    Console.WriteLine("Segundo número:");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"A soma requisitada é equivalente à: {num1 + num2}");
    }

    else if (operacao == 2) {
    Console.WriteLine("Ok! Agora escolha os números que deseja subtrair\n\nPrimeiro número:");
    int num1 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Segundo número:");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"A subtração requisitada é equivalente à: {num1 - num2}");
    }

    else if (operacao == 3) {
    Console.WriteLine("Ok! Agora escolha os números que deseja multiplicar\n\nPrimeiro número:");
    int num1 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Segundo número:");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"A multiplicação requisitada é equivalente à: {num1 * num2}");
    }

    else if (operacao == 4) {
    Console.WriteLine("Ok! Agora escreva os números que deseja dividir:\n\nPrimeiro número:");
    int num1 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Segundo número:");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"A divisão requisitada é equivalente à: {num1 / num2}");
    }

    else {
    Console.WriteLine("Erro, Insira uma opção válida");
    }


    Console.WriteLine("Realizar outra operação? (S/N)");
    string resposta = Console.ReadLine();
        do {
            Console.WriteLine("Resposta inválida, por favor tente novamente");
            Console.WriteLine("Realizar outra operação? (S/N)");
            resposta = Console.ReadLine();
        } while (resposta != "S" && resposta != "N");


    Console.Clear();
} while (resposta != "N");

