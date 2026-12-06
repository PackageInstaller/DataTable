using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dispatch_interrupt : Proto_Base
{
	private delegate void delegateCreateForm(string id);

	public ProtoData_Dispatch_info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dispatch/cancel" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dispatch_interrupt()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string id)
	{
		_form = new WWWForm();
		AddValue("id", id);
	}
}
