using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Player_setShowBuddy : Proto_Base
{
	private delegate void delegateCreateForm(int[] buddys);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/set/shows" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Player_setShowBuddy()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int[] buddys)
	{
		_form = new WWWForm();
		AddValue("shows", Parser.GetJsonStringOfCharacterArray(buddys));
	}
}
