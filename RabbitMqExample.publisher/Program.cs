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
            //connectionFactory.Uri = new Uri("PUT YOUR AMQB URL");
            connectionFactory.Uri = new Uri("amqps://xengmkyj:Gwh9I1WRT4pVPA9SEiv_u7QSRu2RjcHa@woodpecker.rmq.cloudamqp.com/xengmkyj");

            using var connection = connectionFactory.CreateConnection();

            var channel = connection.CreateModel();

            // Exchange-Declaration
            channel.ExchangeDeclare("logs-direct", durable:true,type:ExchangeType.Direct);

            Enum.GetNames(typeof(LogNames)).ToList().ForEach(x =>
            {
                var routKey = $"route-{x}";
                var queuename = $"direct-queue-{x}";
                channel.QueueDeclare(queuename, true, false, false);
                channel.QueueBind(queuename, "logs-direct", routKey );
            });

            Enumerable.Range(1, 50).ToList().ForEach( x => 
            {
                LogNames log = (LogNames)new Random().Next(1,5);
                string message = $"log-type: {log}";

                var messageBody = Encoding.UTF8.GetBytes(message);
                var routKey = $"route-{log}";

                channel.BasicPublish("logs-direct", routKey, null, messageBody);

                Console.WriteLine($"Publisher Sent Message: {message} ");
            });

            Console.ReadLine();
        }
    }
}
