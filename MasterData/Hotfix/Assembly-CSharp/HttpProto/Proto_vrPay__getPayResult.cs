using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_vrPay__getPayResult : Proto_Base
{
	private delegate void delegateCreateForm(string order, string token, string channel);

	public ProtoData_vrPay__getPayResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/result" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_vrPay__getPayResult()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string order, string token, string channel)
	{
		_form = new WWWForm();
		AddValue("order_id", order);
		AddValue("token", token);
		AddValue("channel", channel);
	}
}
