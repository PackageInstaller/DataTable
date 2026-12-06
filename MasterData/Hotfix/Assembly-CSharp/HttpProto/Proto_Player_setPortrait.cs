using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Player_setPortrait : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/set/portrait" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Player_setPortrait()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id);
	}
}
