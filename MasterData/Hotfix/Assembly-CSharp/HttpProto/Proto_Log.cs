using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Log : Proto_Base
{
	private delegate void delegateCreateForm(string json);

	public static string GetUrl(params object[] in_strArgs)
	{
		return "/log/client/update";
	}

	public Proto_Log()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string jsonLog)
	{
		_form = new WWWForm();
		AddValue("jsonLog", jsonLog);
	}
}
