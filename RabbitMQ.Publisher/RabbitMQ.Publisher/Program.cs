

//Bağlantı Oluşturma 
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

ConnectionFactory factory = new();
factory.Uri = new("amqps://wpxjtguj:xJb6y6Sez_GUJESyJ5SZVB5P2vGxvbik@moose.rmq.cloudamqp.com/wpxjtguj");

//Bağlantı Aktifleştirme ve Kanala Açma
using IConnection connection = factory.CreateConnection();
using IModel channel = connection.CreateModel();

// channel.ExchangeDeclare(exchange: "header-exchange-example", type: ExchangeType.Headers);

// Console.Write("Lütfen header value'sunu giriniz : ");

// string value = Console.ReadLine();

// string queueName = channel.QueueDeclare().QueueName;

// channel.QueueBind(queue: queueName, exchange: "header-exchange-example", routingKey: string.Empty, new Dictionary<string, object>()
// {
//     ["no"] = value
// });

// EventingBasicConsumer consumer = new(channel);
// channel.BasicConsume(queue: queueName, autoAck: true, consumer);

// consumer.Received += (sender, e) =>
// {
//     string message = Encoding.UTF8.GetString(e.Body.Span);
//     Console.WriteLine("Gelen Mesaj : " + message);
// };




// channel.ExchangeDeclare(exchange: "topic-exchange-example", type: ExchangeType.Topic);

// Console.Write("Dinlenecek topic formatını belirtiniz : ");
// string topic = Console.ReadLine();

// string queueName = channel.QueueDeclare().QueueName;

// channel.QueueBind(queue: queueName, exchange: "topic-exchange-example", routingKey: topic);

// EventingBasicConsumer consumer = new(channel);
// channel.BasicConsume(queue: queueName, autoAck: true, consumer);

// consumer.Received += (sender, e) =>
// {
//     string message = Encoding.UTF8.GetString(e.Body.Span);
//     Console.WriteLine("Gelen Mesaj : " + message);
// };





// channel.ExchangeDeclare(exchange: "fanout-exchange-example", type: ExchangeType.Fanout);

// Console.WriteLine("Kuyruk adını giriniz : ");
// string queueName = Console.ReadLine();

// channel.QueueDeclare(queue: queueName, exclusive: false);

// channel.QueueBind(queue: queueName, exchange: "fanout-exchange-example", routingKey: string.Empty);

// EventingBasicConsumer consumer = new(channel);
// channel.BasicConsume(queue: queueName, autoAck: true, consumer);
// consumer.Received += (sender, e) =>
// {
//     string message = Encoding.UTF8.GetString(e.Body.Span);
//     Console.WriteLine("Gelen Mesaj : " + message);
// };





// //Queue Oluşturma 
// channel.QueueDeclare(queue: "example-queue", exclusive: false, durable: true);//Consumer'da da kuyruk Publisher'daki ile birebir aynı yapılandırmada tanımlanmalıdır!!

// //Queue'dan Mesaj Okuma
// EventingBasicConsumer consumer = new(channel);
// channel.BasicConsume(queue: "example-queue", autoAck: false, consumer);//autoack : otomatik mesajın onaylanıp silinmesi
// channel.BasicQos(0, 1, false);// Adil dağıtım mesjaın boyutu,consumerın aynı anda alabileceği mesaj sayısı,tüm kanal mı yoksa sadece bu kanal için mi ,autoack:false olmalı 


// consumer.Received += (sender, e) =>
// {
//     //Kuyruğa gelen mesajın işlendiği yerdir!!
//     //e.Bıody :Kuyruktaki mesajın verisini bütünsel olarak getirecektir.
//     //e.Body.Span veya e.Body.ToArray() : Kuyruktaki mesajın byte verisini getirecektir.
//     Console.WriteLine(Encoding.UTF8.GetString(e.Body.Span));
//     channel.BasicAck(deliveryTag: e.DeliveryTag, multiple: false);//RabbitMQ ya mesajın silinmesi için onay vermek 

// };

Console.Read();