using Newtonsoft.Json;
using System.Text.Json;
using System.IO;
using System.Collections.Generic;

namespace jsonData
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(Directory.GetCurrentDirectory());

            string postsPath = $"{directoryInfo.Parent.Parent.Parent.Parent}/postData.json";
            string userspath = $"{directoryInfo.Parent.Parent.Parent.Parent}/userData.json";

            List<Post> posts = new List<Post>();
            List<User> users = new List<User>();


            //postlari cekmek
            if (File.Exists(postsPath))
            {
                using (StreamReader sr = new StreamReader(postsPath))
                {
                    string json = sr.ReadToEnd();
                    
                    posts = JsonConvert.DeserializeObject<List<Post>>(json);
                }
            }

            //userleri cekmek
            if (File.Exists(userspath))
            {
                using (StreamReader sr = new StreamReader(userspath))
                {
                    string json = sr.ReadToEnd();
                   
                    users = JsonConvert.DeserializeObject<List<User>>(json);
                }
            }

            //user ve post create elemek
            Console.WriteLine("add user");
            Console.WriteLine("name");
            string name = Console.ReadLine();
            Console.WriteLine("username");
            string username = Console.ReadLine();
            Console.WriteLine("mail");
            string mail = Console.ReadLine();
            Console.WriteLine("phone");
            string phone = Console.ReadLine();
            Console.WriteLine("website");
            string website = Console.ReadLine();

            User user = new User(name, username, mail, phone, website);
            users.Add(user);

            Console.WriteLine("add post");
            Console.WriteLine("title");
            string title = Console.ReadLine();
            Console.WriteLine("body");
            string body = Console.ReadLine();

            Post post = new Post(user.Id, title, body);
            posts.Add(post);



            //postlari oxumaq
            using (StreamWriter sw = new StreamWriter(postsPath))
            {
                sw.Write(JsonConvert.SerializeObject(posts, Formatting.Indented));
            }

            //postlari console a vermek
            using (StreamReader sr = new StreamReader(postsPath))
            {
                Post[] posts2 = JsonConvert.DeserializeObject<Post[]>(sr.ReadToEnd());
                Console.WriteLine("POSTS");
                foreach (var item in posts2)
                {
                    Console.WriteLine($"{{\n  userId: {item.UserId},\n  id: {item.Id},\n  title: {item.Title},\n  body: {item.Body}\n}}");
                    Console.WriteLine("-------------------------");
                }
            }

            ////////////////////////////////////////////////

            //userleri oxumaq
            using (StreamWriter sw = new StreamWriter(userspath))
            {
                sw.Write(JsonConvert.SerializeObject(users, Formatting.Indented));
            }

            //userleri console a vermek
            using (StreamReader sr = new StreamReader(userspath))
            {
                User[] users2 = JsonConvert.DeserializeObject<User[]>(sr.ReadToEnd());
                Console.WriteLine("USERS");
                foreach (var item in users2)
                {
                    Console.WriteLine($"{{\n  Id: {item.Id},\n  username: {item.Username},\n  email: {item.Email}\n  website: {item.Website}\n  phone: {item.Phone}\n}}");
                    Console.WriteLine("-------------------------");
                }
            }

            
        }
    }
}



