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

	private void SetInt(string[] _1)
	{
		PlayerPrefs.SetInt(CommandLineCore.StringWithPipes(_1[2]), int.Parse(_1[3]));
	}

	private void SetFloat(string[] _1)
	{
		PlayerPrefs.SetFloat(CommandLineCore.StringWithPipes(_1[2]), float.Parse(_1[3]));
	}

	private void SetString(string[] _1)
	{
		PlayerPrefs.SetString(CommandLineCore.StringWithPipes(_1[2]), CommandLineCore.StringWithPipes(_1[3]));
	}

	private void GetInt(string[] _1)
	{
		CommandLineCore.Print(PlayerPrefs.GetInt(CommandLineCore.StringWithPipes(_1[2])).ToString());
	}

	private void GetFloat(string[] _1)
	{
		CommandLineCore.Print(PlayerPrefs.GetFloat(CommandLineCore.StringWithPipes(_1[2])).ToString());
	}

	private void GetString(string[] _1)
	{
		CommandLineCore.Print(PlayerPrefs.GetString(CommandLineCore.StringWithPipes(_1[2])));
	}

	private void SaveAll(string[] _1)
	{
		PlayerPrefs.Save();
		CommandLineCore.PrintSuccess("PlayerPrefs successfully saved!");
	}

	private void DeleteAll(string[] _1)
	{
		PlayerPrefs.DeleteAll();
		CommandLineCore.PrintSuccess("All PlayerPrefs were successfully deleted!");
	}
}
