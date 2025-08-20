protected string getAccessToken()
{
    string authorizationUrl = "https://auth.healthwise.net/v1/oauth2/token";

    // Create Base64 String
    // *************
    string clientId = oAuth2ClientId; // Healthwise will provide
    string clientSecret = oAuth2ClientSecret; // Healthwise will provide

    string valueToHash = clientId + ":" + clientSecret;
    byte[] hashInput = Encoding.UTF8.GetBytes(valueToHash);
    string hashResult = Convert.ToBase64String(hashInput);

    string clientBasic = "Basic " + hashResult;
    // *************
    // Base64 String - End

    HttpWebRequest myHttpWebRequest = (HttpWebRequest)WebRequest.Create(authorizationUrl);
    myHttpWebRequest.Method = "POST";
    myHttpWebRequest.Host = authDomain;
    myHttpWebRequest.ContentType = "application/x-www-form-urlencoded";

    NameValueCollection Headers = new NameValueCollection();
    myHttpWebRequest.Headers.Add(Headers);
    myHttpWebRequest.Headers.Add(HttpRequestHeader.Authorization, clientBasic);

    StringBuilder postData = new StringBuilder();
    postData.Append("grant_type=client_credentials&scopes=&application_id=coach");

    StreamWriter myWriter = null;
    myWriter = new StreamWriter(myHttpWebRequest.GetRequestStream());
    myWriter.Write(postData);
    myWriter.Close();

    HttpWebResponse myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
    StreamReader sr = new StreamReader(myHttpWebResponse.GetResponseStream());
    string accessToken = sr.ReadToEnd();

    JObject results = JObject.Parse(accessToken);

    string token = (string)results["access_token"];
    string tokenType = (string)results["token_type"];
    string tokenExpires = (string)results["expires_in"];

    return token;
}
