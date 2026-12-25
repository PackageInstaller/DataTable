using System.Text;
using UnityEngine;

public class CommandLineModulePlayerPrefs : CommandLineModule
{
	private void Start()
	{
		commands.Add("getint", GetInt);
		commands.Add("getfloat", GetFloat);
		commands.Add("getstring", GetString);
		commands.Add("setint", SetInt);
		commands.Add("setfloat", SetFloat);
		commands.Add("setstring", SetString);
		commands.Add("saveprefs", SaveAll);
		commands.Add("deleteallprefs", DeleteAll);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("getint string:key\n");
		stringBuilder.Append("getfloat string:key\n");
		stringBuilder.Append("getstring string:key\n");
		stringBuilder.Append("setint string:keyWithPipes int:value\n");
		stringBuilder.Append("setfloat string:keyWithPipes float:value\n");
		stringBuilder.Append("setstring string:keyWithPipes string:value\n");
		stringBuilder.Append("saveprefs\n");
		stringBuilder.Append("deleteallprefs");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void SetInt(string[] p1)
	{
		PlayerPrefs.SetInt(CommandLineCore.StringWithPipes(p1[2]), int.Parse(p1[3]));
	}

	private void SetFloat(string[] p1)
	{
		PlayerPrefs.SetFloat(CommandLineCore.StringWithPipes(p1[2]), float.Parse(p1[3]));
	}

	private void SetString(string[] p1)
	{
		PlayerPrefs.SetString(CommandLineCore.StringWithPipes(p1[2]), CommandLineCore.StringWithPipes(p1[3]));
	}

	private void GetInt(string[] p1)
	{
		CommandLineCore.Print(PlayerPrefs.GetInt(CommandLineCore.StringWithPipes(p1[2])).ToString());
	}

	private void GetFloat(string[] p1)
	{
		CommandLineCore.Print(PlayerPrefs.GetFloat(CommandLineCore.StringWithPipes(p1[2])).ToString());
	}

	private void GetString(string[] p1)
	{
		CommandLineCore.Print(PlayerPrefs.GetString(CommandLineCore.StringWithPipes(p1[2])));
	}

	private void SaveAll(string[] p1)
	{
		PlayerPrefs.Save();
		CommandLineCore.PrintSuccess("PlayerPrefs successfully saved!");
	}

	private void DeleteAll(string[] p1)
	{
		PlayerPrefs.DeleteAll();
		CommandLineCore.PrintSuccess("All PlayerPrefs were successfully deleted!");
	}
}
