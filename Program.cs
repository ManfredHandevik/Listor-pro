using System.Collections.Generic;
using System.Xml.Linq;

List<double> mhvik = new List<double>();

mhvik.Add(2.3);
mhvik.Add(6.7);
mhvik.Add(6.9);
mhvik.Add(5.5);
mhvik.Add(4.4);

mhvik.RemoveAt(3);


foreach(double element in mhvik)
    Console.WriteLine(element);

    Console.WriteLine(Medelvärde(mhvik[0],mhvik[1],mhvik[2],mhvik[3],mhvik.Count));

double Medelvärde(double el1, double el2, double el3, double el4, int antal)
    {
        double sum = el1 + el2;
        double medelvärde = sum / antal;
        return medelvärde;
    }
