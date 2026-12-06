using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Param_set : Proto_Base
{
	private delegate void delegateCreateForm(string in_name, int in_value);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/bt/update" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Param_set()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string in_name, int in_value)
	{
		_form = new WWWForm();
		JSONObject jSONObject = new JSONObject();
		jSONObject.AddField(in_name, in_value);
		AddValue("bt_info", jSONObject.ToString());
	}
}
