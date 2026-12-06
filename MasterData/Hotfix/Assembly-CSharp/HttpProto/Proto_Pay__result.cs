using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Pay__result : Proto_Base
{
	private delegate void delegateCreateForm(string in_orderId);

	public ProtoData_Pay__result DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/result" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Pay__result()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string in_orderId)
	{
		_form = new WWWForm();
		AddValue("orderId", in_orderId);
	}
}
