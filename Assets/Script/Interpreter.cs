using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Interpreter : MonoBehaviour
{
    List<string> response = new List<string>();

    public List<string> Interpret(string userInput)
    {
        response.Clear();

        string[] args = userInput.Split();

        if (args[0] == "help")
        {
            response.Add("This shite terminal won't wrokingh");
            response.Add("Hello World!");

            return response;
        }
        else if (args[0] == "Bahlil")
        {
            response.Add("Bahlil adalah goblin kematian yang dapat merubah pertalite menjadi elixir khusus yang disebut bahenol");
            return response;
        }
        else if (args[0] == "Prabowo")
        {
            response.Add("Presiden berbiji satu");
            return response;
        }
        else if (args[0] == "Gibran")
        {
            response.Add("Fufufamfam");
            return response;
        }
        else if (args[0] == "penseepis")
        {
            response.Add("JOSS ahhh");
            return response;
        }
        else
        {
            response.Add("Command not recognised, type 'help' for a list of command");

            return response;

        }
    }
}
