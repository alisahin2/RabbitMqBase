using RabbitMQ.Client;
using System;
using System.Linq;
using System.Text;

namespace RabbitMqExample.publisher
{
    public class Program
    {
        static void Main(string[] args)
        {
            var connectionFactory = new ConnectionFactory();
            connectionFactory.Uri = new Uri("PUT YOUR AMQB URL");

            using var connection = connectionFactory.CreateConnection();

            var channel = connection.CreateModel();

            // Exchange-Declaration
            channel.ExchangeDeclare("logs-fanout", durable:true,type:ExchangeType.Fanout);

            Enumerable.Range(1, 50).ToList().ForEach(
                x =>
                {
                    string message = $"Message {x}";

                    var messageBody = Encoding.UTF8.GetBytes(message);

                    channel.BasicPublish("logs-fanout", "", null, messageBody);

                    Console.WriteLine($"Publisher Sent Message: {message} ");
                }
            );

            Console.ReadLine();
        }
    }
}
