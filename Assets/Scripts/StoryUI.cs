using UnityEngine;
using TMPro;
using System.Collections;

public class StoryUI : MonoBehaviour
{
    public static StoryUI Instance;          // easy access from other scripts
    public TextMeshProUGUI storyText;       // assign IntroText here
    public float defaultTime = 2f;

    Coroutine currentRoutine;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        storyText.gameObject.SetActive(false);
        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        storyText.gameObject.SetActive(true);
        storyText.text = "Welcome to Loot Field.";
        yield return new WaitForSeconds(2.5f);

        storyText.text = "Collect chests. Avoid Blocko. Easy... right?";
        yield return new WaitForSeconds(3f);

        storyText.text = "Capsu just wants a hat. Help him loot.";
        yield return new WaitForSeconds(3f);

        storyText.gameObject.SetActive(false);
    }

    public void ShowMessage(string message, float duration = -1f)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        float time = duration < 0 ? defaultTime : duration;
        currentRoutine = StartCoroutine(MessageRoutine(message, time));
    }

    IEnumerator MessageRoutine(string message, float duration)
    {
        storyText.text = message;
        storyText.gameObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        storyText.gameObject.SetActive(false);
    }
}
