using ConsoleApp_MappingRelationships.Models;

namespace ConsoleApp_MappingRelationships
{
    internal class Program
    {
        static void Main(string[] args)
        {



            #region Article 

            /*
             Must answer 
                1- is efcore can drive it by convention?
                    no should use FluentAPI
                

                2- Can implement it using Data annotation?
                    no in many to many 
                
                3- then implement it using Fluent api ( also if efcore can drive it)
                    already did in AirLineContext 

                    
                4- use InversonProperty if application

                its not need to because there is no more one navigation between enitity and other
             
             
             
             
             */

            #endregion

            using (AirLineContext context = new AirLineContext())
            {

                var air1 = new AirLine
                {
                    Name = "EgyptAir",
                    ContactPerson = "Ahmed Ali",
                    Address = "Cairo",
                    Phones = new List<AirLinePhones>
                        {
                            new AirLinePhones { PhoneNumber = "0123456789" },
                            new AirLinePhones { PhoneNumber = "0113654789" }
                        }
                };




                //context.AirLine.Add(air1);

                //context.SaveChanges();


                var aircraft = new AirCraft
                {
                    Model = "Model01",
                    Capacity = 180 ,
                    AirLine = air1,
                };

                //context.AirCraft.Add(aircraft);

                //context.SaveChanges();

                var tran = new Transaction
                {
                    Amount = 6000 ,
                    Description = "Tickets",
                    AirLine = air1 
                };

                //context.Transaction.Add(tran);

                //context.SaveChanges();


                //D
                var emp = context.Employee
                            .Where(e => e.AirLine.Name == "EgyptAir");

                //E
                var transactions = context.Transaction
                              .Where(t => t.AirLine.Name == "EgyptAir")
                              .Select(t => new
                              {
                                  t.Id,
                                  t.Description,
                                  t.Amount
                              });


                //F

                var employeeCount = context.AirLine
                           .Select(a => new
                           {
                               AirlineName = a.Name,
                               EmployeeCount = a.Employees.Count()
                           });

                //G

                var aircrafts = context.AirCraft
                                .FirstOrDefault(a => a.Model == "Model01");

                if(aircrafts is not null)
                {
                    aircrafts.Capacity = 200;
                    context.SaveChanges();  
                }



                //H
                var oldTrans = context.Transaction
                                   .Where(t => t.Date.Year < 2020);
                                  

                context.Transaction.RemoveRange(oldTrans); 
                context.SaveChanges();

                //I
                var Route = new Route
                {
                    Orgin = 1,
                    destination = "Dubai",
                    Classification = "International",
                    Distance = 2400
                };

                context.Route.Add(Route);
                context.SaveChanges();


                //J
                var aircraft2 = context.AirCraft.FirstOrDefault(a => a.Model == "Model01");
                var route = context.Route.FirstOrDefault(r => r.Orgin == 1 && r.destination == "Dubai");
                if (aircraft2 is not null || route is not null)
                {
                    var aircraftRoute = new AircraftRoute
                    {
                        AircraftId = aircraft.Id,
                        RouteId = route.Id,
                        Duration = 4,         
                        Price = 1000,           
                        Arrival = DateTime.Now.AddHours(10), 
                        NumOfPassengers = aircraft.Capacity
                    };

                    context.AircraftRoute.Add(aircraftRoute);
                    context.SaveChanges();
                }


            }

           


        }
    }
}
