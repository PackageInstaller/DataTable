using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Shop_Recharge_getReward : Proto_Base
{
	private delegate void delegateCreateForm(int shopId, int day);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/recharge/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Shop_Recharge_getReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int shopId, int day)
	{
		_form = new WWWForm();
		AddValue("shopId", shopId);
		AddValue("day", day);
	}
}
