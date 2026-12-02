using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonData
{
    public Button button;
    public string value;
}

public class SwitchScene : MonoBehaviour
{
    private List<ButtonData> btnList = new();

    private void Start()
    {
        foreach (var data in btnList)
        {
            data.button.onClick.AddListener(() => OnButtonClicked(data.value));
        }
    }

    private void OnButtonClicked(string name)
    {
        SceneManager.LoadScene(name);
    }
}
