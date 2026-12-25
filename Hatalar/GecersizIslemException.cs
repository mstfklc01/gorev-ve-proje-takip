namespace GorevVeProjeTakip.Hatalar;

public class GecersizIslemException : Exception
{
    public GecersizIslemException()
    {
    }

    public GecersizIslemException(string message) : base(message)
    {
    }

    public GecersizIslemException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
