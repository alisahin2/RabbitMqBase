using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using System.Threading;

namespace RabbitMqExample.subscriber
{
    public class Program
    {
        static void Main(string[] args)
        {
            var connectionFactory = new ConnectionFactory();
            connectionFactory.Uri = new Uri("PUT YOUR AMQB URL");

            using var connection = connectionFactory.CreateConnection();

            var channel = connection.CreateModel();
            var randomQueueName = channel.QueueDeclare().QueueName;
            channel.QueueBind(randomQueueName, "logs-fanout", "", null);
            channel.BasicQos(0, 1, false); 

            var subscriber = new EventingBasicConsumer(channel);

            channel.BasicConsume(randomQueueName, false, subscriber);

            Console.WriteLine("Logs listening...");

            subscriber.Received += (object sender, BasicDeliverEventArgs e) =>
            {
                var message = Encoding.UTF8.GetString(e.Body.ToArray());

                Thread.Sleep(1000);
                Console.WriteLine("Received Message is " + message);
                channel.BasicAck(e.DeliveryTag,false);
            };

            Console.ReadLine();
        }
    }
}
