using System;

interface ISocialMedia
{
    void Post(string message);
}

class TwitterApi : ISocialMedia
{
    public void Post(string message)
    {
        Console.WriteLine("Twitter post: " + message);
    }
}

class FacebookApi : ISocialMedia
{
    public void Post(string message)
    {
        Console.WriteLine("Facebook post: " + message);
    }
}

class InstagramApi : ISocialMedia
{
    public void Post(string message)
    {
        Console.WriteLine("Instagram post: " + message);
    }
}

class SocialPoster
{
    private ISocialMedia socialMedia;

    public SocialPoster(ISocialMedia socialMedia)
    {
        this.socialMedia = socialMedia;
    }

    public void Publish(string message)
    {
        socialMedia.Post(message);
    }
}

class Program
{
    static void Main()
    {
        ISocialMedia twitter = new TwitterApi();
        ISocialMedia facebook = new FacebookApi();
        ISocialMedia instagram = new InstagramApi();

        SocialPoster twitterPoster = new SocialPoster(twitter);
        twitterPoster.Publish("Hello Twitter!");

        SocialPoster facebookPoster = new SocialPoster(facebook);
        facebookPoster.Publish("Hello Facebook!");

        SocialPoster instagramPoster = new SocialPoster(instagram);
        instagramPoster.Publish("Hello Instagram!");
    }
}
