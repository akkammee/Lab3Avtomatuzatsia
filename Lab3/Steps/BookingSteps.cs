using System;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace Lab3.Steps
{
    [Binding]
    public class BookingSteps
    {
        private const string BaseUrl = "https://restful-booker.herokuapp.com";
        private readonly RestClient _client = new RestClient(BaseUrl);
        private RestResponse _response;
        private string _token;
        private string _bookingId;
        private string _lastName;

        private static object BuildBody(string firstName, string lastName) => new
        {
            firstname = firstName,
            lastname = lastName,
            totalprice = 100,
            depositpaid = true,
            bookingdates = new { checkin = "2026-12-10", checkout = "2026-12-15" },
            additionalneeds = "Breakfast"
        };

        private RestResponse Send(RestRequest req)
        {
            req.AddHeader("Accept", "application/json");
            var resp = _client.Execute(req);
            Console.WriteLine($"{req.Method} /{req.Resource} -> {(int)resp.StatusCode}");
            Console.WriteLine(resp.Content);
            return resp;
        }

        private void CreateBooking(string firstName, string lastName)
        {
            var req = new RestRequest("booking", Method.Post);
            req.AddJsonBody(BuildBody(firstName, lastName));
            _response = Send(req);
            _lastName = lastName;
            var id = JObject.Parse(_response.Content)["bookingid"];
            _bookingId = id?.ToString();
        }

        [Given(@"я авторизований як ""(.*)"" з паролем ""(.*)""")]
        public void ДаноАвторизація(string user, string pass)
        {
            var req = new RestRequest("auth", Method.Post);
            req.AddJsonBody(new { username = user, password = pass });
            var resp = Send(req);
            _token = JObject.Parse(resp.Content)["token"]?.ToString();
            Assert.That(_token, Is.Not.Null.And.Not.Empty, "Токен не отримано");
        }

        [Given(@"існує бронювання для ""(.*)"" ""(.*)""")]
        public void ДаноІснуєБронювання(string firstName, string lastName)
        {
            CreateBooking(firstName, lastName);
            Assert.That(_bookingId, Is.Not.Null, "Бронювання не створено");
        }

        [When(@"я створюю бронювання для ""(.*)"" ""(.*)""")]
        public void КоліСтворюю(string firstName, string lastName)
        {
            CreateBooking(firstName, lastName);
        }

        [When(@"я запитую бронювання за id")]
        public void КоліЗапитуюЗаId()
        {
            _response = Send(new RestRequest($"booking/{_bookingId}", Method.Get));
        }

        [When(@"я запитую бронювання з id (.*)")]
        public void КоліЗапитуюЗІнструкцією(string id)
        {
            _response = Send(new RestRequest($"booking/{id}", Method.Get));
        }

        [When(@"я змінюю ім'я на ""(.*)""")]
        public void КоліЗмінюю(string newName)
        {
            var req = new RestRequest($"booking/{_bookingId}", Method.Put);
            req.AddHeader("Cookie", $"token={_token}");
            req.AddJsonBody(BuildBody(newName, _lastName));
            _response = Send(req);
        }

        [When(@"я змінюю ім'я на ""(.*)"" без токена")]
        public void КоліЗмінююБезТокена(string newName)
        {
            var req = new RestRequest($"booking/{_bookingId}", Method.Put);
            req.AddJsonBody(BuildBody(newName, _lastName));
            _response = Send(req);
        }

        [When(@"я видаляю бронювання")]
        public void КоліВидаляю()
        {
            var req = new RestRequest($"booking/{_bookingId}", Method.Delete);
            req.AddHeader("Cookie", $"token={_token}");
            _response = Send(req);
        }

        [Then(@"статус відповіді (.*)")]
        public void ТодіСтатус(int code)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(code));
        }

        [Then(@"у відповіді є bookingid")]
        public void ТодіЄId()
        {
            Assert.That(_bookingId, Is.Not.Null.And.Not.Empty);
        }

        [Then(@"ім'я у відповіді ""(.*)""")]
        public void ТодіІм(string expected)
        {
            var name = JObject.Parse(_response.Content)["firstname"]?.ToString();
            Assert.That(name, Is.EqualTo(expected));
        }

        [Then(@"бронювання більше не існує")]
        public void ТодіНеІснує()
        {
            var check = Send(new RestRequest($"booking/{_bookingId}", Method.Get));
            Assert.That((int)check.StatusCode, Is.EqualTo(404));
        }
    }
}