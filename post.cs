namespace ClassDemo;


public class Post
{
    string _title{get; set;}
    string _description{get; set;}
    int _likecnt{get; set;}
    List<string> _comments{get; set;} 
    bool _isPublished{get; set;}

    public Post(string title, string description)
    {
        _title=title;
        _description=description;
        _likecnt=0;
        _comments = new List<string>();
        _isPublished=false;
    }
    public void Publish()
    {   if(_isPublished == true)
        {        
         Console.WriteLine("The post is published.");
        }
    }
    public void Like()
    {
        _likecnt++;
    }
     public void Comment(string message)
    {
            _comments.Add(message);
    }
    }





