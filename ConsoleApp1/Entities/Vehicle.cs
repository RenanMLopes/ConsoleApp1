using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    internal class Vehicle
    {
        public String Model { get; set; }

        public Vehicle(string model)
        {
            Model = model;
        }
    }
}
