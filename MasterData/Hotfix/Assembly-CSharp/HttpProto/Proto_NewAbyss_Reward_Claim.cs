using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_Reward_Claim : Proto_Base
{
	private delegate void delegateCreateForm(List<int> list);

	public ProtoData_NewAbyss_ClaimResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_NewAbyss_Reward_Claim()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(list));
	}
}
