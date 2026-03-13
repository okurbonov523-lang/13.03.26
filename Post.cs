using System;

namespace day_1;

class Post
{
    public string Text;
    public int Likes;
    public List<string> Comments = new List<string>();

    public void SetPost(string text)
    {
        Text = text;
    }

    public void AddLike()
    {
        Likes++;
    }

    public void AddComment(string comment)
    {
        Comments.Add(comment);
    }

    public string GetInfo()
    {
        string result = "Text = " + Text + "\nLikes : " + Likes + "\n\nComments : \n";
        for (int i = 0; i < Comments.Count; i++)
        {
            result += Comments[i] + "\n";
        }
        return result;
    }
}