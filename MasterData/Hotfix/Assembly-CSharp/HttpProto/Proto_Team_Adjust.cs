using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Team_Adjust : Proto_Base
{
	private delegate void delegateCreateForm(int in_id, string in_name, int in_dungeonId, int[] in_arr);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/team/adjust" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Team_Adjust()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_id, string in_name, int in_dungeonId, int[] in_arr)
	{
		_form = new WWWForm();
		AddValue("id", in_id.ToString());
		AddValue("name", in_name);
		AddValue("dungeon_id", in_dungeonId);
		AddValue("arr", Parser.GetJsonStringOfCharacterArray(in_arr));
	}
}
