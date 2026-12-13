using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(CommandLineModuleSettings))]
public abstract class CommandLineModule : MonoBehaviour
{
	public Dictionary<string, Action<string[]>> commands = new Dictionary<string, Action<string[]>>();

	public void Execute(string[] _1)
	{
		try
		{
			string text = _1[1].ToLower();
			if (!(_1[0].ToLower() == "h") && !(_1[0].ToLower() == "-h") && !(_1[0].ToLower() == "help"))
			{
				switch (text)
				{
				case "h":
				case "-h":
				case "help":
					break;
				default:
					if (commands.ContainsKey(text))
					{
						commands.get_Item(text)(_1);
					}
					return;
				}
			}
			Help();
		}
		catch (Exception ex)
		{
			CommandLineCore.PrintError(ex.ToString());
		}
	}

	public virtual void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (KeyValuePair<string, Action<string[]>> command in commands)
		{
			stringBuilder.Append(command.Key);
			num++;
			if (num < commands.Count)
			{
				stringBuilder.Append("\n");
			}
		}
		CommandLineCore.Print(stringBuilder.ToString());
	}

	public static void Print(string _1)
	{
		CommandLineCore.Print(_1);
		Debug.Log(_1);
	}

	public static void PrintWarning(string _1)
	{
		CommandLineCore.PrintWarning(_1);
		Debug.LogWarning(_1);
	}

	public static void PrintError(string _1)
	{
		CommandLineCore.PrintError(_1);
		Debug.LogError(_1);
	}

	public static void PrintSuccess(string _1)
	{
		CommandLineCore.Print(_1, "#00CC00");
		Debug.Log($"<color=#008800>{_1}</color>");
	}
}
