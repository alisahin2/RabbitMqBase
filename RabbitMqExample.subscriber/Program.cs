using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.IO;
using System.Text;
using System.Threading;

namespace RabbitMqExample.subscriber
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

            channel.BasicQos(0, 1, false); 

            var subscriber = new EventingBasicConsumer(channel);

            var queueName = "direct-queue-Critical";
            channel.QueueDeclare(
               queue: queueName,
               durable: true,
               exclusive: false,
               autoDelete: false,
               arguments: null);

            channel.QueueBind(
    queue: queueName,
    exchange: "logs-direct",
    routingKey: "route-Critical");

            //channel.BasicConsume(queueName, false, subscriber);

            Console.WriteLine("Logs listening...");

            subscriber.Received += (object sender, BasicDeliverEventArgs e) =>
            {
                var message = Encoding.UTF8.GetString(e.Body.ToArray());

                Thread.Sleep(750);
                Console.WriteLine("Received Message is " + message);

                File.AppendAllText("log-critical.txt", message + "\n");
                channel.BasicAck(e.DeliveryTag,false);
            };

            // 3️⃣ Consume (mesajları dinlemeye başlatır)
            channel.BasicConsume(queueName, false, subscriber);

            Console.ReadLine();
        }
    }
}
