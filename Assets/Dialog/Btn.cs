using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Btn : MonoBehaviour
{
    public Button btn;
    public GameObject panel;
    public InputField inputField;
    public Text text;
    void Start()
    {
        btn.onClick.AddListener(ToggleWindow);
        inputField.onValueChanged.AddListener(UpdateText);
        EventTrigger trigger = inputField.gameObject.GetComponent<EventTrigger>();

        if (trigger == null)
        {
            trigger = inputField.gameObject.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerClick;
        entry.callback.AddListener(ClearInput);

        trigger.triggers.Add(entry);
    }
    private void ClearInput(BaseEventData eventData)
    {
        inputField.text = "";
    }
    private void UpdateText(string value)
    {
        if (value == "")
        {
            text.text = "請輸入ID";
        }
        else
        {
            text.text = string.Format("ID為: {0}", value);
        }
    }

    private void ToggleWindow()
    {
        panel.SetActive(!panel.activeSelf);     
    }
}
