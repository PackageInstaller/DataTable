using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_vrPay__createProduct : Proto_Base
{
	private delegate void delegateCreateForm(int iap, string channel);

	public ProtoData_vrPay__createProduct DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/transaction" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_vrPay__createProduct()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int iap, string channel)
	{
		_form = new WWWForm();
		AddValue("iap_id", iap.ToString());
		AddValue("channel", channel);
	}
}
