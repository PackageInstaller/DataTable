using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Shop_PayExtReward : Proto_Base
{
	private delegate void delegateCreateForm(int id, string payCode);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/pay/ext/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Shop_PayExtReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id, string payCode)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
		AddValue("payCode", payCode);
	}
}
