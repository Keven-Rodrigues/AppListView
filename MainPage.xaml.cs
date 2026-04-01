using System.Collections.ObjectModel;

namespace AppListView
{
    public partial class MainPage : ContentPage
    {
        /*Detalhes da list view
        <listView>:
        componemtes de visualix=zação de dados em formato de lista

        <listView.Template>:
        definimos o tipo de exibição da lista

        <DataTemplate>:
        Definimos que os dados serao carregados externamente(codigo, banco de dados,)

        <ViewCell>:
        A celula de visualizaçao (como se fosse um div em html)

        <frame>:
        estiliza as celulas como cada registro fosse um card

        {Binding NomePropriedade}
        Necessario para referenciar as propriesdades do objeto em codigo
        ex: Propriedade Nome do objeto Pessoa
        

        //Criamos uma classe Pessoa
        //Para ser o nosso obketo Pessoa e difinir suas propriedades
        */

        public class Pessoa
        {
            public string Nome { get; set; }
            public string CPF { get; set; }
        }

        //criar uma coleção de objeto pessoa
        //cada registro e um objeto 
        //e reunimos todos os objeto em uma coleçao de dados 
        //pode ser uma Coleção, Lista, Array e etc

        //Iremos utilizar a coleção Observavel que é um tipo de coleção
        //que atualiza a ListView de maneira automatica sempre que for alterada

        //Sera necesario importar a bivlioteca using.Collections.ObjectModel;

        ObservableCollection<Pessoa> registros = new ObservableCollection<Pessoa>();

        public MainPage()
        {
            InitializeComponent();

            LsvDados.ItemsSource = registros;

            registros.Add(
                new Pessoa 
                { Nome = "KEVEN", CPF = "123.456.789-00" }
                );
        }

        private void btnAdicionar_Clicked(object sender, EventArgs e)
        {
            registros.Add(
                new Pessoa { Nome = txtNome.Text, CPF = txtCPF.Text }
                );
        }
    }
}
