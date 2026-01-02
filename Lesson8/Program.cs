namespace Lesson8
{
    internal class Program
    {


        //1) Створіть інтерфейс IPlugin, який пропускає рядок через ряд плагінів:
        //- Перетворення рядку де всі літери у великому регістрі
        //- цензура(ми люди культурні, тому плагін буде замінювати наступні слова "pizza, banana, orange" на 🤬
        //- інверсія рядку
        //- задати випадковий колір
        static void Main(string[] args)
        {

        var plugins = new List<IPlugin>
        {
            new UpperCasePlugin(),
            new CensorshipPlugin(),
            new ReversePlugin(),
            new RandomColorPlugin()
        };
        
        string text = "I like pizza and banana";
        
        foreach (var plugin in plugins)
        {
            text = plugin.Process(text);
        }
        
        Console.WriteLine(text);
        Console.ResetColor();



        }
    }
}
