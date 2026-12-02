using System.Net;
using UnityEngine;
using UnityEngine.UI;

public class Network : MonoBehaviour
{
    public Button btn;
    public Text text;

    void Start()
    {
        btn.onClick.AddListener(CheckNetwork);
    }
    
    private void CheckNetwork()
    {
        if (WebRequestTest())
        {
            text.text = "已連上網路";
        }
        
        else
        {
            text.text = "請檢查網路";
        }
    }
    
    private static bool WebRequestTest()
    {
        string url = "https://www.google.com";

        try
        {
            WebRequest request = WebRequest.Create(url);

            using (WebResponse response = request.GetResponse())
            {
                return true;
            }
        }
        catch (WebException)
        {
            return false;
        }
    }
}
