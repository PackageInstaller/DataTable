using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(CommandLineModuleSettings))]
public abstract class CommandLineModule : MonoBehaviour
{
	public Dictionary<string, Action<string[]>> commands = new Dictionary<string, Action<string[]>>();

	public void Execute(string[] p1)
	{
		try
		{
			string text = p1[1].ToLower();
			if (!(p1[0].ToLower() == "h") && !(p1[0].ToLower() == "-h") && !(p1[0].ToLower() == "help"))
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
						commands.get_Item(text)(p1);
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

	public static void Print(string p1)
	{
		CommandLineCore.Print(p1);
		Debug.Log(p1);
	}

	public static void PrintWarning(string p1)
	{
		CommandLineCore.PrintWarning(p1);
		Debug.LogWarning(p1);
	}

	public static void PrintError(string p1)
	{
		CommandLineCore.PrintError(p1);
		Debug.LogError(p1);
	}

	public static void PrintSuccess(string p1)
	{
		CommandLineCore.Print(p1, "#00CC00");
		Debug.Log($"<color=#008800>{p1}</color>");
	}
}
