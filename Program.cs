using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace N2_1
{
    internal class Program
    {
        // Ler os arquivos salvos
        static void LerArquivoSalvo(Dictionary<string, Dictionary<string, object>> animais)
        {
            int numlinhas = 0;
            if (File.Exists("anjos.txt"))
            {
                numlinhas = File.ReadAllLines("anjos.txt").Length;
                string[] linhaporlinha = File.ReadAllLines("anjos.txt");
                {
                    //ele pula 6 para ter certeza que vai de um animal ao outro
                    for (int i = 0; i < numlinhas; i += 6)
                    {
                        string codigo = linhaporlinha[i];

                        var informacoes = new Dictionary<string, object>
                {
                    { "Nome", linhaporlinha[i+1]},
                    { "Especie", linhaporlinha[i+2]},
                    { "Idade", linhaporlinha[i+3]},
                    { "Situacao",linhaporlinha[i+4] }
                };

                        animais.Add(codigo, informacoes);
                    }
                }
            }
        }
        // Opção 1 do menu
        static void CadastrarAnimal(Dictionary<string, Dictionary<string, object>> animais)
        {
            Console.Clear();
            Console.Write("Digite ID para o animal resgatado: ");
            string codigo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new Exception("O ID não pode ser nulo ou vazio.");
            }

            if (animais.ContainsKey(codigo))
            {
                throw new ArgumentException("ID já existente, tente novamente.");
            }

            Console.Write("Digite o nome do animal: ");
            string nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new Exception("O nome não pode ser nulo ou vazio.");
            }

            Console.Write("Digite a espécie do animal: ");
            string especie = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new Exception("A espécie não pode ser nula ou vazia.");
            }

            // não é necessario o throw new exception pois o formatexception já vai "receber" os possíveis erros aqui.
            Console.Write("Digite a idade do animal: ");
            int idade = int.Parse(Console.ReadLine());

            // "criando" o dictionary segundario, que se chamará informacoes, onde irá complilar os valores recebidos
            var informacoes = new Dictionary<string, object>
            {
                { "Nome", nome },
                { "Especie", especie },
                { "Idade", idade },
                { "Situacao", "Em Tratamento"}
            };

            //Adicionando tudo ao dictionary original.
            animais.Add(codigo, informacoes);

            Console.WriteLine($"Animal cadastrado com sucesso! ID: {codigo}.");
        }

        // Opção 2 do Menu
        static void AtualizarSituacao(Dictionary<string, Dictionary<string, object>> animais)
        {
            Console.Clear();
            Console.Write("Digite o ID do animal: ");
            string codigo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new Exception("O ID não pode ser nulo ou vazio.");
            }

            if (animais.ContainsKey(codigo))
            {
                string situacaoatual = Convert.ToString(animais[codigo]["Situacao"]);
                if (situacaoatual == "Em Tratamento")
                {
                    Console.WriteLine("A situação do animal foi mudada de 'Em Tratamento' para 'Disponível'");
                    animais[codigo]["Situacao"] = "Disponivel";
                }
                else if (situacaoatual == "Disponivel")
                {
                    Console.WriteLine("A situação do animal foi mudada de 'Disponivel' para 'Adotado'");
                    animais[codigo]["Situacao"] = "Adotado";
                }
                else
                {
                    Console.WriteLine("A situação do animal não pode mais ser mudada (já foi adotado).");
                }
            }
            // caso não ache o ID
            else
            {
                throw new KeyNotFoundException("ID não encontrado, tente novamente.");
            }
            }

        // Opção 3 do Menu
        static void ListarAnjos(Dictionary<string, Dictionary<string, object>> animais)
        {
            Console.Clear();
            Console.WriteLine("Listando todos os animais:\n");

            foreach (var anjo in animais)
            {
                string codigo = anjo.Key;
                var info = anjo.Value;

                // Nessa lista, vou colocar menos informações, pois se mostrasse todas as informações do animal, ficaria sem sentido a função de buscar o ID (pois na função de buscar o ID de um animal especifico, a intenção seria mostrar informações mais detalhadas, por isso aqui vai mostrar um pouco menos de informações)
                Console.WriteLine("----------------------------");
                Console.WriteLine($"ID: {codigo}");
                Console.WriteLine($"  Nome: {info["Nome"]}");
                Console.WriteLine($"  Situação: {info["Situacao"]}");
                Console.WriteLine("----------------------------");
            }
        }

        // Opção 4 do menu
        static void BuscarAnimal(Dictionary<string, Dictionary<string, object>> animais)
        {
            Console.Clear();
            Console.Write("Digite o ID do animal: ");
            string codigo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new Exception("O ID não pode ser nulo ou vazio.");
            }

            if (animais.ContainsKey(codigo))
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine($"ID: {codigo}");
                Console.WriteLine($"  Nome: {animais[codigo]["Nome"]}");
                Console.WriteLine($"  Espécie: {animais[codigo]["Especie"]}");
                Console.WriteLine($"  Idade: {animais[codigo]["Idade"]}");
                Console.WriteLine($"  Situação: {animais[codigo]["Situacao"]}");
                Console.WriteLine("----------------------------");
            }
            else
            {
                throw new KeyNotFoundException("ID não encontrado, por favor, tente novamente.");
            }
        }
        static void Main(string[] args)
        {
            bool menu = true;
            int escolha;

            Dictionary<string, Dictionary<string, object>> animais = new Dictionary<string, Dictionary<string, object>>();
            LerArquivoSalvo(animais);
            while (menu)
            {
                Console.Clear();
                Console.WriteLine("=== Projeto Salvadores de Anjos ===");
                Console.WriteLine("Iniciativa da Fac. Eng. Salvador Arena");
                Console.WriteLine("\n1. Cadastrar novo animal resgatado \n2. Atualizar situação do animal \n3. Listar anjos \n4. Buscar animal por ID \n0. Sair");

                try
                {
                    escolha = Int32.Parse(Console.ReadLine());
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Erro: Digite apenas números válidos para escolher uma opção!");
                    Console.WriteLine("Pressione alguma tecla para continuar.");
                    Console.ReadKey();
                    continue;
                }

                switch(escolha)
                {
                    case 0:
                        menu = false;
                        Console.WriteLine("Obrigado por utilizar o programa! Pressione qualquer tecla para finalizar.");
                        Console.ReadKey();
                        int cont = 0;

                        // Salvando dados no arquivo
                        foreach(var anjo in animais)
                        {
                            
                            string id = anjo.Key;
                            var info = anjo.Value;
                            if (cont == 0)
                            {
                                // o primeiro possui writealltext para evitar repetição de dados
                                File.WriteAllText("anjos.txt", id);
                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Nome"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Especie"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Idade"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Situacao"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Environment.NewLine);
                                cont++;
                            }
                            else
                            {
                                File.AppendAllText("anjos.txt", id);

                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Nome"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Especie"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Idade"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Convert.ToString(info["Situacao"]));
                                File.AppendAllText("anjos.txt", Environment.NewLine + Environment.NewLine);
                            }
                        }
                        break;

                    case 1:
                        try
                        {
                            CadastrarAnimal(animais);
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        break;

                    case 2:
                        try
                        {
                            AtualizarSituacao(animais);
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        break;

                    case 3:
                        ListarAnjos(animais);
                        Console.WriteLine("\nPressione alguma tecla para continuar.");
                        Console.ReadKey();
                        break;

                    case 4:
                        try
                        {
                            BuscarAnimal(animais);
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                            Console.WriteLine("Pressione alguma tecla para continuar.");
                            Console.ReadKey();
                        }
                        break;

                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        Console.WriteLine("Pressione alguma tecla para continuar.");
                        Console.ReadKey();
                        break;
                }

            }
        }
    }
}
