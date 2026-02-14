using System.Net;

public class Response<T>
{
    public HttpStatusCode StatusCode { get; set; }=0;
    public T? Data{get;set;}
    public List<string> Description { get; set; }=[];
    public Response(HttpStatusCode statusCode, T? data, List<string> description)
    {
        StatusCode = statusCode;
        Description = description;
        Data = data;
    }
    public Response(HttpStatusCode statusCode, List<string> description)
    {
        StatusCode = statusCode;
        Description = description;
    }
    public Response(HttpStatusCode statusCode, T? data, string description)
    {
        StatusCode = statusCode;
        Data = data;
        Description.Add(description);
    }
     public Response(HttpStatusCode statusCode, string description)
    {
        StatusCode = statusCode;
        Description.Add(description);
    }

}