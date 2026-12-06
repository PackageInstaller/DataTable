using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Pay__transaction : Proto_Base
{
	private delegate void delegateCreateForm(int in_currencyId);

	public ProtoData_Pay__transaction DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/transaction" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Pay__transaction()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_currencyId)
	{
		_form = new WWWForm();
		AddValue("id", in_currencyId.ToString());
	}
}
