using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BehaviacDialogData : ScriptableObject
{
	public static readonly string FUNC_NAME__DIALOG = "Dialog_showText_pre";

	public static readonly string FUNC_NAME__DIALOG_PORTRAIT = "Portrait_show";

	public static readonly string FUNC_NAME__DIALOG_PORTRAIT_CHANGE = "Portrait_changePose";

	public static readonly string FUNC_NAME__RADIO = "Dialog_clubTalk_pre";

	public static readonly string FUNC_NAME__SOUND = "Play_soundEffect";

	[SerializeField]
	public List<string> ListBtDialogCommand_key = new List<string>();

	[SerializeField]
	public List<string> ListBtDialogCommand_value = new List<string>();

	public void CopyFrom(BehaviacDialogData in_src)
	{
		if (!(in_src == null))
		{
			ListBtDialogCommand_key = in_src.ListBtDialogCommand_key;
			ListBtDialogCommand_value = in_src.ListBtDialogCommand_value;
		}
	}

	public bool ContainsKey(string in_key)
	{
		return ListBtDialogCommand_key.Contains(in_key);
	}

	public void Add(string in_key, List<string> in_value)
	{
		if (in_value == null || ContainsKey(in_key))
		{
			return;
		}
		ListBtDialogCommand_key.Add(in_key);
		string text = string.Empty;
		for (int i = 0; i < in_value.Count; i++)
		{
			if (i > 0)
			{
				text += "&";
			}
			text += in_value.get_Item(i);
		}
		ListBtDialogCommand_value.Add(text);
	}

	public int Count()
	{
		return ListBtDialogCommand_key.Count;
	}
}
