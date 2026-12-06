using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_ResetTalent : Proto_Base
{
	private delegate void delegateCreateForm(int charId);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/reset/talent" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Buddy_ResetTalent()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int charId)
	{
		_form = new WWWForm();
		AddValue("charaId", charId);
	}
}
