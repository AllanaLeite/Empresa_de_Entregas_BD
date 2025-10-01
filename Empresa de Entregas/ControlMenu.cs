using System;

namespace EmpresaDeEncomendas
{
    class ControlMenu
    {
        private ControlEndereco controlEndereco;
        private ControlCliente controlCliente;
        private ControlRoteiro controlRoteiro;
        private ControlEntregador controlEntregador;
        private ControlVeiculo controlVeiculo;
        private ControlEncomenda controlEncomenda;

        public ControlMenu()
        {
            // Instanciando todos os Controls
            controlEndereco = new ControlEndereco();
            controlCliente = new ControlCliente();
            controlRoteiro = new ControlRoteiro();
            controlEntregador = new ControlEntregador();
            controlVeiculo = new ControlVeiculo();
            controlEncomenda = new ControlEncomenda();
        }

        public void Menu()
        {
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\nMENU PRINCIPAL");
                Console.WriteLine("1. Endereços");
                Console.WriteLine("2. Clientes");
                Console.WriteLine("3. Roteiros");
                Console.WriteLine("4. Entregadores");
                Console.WriteLine("5. Veículos");
                Console.WriteLine("6. Encomendas");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");
                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 1: MenuEndereco();
                        break;

                    case 2: MenuCliente();
                        break;

                    case 3: MenuRoteiro();
                        break;

                    case 4: MenuEntregador(); 
                        break;

                    case 5: MenuVeiculo(); 
                        break;

                    case 6: MenuEncomenda();
                        break;

                    case 0: Console.WriteLine("Saindo..."); 
                        break;

                    default: Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        //--- MENUS INDIVIDUAIS ---//
        private void MenuEndereco()
        {
            int opc = -1;
            while (opc != 0)
            {
                Console.WriteLine("\nENDEREÇOS");
                Console.WriteLine("1. Inserir");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Consultar por código");
                Console.WriteLine("4. Atualizar");
                Console.WriteLine("5. Excluir");
                Console.WriteLine("0. Voltar");
                opc = Convert.ToInt32(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Informe logradouro: "); string log = Console.ReadLine();
                        Console.WriteLine("Informe número: "); int num = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe cidade: "); string cid = Console.ReadLine();
                        Console.WriteLine("Informe estado: "); string est = Console.ReadLine();
                        Console.WriteLine("Informe país: "); string pais = Console.ReadLine();
                        Console.WriteLine("Informe CEP: "); string cep = Console.ReadLine();
                        controlEndereco = new ControlEndereco(log, num, cid, est, pais, cep);
                        break;
                    case 2: controlEndereco.Imprimir();
                        break;

                    case 3: controlEndereco.ConsultarPorCodigo();
                        break;

                    case 4: controlEndereco.Atualizar();
                        break;

                    case 5: controlEndereco.Excluir(); 
                        break;
                }
            }
        }

        private void MenuCliente()
        {
            int opc = -1;
            while (opc != 0)
            {
                Console.WriteLine("\nCLIENTES");
                Console.WriteLine("1. Inserir");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Consultar por código");
                Console.WriteLine("4. Atualizar");
                Console.WriteLine("5. Excluir");
                Console.WriteLine("0. Voltar");
                opc = Convert.ToInt32(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Informe nome: "); string nome = Console.ReadLine();
                        Console.WriteLine("Informe telefone: "); string tel = Console.ReadLine();
                        Console.WriteLine("Informe CPF: "); long cpf = Convert.ToInt64(Console.ReadLine());
                        Console.WriteLine("Informe código do endereço: "); int codEnd = Convert.ToInt32(Console.ReadLine());
                        controlCliente = new ControlCliente(nome, tel, cpf, codEnd);
                        break;
                    case 2: controlCliente.Imprimir(); 
                        break;

                    case 3: controlCliente.ConsultarPorCodigo(); 
                        break;

                    case 4: controlCliente.Atualizar();

                        break;

                    case 5: controlCliente.Excluir(); 
                        break;
                }
            }
        }

        private void MenuRoteiro()
        {
            int opc = -1;
            while (opc != 0)
            {
                Console.WriteLine("\nROTEIROS");
                Console.WriteLine("1. Inserir");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Consultar por código");
                Console.WriteLine("4. Atualizar");
                Console.WriteLine("5. Excluir");
                Console.WriteLine("0. Voltar");
                opc = Convert.ToInt32(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Informe descrição: "); string desc = Console.ReadLine();
                        Console.WriteLine("Informe região: "); string reg = Console.ReadLine();
                        Console.WriteLine("Informe dia da semana: "); string dia = Console.ReadLine();
                        controlRoteiro = new ControlRoteiro(desc, reg, dia);
                        break;
                    case 2: controlRoteiro.Imprimir();
                            break;

                    case 3: controlRoteiro.ConsultarPorCodigo();
                        break;

                    case 4: controlRoteiro.Atualizar();
                        break;

                    case 5: controlRoteiro.Excluir(); 
                        break;
                }
            }
        }

        private void MenuEntregador()
        {
            int opc = -1;
            while (opc != 0)
            {
                Console.WriteLine("\nENTREGADORES");
                Console.WriteLine("1. Inserir");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Consultar por código");
                Console.WriteLine("4. Atualizar");
                Console.WriteLine("5. Excluir");
                Console.WriteLine("0. Voltar");
                opc = Convert.ToInt32(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Informe nome: "); string nome = Console.ReadLine();
                        Console.WriteLine("Informe telefone: "); string tel = Console.ReadLine();
                        Console.WriteLine("Informe código do roteiro: "); int codRot = Convert.ToInt32(Console.ReadLine());
                        controlEntregador = new ControlEntregador(nome, tel, codRot);
                        break;
                    case 2: controlEntregador.Imprimir(); 
                        break;

                    case 3: controlEntregador.ConsultarPorCodigo(); 
                        break;

                    case 4: controlEntregador.Atualizar(); 
                        break;

                    case 5: controlEntregador.Excluir(); 
                        break;

                }
            }
        }

        private void MenuVeiculo()
        {
            int opc = -1;
            while (opc != 0)
            {
                Console.WriteLine("\n VEÍCULOS");
                Console.WriteLine("1. Inserir");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Consultar por código");
                Console.WriteLine("4. Atualizar");
                Console.WriteLine("5. Excluir");
                Console.WriteLine("0. Voltar");
                opc = Convert.ToInt32(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Informe modelo: "); string mod = Console.ReadLine();
                        Console.WriteLine("Informe cor: "); string cor = Console.ReadLine();
                        Console.WriteLine("Informe tipo: "); string tipo = Console.ReadLine();
                        Console.WriteLine("Informe código do entregador: "); int codEnt = Convert.ToInt32(Console.ReadLine());
                        controlVeiculo = new ControlVeiculo(mod, cor, tipo, codEnt);
                        break;
                    case 2: controlVeiculo.Imprimir(); 
                        break;

                    case 3: controlVeiculo.ConsultarPorCodigo();
                        break;

                    case 4: controlVeiculo.Atualizar(); 
                        break;

                    case 5: controlVeiculo.Excluir(); 
                        break;
                }
            }
        }

        private void MenuEncomenda()
        {
            int opc = -1;
            while (opc != 0)
            {
                Console.WriteLine("\nENCOMENDAS");
                Console.WriteLine("1. Inserir");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Consultar por código");
                Console.WriteLine("4. Atualizar");
                Console.WriteLine("5. Excluir");
                Console.WriteLine("0. Voltar");
                opc = Convert.ToInt32(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Informe descrição: "); string desc = Console.ReadLine();
                        Console.WriteLine("Informe data de saída (yyyy-MM-dd): "); string ds = Console.ReadLine();
                        Console.WriteLine("Informe data de chegada (yyyy-MM-dd): "); string dc = Console.ReadLine();
                        Console.WriteLine("Informe código do cliente: "); int codCli = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe código do entregador: "); int codEnt = Convert.ToInt32(Console.ReadLine());
                        controlEncomenda = new ControlEncomenda(desc, DateTime.Parse(ds), DateTime.Parse(dc), codCli, codEnt);
                        break;
                    case 2: controlEncomenda.Imprimir(); 
                        break;

                    case 3: controlEncomenda.ConsultarPorCodigo(); 
                        break;

                    case 4: controlEncomenda.Atualizar(); 
                        break;

                    case 5: controlEncomenda.Excluir(); 
                        break;
                }
            }
        }
    }
}

