using System;
namespace Atividade
{
    class Program
    {
        static void Main(string[] args)
        {
            float val_pag;
            Console.WriteLine("imformar Nome");
            string var_nome = Console.ReadLine();
            Console.WriteLine("informar endereço");
            string var_endereco = Console.ReadLine();
            Console.WriteLine("pessoa fisica (f) ou juridica (j) ?");
            string var_tipo = Console.ReadLine();
            if (var_tipo == "f")
            {
                // --- pessoa Fisica ---
                pessoa_Fisica pf = new pessoa_Fisica();
                pf.nome = var_nome;
                pf.endereco = var_endereco;
                Console.WriteLine("informar CPF:");
                pf.cpf = Console.ReadLine();
                Console.WriteLine("informar RG:");
                pf.rg = Console.ReadLine();
                Console.WriteLine("informar valor de compra:");
                val_pag = float.Parse(Console.ReadLine());
                pf.pagar_imposto(val_pag);
                Console.WriteLine("--------- pessoa Fisica ---------");

                Console.WriteLine("Nome ...........: " + pf.nome);
                Console.WriteLine("Endereço .......: " + pf.endereco);
                Console.WriteLine("CPF ............: " + pf.cpf);
                Console.WriteLine("RG .............: " + pf.rg);
                Console.WriteLine("valor de compra : " + pf.valor.ToString("C"));
                Console.WriteLine("imposto ........: " + pf.valor_imposto.ToString("C"));
                Console.WriteLine("total a pagar   : " + pf.total.ToString("C"));
            }
            if (var_tipo == "j")
            {
                // pessoa Juridica
                pessoa_Juridica pj = new pessoa_Juridica();
                pj.nome = var_nome;
                pj.endereco = var_endereco;
                Console.WriteLine("informar CNPJ:");
                pj.cnpj = Console.ReadLine();
                Console.WriteLine("informar IE:");
                pj.ie = Console.ReadLine();
                Console.WriteLine("informar valor de compra:");
                val_pag = float.Parse(Console.ReadLine());
                pj.pagar_imposto(val_pag);
                Console.WriteLine("-------- pessoa Juridica --------");
                Console.WriteLine("Nome ...........:" + pj.nome);
                Console.WriteLine("Endereço .......:" + pj.endereco);
                Console.WriteLine("CNPJ ...........:" + pj.cnpj);
                Console.WriteLine("IE .............:" + pj.ie);
                Console.WriteLine("valor de compra :" + pj.valor.ToString("C"));
                Console.WriteLine("imposto ........:" + pj.valor_imposto.ToString("C"));
                Console.WriteLine("total a pagar   :" + pj.total.ToString("C"));
            }
        }
    }
}
