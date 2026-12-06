using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace Lab3.Steps
{
    [Binding]
    public class PostsSteps
    {
        private readonly RestClient _client = new RestClient("https://jsonplaceholder.typicode.com");
        private RestResponse _response;

        private RestResponse Send(RestRequest req)
        {
            req.AddHeader("Accept", "application/json");
            var resp = _client.Execute(req);
            TestContext.Progress.WriteLine($"{req.Method} /{req.Resource} -> {(int)resp.StatusCode}");
            TestContext.Progress.WriteLine(resp.Content);
            return resp;
        }

        [When(@"я надсилаю GET запит на ""(.*)""")]
        public void КоліGet(string path)
        {
            _response = Send(new RestRequest(path, Method.Get));
        }

        [When(@"я надсилаю DELETE запит на ""(.*)""")]
        public void КоліDelete(string path)
        {
            _response = Send(new RestRequest(path, Method.Delete));
        }

        [When(@"я створюю пост із заголовком ""(.*)""")]
        public void КоліСтворюю(string title)
        {
            var req = new RestRequest("posts", Method.Post);
            req.AddJsonBody(new { title = title, body = "Текст поста", userId = 1 });
            _response = Send(req);
        }

        [When(@"я оновлюю пост (\d+) заголовком ""(.*)""")]
        public void КоліОновлюю(int id, string title)
        {
            var req = new RestRequest($"posts/{id}", Method.Put);
            req.AddJsonBody(new { id = id, title = title, body = "Новий текст", userId = 1 });
            _response = Send(req);
        }

        [Then(@"код відповіді API (\d+)")]
        public void ТодіКод(int code)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(code));
        }

        [Then(@"список містить (\d+) елементів")]
        public void ТодіСписок(int count)
        {
            var arr = JArray.Parse(_response.Content);
            Assert.That(arr.Count, Is.EqualTo(count));
        }

        [Then(@"поле ""(.*)"" дорівнює ""(.*)""")]
        public void ТодіПоле(string field, string expected)
        {
            var value = JObject.Parse(_response.Content)[field]?.ToString();
            Assert.That(value, Is.EqualTo(expected));
        }
    }
}