using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CommandLineInputField : MonoBehaviour
{
	public InputField inputField;

	public CommandLineCore cliCore;

	public EventSystem myEventSystem;

	public ScrollRect scroll;

	public Text output;

	private List<string> previousCommands;

	private int commandPos = -1;

	private bool caretFound;

	private GameObject caret;

	private void Awake()
	{
		if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
		{
			myEventSystem.gameObject.SetActive(value: true);
		}
		inputField.onEndEdit.AddListener(delegate
		{
			if (Application.isMobilePlatform)
			{
				SendCommandToCore();
			}
			else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
			{
				SendCommandToCore();
				inputField.ActivateInputField();
			}
		});
		previousCommands = new List<string>();
		cliCore.initPos = transform.parent.position;
	}

	private void OnEnable()
	{
		if (!Application.isMobilePlatform)
		{
			inputField.ActivateInputField();
		}
	}

	private void Update()
	{
		if (!caretFound)
		{
			caret = GameObject.Find("CLIU-InputField Input Caret");
			if (caret != null)
			{
				caret.transform.SetSiblingIndex(1);
				caretFound = true;
			}
		}
		if (Input.GetKeyDown(KeyCode.UpArrow))
		{
			commandPos--;
			if (commandPos < 0)
			{
				commandPos = 0;
			}
			try
			{
				if (previousCommands.Count > 0)
				{
					inputField.text = previousCommands.get_Item(Mathf.Clamp(commandPos, 0, previousCommands.Count - 1));
				}
			}
			catch (Exception)
			{
				throw;
			}
			inputField.MoveTextEnd(shift: false);
		}
		if (!Input.GetKeyDown(KeyCode.DownArrow))
		{
			return;
		}
		commandPos++;
		if (commandPos > previousCommands.Count - 1)
		{
			commandPos = previousCommands.Count;
			inputField.text = "";
		}
		else
		{
			try
			{
				inputField.text = previousCommands.get_Item(Mathf.Clamp(commandPos, 0, previousCommands.Count - 1));
			}
			catch (Exception)
			{
				throw;
			}
		}
		inputField.MoveTextEnd(shift: false);
	}

	public void SendCommandToCore()
	{
		if (!(inputField.text != ""))
		{
			return;
		}
		Debug.LogError("command: " + inputField.text);
		SaveCommand(inputField.text);
		PrintInputOnView(inputField.text);
		string[] separator = new string[2] { "\n", "\r\n" };
		string[] array = inputField.text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 0)
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!text.Trim().StartsWith("//"))
				{
					string[] array3 = text.Split(' ');
					cliCore.RunCommand(array3);
				}
			}
		}
		inputField.text = "";
	}

	private void SaveCommand(string _1)
	{
		previousCommands.Add(_1);
		commandPos = previousCommands.Count;
	}

	private void PrintInputOnView(string _1)
	{
		output.text = output.text + "\n> " + _1;
	}

	public void PrintOutputOnView(string _1)
	{
		output.text = output.text + "\n" + _1 + "\n";
	}

	public void PrintColoredOutputOnView(string _1, string _1)
	{
		output.text = output.text + "\n<color=" + _1 + ">" + _1 + "</color>\n";
	}

	public void Clear()
	{
		output.text = "";
	}
}
