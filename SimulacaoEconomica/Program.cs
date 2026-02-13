using System;

class Program
{
    private static bool industriaAtivo;

    static void Main()
    {
        int pessoasAtivas = 1000;
        int pessoasAuxilio = 1200;

        int funcionariosPrefeitura = 125;
        double salarioPrefeitura = 20000;
        double caixaPrefeitura = 54900000;
        double bolsaAuxilio = 793.33;

        int funcionariosComercio = 250;
        double salarioComercio = 7500;
        double caixaComercio = 100000000;
        double custoReposicao = 75;
        double precoVenda = 203;

        int funcionariosIndustria = 625;
        double salarioIndustria = 10000;
        double caixaIndustria = 500000000;
        double custoProducao = 42.75;

        int anos = 0;
        int ciclosGestao = 0;

        bool comercioAtivo = true;
        bool industriaAtiva = true;

        for (int mes = 1; mes <= 12; mes++)
        {
           
            Console.WriteLine($"MÊS {mes}");         

            double impostosComercio = 0;
            double impostosIndustria = 0;
            double impostosPopulacao = 0;

            if (comercioAtivo)
            {
                double totalSalariosComercio = funcionariosComercio * salarioComercio;
                double impostosSalarioComercio = totalSalariosComercio * 0.61;
                double custoTotalComercio = totalSalariosComercio + impostosSalarioComercio;

                if (caixaComercio >= custoTotalComercio)
                {
                    caixaComercio -= custoTotalComercio;
                    caixaPrefeitura += impostosSalarioComercio;
                    impostosComercio += impostosSalarioComercio;
                }
                else
                {
                    Console.WriteLine("Comércio QUEBROU: não conseguiu pagar salários.");
                    comercioAtivo = false;
                }
            }

            if (industriaAtiva)
            {
                double totalSalariosIndustria = funcionariosIndustria * salarioIndustria;
                double impostosSalarioIndustria = totalSalariosIndustria * 0.61;
                double custoTotalIndustria = totalSalariosIndustria + impostosSalarioIndustria;

                if (caixaIndustria >= custoTotalIndustria)
                {
                    caixaIndustria -= custoTotalIndustria;
                    caixaPrefeitura += impostosSalarioIndustria;
                    impostosIndustria += impostosSalarioIndustria;
                }
                else
                {
                    Console.WriteLine("Indústria QUEBROU: não conseguiu pagar salários.");
                    industriaAtiva = false;
                }
            }

            double totalSalariosPrefeitura = funcionariosPrefeitura * salarioPrefeitura;
            if (caixaPrefeitura >= totalSalariosPrefeitura)
                caixaPrefeitura -= totalSalariosPrefeitura;
            else
                Console.WriteLine("Prefeitura não conseguiu pagar salários.");

            double totalAuxilio = pessoasAuxilio * bolsaAuxilio;
            if (caixaPrefeitura >= totalAuxilio)
                caixaPrefeitura -= totalAuxilio;
            else
                Console.WriteLine("Prefeitura não conseguiu pagar auxílio.");

            
            double impostoTrabalhadorComercio = funcionariosComercio * (salarioComercio * 0.25);
            double impostoTrabalhadorIndustria = funcionariosIndustria * (salarioIndustria * 0.25);
            double impostoTrabalhadorPrefeitura = funcionariosPrefeitura * (salarioPrefeitura * 0.25);

            caixaPrefeitura += impostoTrabalhadorComercio + impostoTrabalhadorIndustria + impostoTrabalhadorPrefeitura;
            impostosPopulacao += impostoTrabalhadorComercio + impostoTrabalhadorIndustria + impostoTrabalhadorPrefeitura;

            
            int itensVendidos = pessoasAtivas + pessoasAuxilio;

            if (comercioAtivo)
            {
                double valorVendaTotal = itensVendidos * precoVenda;
                double impostoVendaComercio = valorVendaTotal * 0.38;
                double lucroComercio = valorVendaTotal - impostoVendaComercio;

                caixaComercio += lucroComercio;
                caixaPrefeitura += impostoVendaComercio;
                impostosComercio += impostoVendaComercio;

                double custoReposicaoTotal = itensVendidos * custoReposicao;

                if (industriaAtiva && caixaComercio >= custoReposicaoTotal)
                {
                    caixaComercio -= custoReposicaoTotal;

                    double impostoVendaIndustria = custoReposicaoTotal * 0.18;
                    double valorLiquidoIndustria = custoReposicaoTotal - impostoVendaIndustria;

                    caixaIndustria += valorLiquidoIndustria;
                    caixaPrefeitura += impostoVendaIndustria;
                    impostosIndustria += impostoVendaIndustria;

                  
                    double custoProducaoTotal = itensVendidos * custoProducao;

                    if (caixaIndustria >= custoProducaoTotal)
                    {
                        caixaIndustria -= custoProducaoTotal;
                    }
                    else
                    {
                        Console.WriteLine("Indústria QUEBROU: não conseguiu produzir os itens.");
                        industriaAtivo = false;

                    }
                }
                else
                {
                    Console.WriteLine("Falha: Comércio não conseguiu comprar da Indústria.");
                    comercioAtivo = false;
                }
            }

            if (mes % 12 == 0)
            {
                anos++;
                if (anos % 4 == 0)
                    ciclosGestao++;
            }

            Console.WriteLine("\nSITUAÇÃO FINANCEIRA NO FINAL DO MÊS:");
            Console.WriteLine($"Prefeitura: R$ {caixaPrefeitura:N2}");
            Console.WriteLine($"Comércio:   R$ {caixaComercio:N2}");
            Console.WriteLine($"Indústria:  R$ {caixaIndustria:N2}");

            Console.WriteLine("\nIMPOSTOS PAGOS NO MÊS:");
            Console.WriteLine($"Comércio:   R$ {impostosComercio:N2}");
            Console.WriteLine($"Indústria:  R$ {impostosIndustria:N2}");
            Console.WriteLine($"População:  R$ {impostosPopulacao:N2}");
        }
        
        Console.WriteLine($"Total de anos simulados: {anos}");
    }
}
