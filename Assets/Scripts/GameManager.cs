using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public int startingFieldX = 0;
    public int startingFieldY = 0;
    public bool shouldVibrate = true;
    
    private LabyrinthGenerator _labyrinthGenerator;
    private bool eyeUsed = false;

    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private GameObject goalPrefab;
    [SerializeField] private GameObject startingField;
    
    // UI
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private ButtonFunctions buttonFunctions;
    [SerializeField] private GameObject eyeMarker;
    [SerializeField] private GameObject tutorialPanel;
    
    private GameObject _spawnedBall;
    private GameObject _spawnedGoal;
    
    private AudioSource _winSound;
    
    // Start is called before the first frame update
    void Start()
    {
        // Disable screen dimming
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        
        score = PlayerPrefs.GetInt("Score");
        startingFieldX = PlayerPrefs.GetInt("StartingFieldX");
        startingFieldY = PlayerPrefs.GetInt("StartingFieldY");
        
        // Tutorial
        if (PlayerPrefs.HasKey("HasShownTutorial"))
        {
            tutorialPanel.SetActive(false);
        }
        else
        {
            Time.timeScale = 0;
        }
        
        _labyrinthGenerator = GetComponent<LabyrinthGenerator>();
        _winSound = GetComponent<AudioSource>();
        
        StartRound();
    }

    private void StartRound()
    {
        eyeUsed = buttonFunctions.visible;
        eyeMarker.SetActive(eyeUsed);
        
        // Set UI
        scoreText.text = score.ToString();
        
        _labyrinthGenerator.GenerateLabyrinthRecursively( new [] { startingFieldX, startingFieldY}, _labyrinthGenerator.AllPossibleDirections, 0);
        _labyrinthGenerator.PrintLabyrinth();
        _labyrinthGenerator.BuildLabyrinth();

        // Set starting field position
        startingField.transform.position = new Vector3(startingFieldX * 2, 0.001f, startingFieldY * 2);
        
        // Spawn ball at starting field
        _spawnedBall = Instantiate(ballPrefab, new Vector3(startingFieldX * 2, 0.5f, startingFieldY * 2), Quaternion.identity);
        
        // Spawn goal at goal field
        var goalField = _labyrinthGenerator.FindGoalField();
        _spawnedGoal = Instantiate(goalPrefab, new Vector3(goalField[0] * 2, 0.5f, goalField[1] * 2), Quaternion.identity);
    }

    public void WinRound()
    {
        // Update values
        if (!eyeUsed)
        {
            score++;
        }

        var goalField = _labyrinthGenerator.FindGoalField();
        startingFieldX = goalField[0];
        startingFieldY = goalField[1];
        
        // Activate light
        buttonFunctions.gameLight.SetActive(true);
        Destroy(_spawnedBall);
        _winSound.Play();
        
        Invoke(nameof(SetupNextRound), 2f);
    }

    public void SetupNextRound()
    {
        // Deactivate light is disabled in options menu
        if (!buttonFunctions.visible)
        {
            buttonFunctions.gameLight.SetActive(false);
        }
        
        // Destroy
        _labyrinthGenerator.DeleteLabyrinth();
        _labyrinthGenerator.ResetLabyrinth();
        
        Destroy(_spawnedGoal);
        
        // Save values
        PlayerPrefs.SetInt("Score", score);
        PlayerPrefs.SetInt("StartingFieldX", startingFieldX);
        PlayerPrefs.SetInt("StartingFieldY", startingFieldX);
        
        // Start new round
        StartRound();
    }

    public void ResetBall()
    {
        _spawnedBall.transform.position = new Vector3(startingFieldX * 2, 0.5f, startingFieldY * 2);
        _spawnedBall.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
    }

    public void TriggerEyeUsed()
    {
        eyeUsed = true;
        eyeMarker.SetActive(true);
    }

    public void SetShouldVibrate(bool vibrate)
    {
        shouldVibrate = vibrate;
        PlayerPrefs.SetInt("Vibration", vibrate ? 1 : 0);
    }
}

