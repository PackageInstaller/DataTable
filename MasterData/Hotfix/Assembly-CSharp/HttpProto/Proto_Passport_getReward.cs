using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Passport_getReward : Proto_Base
{
	private delegate void delegateCreateForm(List<int> free_list, List<int> pay_list);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/passport/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Passport_getReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> free_list, List<int> pay_list)
	{
		_form = new WWWForm();
		AddValue("free_list", Parser.GetJsonStringOfList(free_list));
		AddValue("pay_list", Parser.GetJsonStringOfList(pay_list));
	}
}
