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
            connectionFactory.Uri = new Uri("amqps://xengmkyj:Gwh9I1WRT4pVPA9SEiv_u7QSRu2RjcHa@woodpecker.rmq.cloudamqp.com/xengmkyj");

            using var connection = connectionFactory.CreateConnection();

            var channel = connection.CreateModel();

            channel.QueueDeclare("hello-queue", true, false, false);

            Enumerable.Range(1, 50).ToList().ForEach(
                x =>
                {
                    string message = $"Message {x}";

                    var messageBody = Encoding.UTF8.GetBytes(message);

                    channel.BasicPublish(string.Empty, "hello-queue", null, messageBody);

                    Console.WriteLine($"Publisher Sent Message: {message} ");
                }
            );

            Console.ReadLine();
        }
    }
}
