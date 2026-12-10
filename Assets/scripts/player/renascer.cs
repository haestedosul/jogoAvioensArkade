using UnityEngine;
using UnityEngine.SceneManagement;
public class renascer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public void OnStart()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
