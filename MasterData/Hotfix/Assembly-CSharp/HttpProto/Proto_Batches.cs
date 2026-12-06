using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Batches : Proto_Base
{
	private delegate void delegateCreateForm(Proto_Base[] batches);

	public string DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/main/batches" + SessionVarify.Get() + "/{0}", in_strArgs);
	}

	public Proto_Batches()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(Proto_Base[] batches)
	{
		_form = new WWWForm();
		JSONObject jSONObject = new JSONObject();
		for (int i = 0; i < batches.Length; i++)
		{
			JSONObject jSONObject2 = new JSONObject();
			batches[i].CreateForm();
			jSONObject2.AddField("url", batches[i].Param_FullUrl);
			jSONObject2.AddField("body", batches[i].FormBase64String);
			jSONObject.Add(jSONObject2);
		}
		AddValue("list", jSONObject.ToString());
	}
}
