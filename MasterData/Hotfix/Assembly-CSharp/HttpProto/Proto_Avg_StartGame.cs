using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Avg_StartGame : Proto_Base
{
	private delegate void delegateCreateForm(int charId);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/set/chara" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Avg_StartGame()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int charId)
	{
		_form = new WWWForm();
		AddValue("charaId", charId);
	}
}
