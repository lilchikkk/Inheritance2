namespace Inheritance2
{
    class Lake : Water
    {
        public override void DoSomething()
        {
            Console.WriteLine("This Lake method and it has Flow: " + Flow + " and Length: " + Length + " meters");
        }
    }
}
