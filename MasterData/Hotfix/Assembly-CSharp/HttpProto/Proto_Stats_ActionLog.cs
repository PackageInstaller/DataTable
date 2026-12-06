using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Stats_ActionLog : Proto_Base
{
	private delegate void delegateCreateForm(int action, Dictionary<string, string> dictParams);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/log" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Stats_ActionLog()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int action, Dictionary<string, string> dictParams)
	{
		_form = new WWWForm();
		JSONObject jSONObject = new JSONObject();
		JSONObject jSONObject2 = new JSONObject();
		foreach (KeyValuePair<string, string> dictParam in dictParams)
		{
			jSONObject2.AddField(dictParam.Key, dictParam.Value);
		}
		jSONObject.AddField("act", action);
		jSONObject.AddField("params", jSONObject2);
		AddValue("data", jSONObject.ToString());
	}
}
