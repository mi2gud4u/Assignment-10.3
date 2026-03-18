using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3
{
    internal class CRUD
    {
        public void AddCar(Car car)
        {
            Data.context.Cars.Add(car);
            Data.context.SaveChanges();
        }

        public List<Car> ListCars()
        {
            return Data.context.Cars.ToList();
        }

        public Car? GetCar(int id)
        {
            return Data.context.Cars.Find(id);
        }

        public void DeleteCar(int id)
        {
            var car = Data.context.Cars.Find(id);
            if (car != null)
            {
                Data.context.Cars.Remove(car);
                Data.context.SaveChanges();
            }
        }

        public void UpdateCar(int id, Car car)
        {
            var existingCar = Data.context.Cars.Find(id);
            if (existingCar != null)
            {
                existingCar.Make = car.Make;
                existingCar.Model = car.Model;
                existingCar.Year = car.Year;
                existingCar.Price = car.Price;
                
                Data.context.SaveChanges();
            }
        }
    }
}

