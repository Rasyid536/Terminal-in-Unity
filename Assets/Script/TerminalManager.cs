using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TerminalManager : MonoBehaviour
{
    public GameObject dirLine, respLine;

    public TMP_InputField terminalInput;
    public GameObject usrInpLine;
    public ScrollRect sr;
    public GameObject msgList;
    Interpreter interpreter;

    int lines = 0;

    private void Start()
    {
        interpreter = GetComponent<Interpreter>();
        terminalInput.ActivateInputField();
    }

    private void OnGUI()
    {
        if (terminalInput.isFocused && terminalInput.text != "" && Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return)
        {
            string userInput = terminalInput.text;

            ClearInputField();

            AddDirLine(userInput);

            lines += AddInterpreterLines(interpreter.Interpret(userInput));

            ScrollToBottom();
            usrInpLine.transform.SetAsLastSibling();
            terminalInput.ActivateInputField();
            terminalInput.Select();
        }
    }

    void ClearInputField()
    {
        terminalInput.text = "";
    }

    void AddDirLine(string userInput)
    {
        RectTransform listRect = msgList.GetComponent<RectTransform>();
        listRect.sizeDelta = new Vector2(listRect.sizeDelta.x, listRect.sizeDelta.y + 35.0f);

        GameObject msg = Instantiate(dirLine, msgList.transform);
        msg.transform.SetSiblingIndex(msgList.transform.childCount - 1);

        TMP_Text[] texts = msg.GetComponentsInChildren<TMP_Text>();
        if (texts.Length > 0)
            texts[texts.Length - 1].text = userInput;
    }

    int AddInterpreterLines(List<string> interpretation)
    {
        for (int i = 0; i < interpretation.Count; i++)
        {
            GameObject res = Instantiate(respLine, msgList.transform);
            res.transform.SetAsLastSibling();

            RectTransform listRect = msgList.GetComponent<RectTransform>();
            listRect.sizeDelta = new Vector2(listRect.sizeDelta.x, listRect.sizeDelta.y + 35.0f);

            TMP_Text textComp = res.GetComponentInChildren<TMP_Text>();
            if (textComp != null)
                textComp.text = interpretation[i];
        }

        return interpretation.Count;
    }

    void ScrollToBottom()
    {
        if (lines > 4)
        {
            sr.velocity = new Vector2(0, 450);
        }
        else
        {
            sr.verticalNormalizedPosition = 0;
        }
    }

    void Update()
    {
        // Pastikan input selalu fokus
        if (!terminalInput.isFocused)
        {
            terminalInput.ActivateInputField();
        }
    }
}
