using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_BountyEvent_Info : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_BountyEvent_Info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/wanted/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_BountyEvent_Info()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
