using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dispatch_end : Proto_Base
{
	private delegate void delegateCreateForm(string id);

	public ProtoData_Dispatch_reward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dispatch/end" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dispatch_end()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string id)
	{
		_form = new WWWForm();
		AddValue("id", id);
	}
}
