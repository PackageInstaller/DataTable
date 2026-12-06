using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_vrPay__fixPayResult : Proto_Base
{
	private delegate void delegateCreateForm(string channel);

	public ProtoData_vrPay__fixPayResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/fix" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_vrPay__fixPayResult()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string channel)
	{
		_form = new WWWForm();
		AddValue("channel", channel);
	}
}
