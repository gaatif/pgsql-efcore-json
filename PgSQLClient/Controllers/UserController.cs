using Microsoft.AspNetCore.Mvc;
using PgSQLClient.DBLayer.Services;
using PgSQLClient.Models;

namespace PgSQLClient.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        public UserService userService;
        public UserController(UserService _userService) 
        {
            userService = _userService;
        }

        // GET: Find User
        [HttpGet]
        public async Task<ActionResult<HttpAPIResponse>> FindByZip(string zip)
        {
            HttpAPIResponse _httpResponseObject = new HttpAPIResponse();

            var name = userService.GetUserByZipcode(zip).Result;
            var city = userService.GetCityByZipcode(zip).Result;
            var street = userService.GetStreetByZipcode(zip).Result;

            _httpResponseObject.data = new { name, city, street };
            _httpResponseObject.message = "success";
            return _httpResponseObject;
        }

        // PUT: Update User
        [HttpPut]
        public async Task<ActionResult<HttpAPIResponse>> Update(string zip, string street, string city, long id)
        {
            HttpAPIResponse _httpResponseObject = new HttpAPIResponse();

            var msg = userService.UpdateAddressByUserId(zip, street, city, id).Result;

            _httpResponseObject.data = msg;
            _httpResponseObject.message = "success";
            return _httpResponseObject;
        }

        // POST: Create User
        [HttpPost]
        public async Task<ActionResult<HttpAPIResponse>> Create(string zip, string street, string city, string fullname, string email)
        {
            HttpAPIResponse _httpResponseObject = new HttpAPIResponse();

            var msg = userService.CreateNewUser(zip, street, city, fullname, email).Result;

            _httpResponseObject.data = msg;
            _httpResponseObject.message = "success";
            return _httpResponseObject;
        }

        // DELETE: Delete User
        [HttpDelete]
        public async Task<ActionResult<HttpAPIResponse>> DeleteById(long id)
        {
            HttpAPIResponse _httpResponseObject = new HttpAPIResponse();

            var result = userService.DeleteUserById(id).Result;

            _httpResponseObject.message = result ? "success" : "failed";
            return _httpResponseObject;
        }
    }//class
}//namespace
