using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Shop_Recharge_getInfo : Proto_Base
{
	private delegate void delegateCreateForm(int day);

	public ProtoData_Shop_Recharge_info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/recharge/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Shop_Recharge_getInfo()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int shopId)
	{
		_form = new WWWForm();
		AddValue("shopId", shopId);
	}
}
