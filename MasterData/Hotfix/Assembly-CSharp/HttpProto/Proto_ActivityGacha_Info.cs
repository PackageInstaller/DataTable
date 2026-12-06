using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ActivityGacha_Info : Proto_Base
{
	private delegate void delegateCreateForm(List<int> listPoolId);

	public ProtoData_ActivityGacha_PoolInfo[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/lottery/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ActivityGacha_Info()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> listPoolId)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(listPoolId));
	}
}
