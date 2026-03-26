using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public GameObject gameOverText;
    public TextMeshProUGUI timetext;
    public TextMeshProUGUI recordtext;
    public TextMeshProUGUI healthtext;

    public float bulletspeed=8f;
 
    private float survivetime;

    private bool isGameOver;
    PlayerConsole player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        survivetime=0f;
        isGameOver=false;

        gameOverText.SetActive(false);

        player = GameObject.FindWithTag("Player")?.GetComponent<PlayerConsole>();

    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
        if (player == null)
        {
            healthtext.text = $"Health: 0";
        }
        else
        {
            healthtext.text = $"Health: {player.health}";
        }

        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("Dodge");
            }
         
            return;
        }
        survivetime += Time.deltaTime;
        timetext.text = $"Time: {survivetime:F1}";
       
    }

    

    public void EndGame()
    {
        isGameOver=true;
        gameOverText.SetActive(true);
        float bestRecord = PlayerPrefs.GetFloat("BestTime");
        if (survivetime > bestRecord)
        {
            bestRecord= survivetime;
            PlayerPrefs.SetFloat("BestTime", bestRecord);
        }

        recordtext.text = $"Best Record: {bestRecord:F1}";
    }

}
