using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocketLessonServer.Objects
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string userName {  get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$", //Used here Chat GPT to generate pattern also he give me a clue about [atribute(message)]
       ErrorMessage = "Password must contain upper, lower, digit and special character")]
        public string password { get; set; }

        public override string ToString()
        {
            return $"Name: {userName} - Password: {password}";
        }
    }
}
