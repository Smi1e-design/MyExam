// 1-// OOP-it a object oriyented program ===in yak stili codnavisi mebowad ki bo obyekto soxta mewavad.

// 2-//class in yak shablon mebowad ki tavassuti on yakchand object soxta mewavad;



// 3-//field--in daruni class mebowad misol
// // public class something
// // {
// //     int yagonchi;
// //     int boyagonchi
// // }

// //     Роҳи идорашавандаи дастрасӣ ба field мебошад.
// // propeties = int rohhoi idorashavandai dastrasi kardan ba hamu daruni class; yane {get; set;}



// 4-//CONSTRUCTOR
// // public class something
// // {
// //     int yagonchi;
// //     int boyagonchi
// //public something(int Yagonchi ,int Boyagonchi)
//     // {
//     //     yagonchi=Yagonchi;
//     //     boyagonchi=Boyagonchi;
//     // }--------------------------------vakti obyekt soxtanda cherez constructor qimat meta omodakunandai object mebowad;;;;;;;;;;
// // }


// 5-//Encapsulation 
// //encapsulyatsiya in roi bajo yane privet cardani malumoti doxilii field baroi besopasnost va cherez propetihoi get set yagon value dodan yo dastrasi kardan mebowad .......


// 6-//Acces modifies
// //inho privet, public, protected mebowand. Onho baroi idorakuniii daruni  class variableho lozimand;;;;;;




using ClassDemo;

// 7------
// Mathhhhh math=new Mathhhhh();
// System.Console.WriteLine(Math.Abs(-2));
// System.Console.WriteLine(Math.Pow(3,0));
// System.Console.WriteLine(Math.Sqrt(49));
// System.Console.WriteLine(Math.Max(25,35));
// System.Console.WriteLine(Math.Min(25,36));



// 8------------
  List<Post> posts = new List<Post>();

        Post post1 = new Post("salom", "alek");
        Post post2 = new Post("salom1", "alek1");
        Post post3 = new Post("salom2", "alek2");
        Post post4 = new Post("salom3", "alek3");
        Post post5 = new Post("salom4", "alek4");

        posts.Add(post1);
        posts.Add(post2);
        posts.Add(post3);
        posts.Add(post4);
        posts.Add(post5);

        post1.Publish();
        post1.Like();
        post1.Like();
        post1.Comment("5 ta ne yake 8 ta coment roi kna");

       




