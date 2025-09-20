using System.Security.Cryptography.X509Certificates;
using System.Text;
using ASP_Core_Web_API_CRUD__Fetch_.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;



namespace ASP_Core_Web_API_CRUD__Fetch_.Controllers
{
    public class WEB_APIController : Controller
    {
        private string url = "https://localhost:7234/api/StudentAPI/";
        HttpClient client = new HttpClient();

        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>(); // Create a empty list to hold the students data
            HttpResponseMessage response = client.GetAsync(url).Result; // Make a GET request to the API endpoint
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result; // Read the response content as a string
                var data = JsonConvert.DeserializeObject<List<Student>>(result); // Deserialize the JSON string into a list of Student objects
                if (data != null)
                {
                    students = data; // Assign the deserialized data to the students list
                }
            }
            return View(students);
        }

        [HttpGet]
        public IActionResult Create() // to show the empty form
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Student std) //std is student object data (new data that will store)
        {
            string data = JsonConvert.SerializeObject(std); // conversting std data into json
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json"); //data: The JSON string (your letter)
                                                                                                // Encoding.UTF8: The "handwriting style"(ensures special characters display correctly)
                                                                                                //"application/json": The "envelope type" that tells the receiver "Hey, this contains JSON data!"
            HttpResponseMessage response = client.PostAsync(url, content).Result; // Make a POST request to the API endpoint with the student data
            if (response.IsSuccessStatusCode)
            {
                TempData["message"] = "Record Inserted Successfully";
                return RedirectToAction("Index");

            }

            return View();
        }


        [HttpGet]
        public IActionResult Edit(int id) //to show the existing data in form
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result; // Make a GET request to the API endpoint with the student ID
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result; // Read the response content as a string
                var data = JsonConvert.DeserializeObject<Student>(result); // Deserialize the JSON string into a Student object
                if (data != null)
                {
                    std = data; // Assign the deserialized data to the std object
                }
            }
            return View(std);
        }
        [HttpPost]
        public IActionResult Edit(Student std)
        {
            string data = JsonConvert.SerializeObject(std); // Convert the std object to a JSON string
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json"); // Create HTTP content with the JSON string
            HttpResponseMessage response = client.PutAsync(url + std.id, content).Result; // Make a PUT request to the API endpoint with the student ID and content'
            if (response.IsSuccessStatusCode)
            {
                TempData["putmessage"] = "Record Updated Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Details(int id) //to show the existing data in form
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result; // Make a GET request to the API endpoint with the student ID
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result; // Read the response content as a string
                var data = JsonConvert.DeserializeObject<Student>(result); // Deserialize the JSON string into a Student object
                if (data != null)
                {
                    std = data; // Assign the deserialized data to the std object
                }
            }
            return View(std);
        }

        public IActionResult Delete(int id) //to show the existing data in form
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result; // Make a GET request to the API endpoint with the student ID
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result; // Read the response content as a string
                var data = JsonConvert.DeserializeObject<Student>(result); // Deserialize the JSON string into a Student object
                if (data != null)
                {
                    std = data; // Assign the deserialized data to the std object
                }
            }
            return View(std);
        }

        [HttpPost, ActionName("Delete")] //to avoid the ambiguity we use ActionName , yani jab uper wala Delete Action Method chalega tab hi ye neeche wala chalega
        public IActionResult Deletedata(int id) //delete data by id
        {
            HttpResponseMessage response = client.DeleteAsync(url + id).Result; // Make a DELETE request to the API endpoint with the student ID
            if (response.IsSuccessStatusCode)
            {
                TempData["putmessage"] = "Record Updated Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }



    }
}
