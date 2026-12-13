using System;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

public class CommandLineModuleObjects : CommandLineModule
{
	private void Start()
	{
		commands.Add("call", Call);
		commands.Add("callall", CallAll);
		commands.Add("callbytag", CallTag);
		commands.Add("destroy", DestroyObj);
		commands.Add("destroytag", DestroyTag);
		commands.Add("instantiate", InstantiateObj);
		commands.Add("show_character_properties", ShowCharacterProperties);
		commands.Add("show_character_battle_power", ShowCharacterBattlePower);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("call string:methodName string:gameObjectName\n");
		stringBuilder.Append("callbytag string:methodName string:gameObjectTag\n");
		stringBuilder.Append("callall string:methodName\n");
		stringBuilder.Append("destroy string:gameObjectName\n");
		stringBuilder.Append("destroytag string:gameObjectsTag\n");
		stringBuilder.Append("instantiate string:pathInAResourcesFolder\n");
		stringBuilder.Append("show_character_properties string:character id");
		stringBuilder.Append("show_character_battle_power string:character id");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	public void CallAll(string[] _1)
	{
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				array[i].SendMessage(_1[2]);
			}
			catch (Exception)
			{
			}
		}
	}

	public void Call(string[] _1)
	{
		GameObject.Find(CommandLineCore.StringWithSpaces(_1, 3)).SendMessage(_1[2]);
	}

	public void CallTag(string[] _1)
	{
		GameObject.FindGameObjectWithTag(CommandLineCore.StringWithSpaces(_1, 3)).SendMessage(_1[2]);
	}

	public void DestroyObj(string[] _1)
	{
		UnityEngine.Object.Destroy(GameObject.Find(CommandLineCore.StringWithSpaces(_1, 2)));
	}

	public void DestroyTag(string[] _1)
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag(CommandLineCore.StringWithSpaces(_1, 2));
		for (int i = 0; i < array.Length; i++)
		{
			UnityEngine.Object.Destroy(array[i]);
		}
	}

	public void InstantiateObj(string[] _1)
	{
		UnityEngine.Object.Instantiate(Resources.Load(CommandLineCore.StringWithSpaces(_1, 2)));
	}

	public void ShowCharacterProperties(string[] _1)
	{
		if (_1 == null)
		{
			CommandLineCore.Print("ShowCharacterProperties args is null");
			return;
		}
		string text = string.Empty;
		foreach (string text2 in _1)
		{
			text += text2;
			text += "|";
		}
		if (_1.Length < 3)
		{
			CommandLineCore.Print($"ShowCharacterProperties args:{text}");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print($"ShowCharacterProperties args{text} is not number");
			return;
		}
		IStaticActor staticActor = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ahD(result);
		if (staticActor == null)
		{
			CommandLineCore.Print("ShowCharacterProperties can't find actor id:" + result);
			return;
		}
		staticActor._0024qGD();
		CommandLineCore.Print($"ShowCharacterProperties:{result} OK, check unity console!");
	}

	private void ShowCharacterBattlePower(string[] _1)
	{
		if (_1 == null)
		{
			CommandLineCore.Print("ShowCharacterBattlePower args is null");
			return;
		}
		string text = string.Empty;
		foreach (string text2 in _1)
		{
			text += text2;
			text += "|";
		}
		if (_1.Length < 3)
		{
			CommandLineCore.Print($"ShowCharacterBattlePower args:{text}");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print($"ShowCharacterBattlePower args{text} is not number");
			return;
		}
		IStaticActor staticActor = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ahD(result);
		if (staticActor == null)
		{
			CommandLineCore.Print("ShowCharacterBattlePower can't find actor id:" + result);
			return;
		}
		staticActor._0024hfC();
		CommandLineCore.Print($"ShowCharacterBattlePower:{result} OK, check unity console!");
	}
}
