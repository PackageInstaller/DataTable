using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Discard_SetFlag : Proto_Base
{
	private delegate void delegateCreateForm(string title, string listDiscard);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/bt/update" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Discard_SetFlag()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string title, string listDiscard)
	{
		_form = new WWWForm();
		JSONObject jSONObject = new JSONObject();
		jSONObject.AddField(title, listDiscard);
		AddValue("bt_info", jSONObject.ToString());
	}
}
