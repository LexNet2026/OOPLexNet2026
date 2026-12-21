using System;
using System.Collections.Generic;
using System.Text;

namespace OOPLexNet2026
{

    internal abstract class AbstractVehicle : IDrivable
    {
        private int _fuel = 50;

        protected bool ProtectedBool; 

        public abstract string Turn();

        public virtual string Drive(int distance)
        {
            ProtectedBool = false; 
            _fuel -= 5; 
            return $"{GetType().Name} drove for {distance} km {_fuel} units of fuel remaining";
        }
    }
    internal class Vehicle : AbstractVehicle
    {
        public string Brand { get; set; }

        public Vehicle(string brand)
        {
            Brand = brand;
        }

        public override string Turn()
        {
            ProtectedBool = true;
            return "Turning";
        }
    }

    internal /*sealed*/ class Car : Vehicle, IDrivable, IStoppable
    {
        public string CarModel { get; set; }
        public Car(string brand, string carmodel) : base(brand)
        {
            CarModel = carmodel;
        }

        public override string Drive(int distance)
        {
            ProtectedBool = false; 
            return $"{base.Drive(distance)} in car";
        }

        public void Stop()
        {
            Console.WriteLine("Car stopped!");
        }
    }
    internal class Saab : Car
    {
        public Saab(string carmodel = "900") : base("SAAB", carmodel) 
        { 
        }

        public string SpecialMethod()
        {
            return "From Saab"; 
        }
    }
}
