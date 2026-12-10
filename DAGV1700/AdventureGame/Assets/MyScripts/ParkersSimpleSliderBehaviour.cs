
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Slider))]
public class ParkersSimpleSliderBehaviour : MonoBehaviour
{
    public ScriptableObject dataObj;

    [Header("Death Scene Settings")]
    public string deathSceneName;

    private Slider sliderObj;
    private bool hasDied = false;

    private void Awake()
    {
        sliderObj = GetComponent<Slider>();
        UpdateWithFloatData();
    }

    public void UpdateWithFloatData()
    {
        float newValue;

        if (dataObj is SimpleFloatData simpleData)
        {
            newValue = simpleData.value;
        }
        else if (dataObj is FloatData floatData)
        {
            newValue = floatData.Value;
        }
        else
        {
            Debug.LogWarning(
                "Data Obj must be either SimpleFloatData or FloatData.",
                this
            );
            return;
        }

        sliderObj.value = newValue;

        if (newValue <= 0f && !hasDied)
        {
            hasDied = true;

            SceneManager.LoadScene(deathSceneName);
        }
    }
}
