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
            connectionFactory.Uri = new Uri("amqps://xengmkyj:Gwh9I1WRT4pVPA9SEiv_u7QSRu2RjcHa@woodpecker.rmq.cloudamqp.com/xengmkyj");

            using var connection = connectionFactory.CreateConnection();

            var channel = connection.CreateModel();
            channel.BasicQos(0, 10, false); 

            var subscriber = new EventingBasicConsumer(channel);

            channel.BasicConsume("hello-queue", false, subscriber);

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
