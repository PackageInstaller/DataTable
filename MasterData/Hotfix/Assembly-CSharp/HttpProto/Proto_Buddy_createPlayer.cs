using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_createPlayer : Proto_Base
{
	private delegate void delegateCreateForm(string name, string code, int sex);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/set/name" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Buddy_createPlayer()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string name, string code, int sex)
	{
		_form = new WWWForm();
		AddValue("userName", name);
		AddValue("inviteCode", code);
		AddValue("sex", sex);
	}
}
