using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//River on antud juhul alamaklass ja viitab Waterile e peamisele classile
namespace Inheritance2
{
    //kui kirjuta override , siis kirjutab watr meetodis oleva
    //DoSomething meetoodi üle
    //kui panen siia public virtual box, siis ei kirjuta Water meetodi 
    //DoSomethingit üle
    class River : Water
    {

        public override void DoSomething()
        {
            //water classis on olemas muutujad Flow ja Length ja
            //sellepärast ei pea neid siin uuesti defineerima
            Console.WriteLine("This river method and it has " + Flow + " is and" + Length + "is in meters");
        }
    }
}
