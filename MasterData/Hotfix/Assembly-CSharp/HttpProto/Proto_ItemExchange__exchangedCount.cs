using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ItemExchange__exchangedCount : Proto_Base
{
	private delegate void delegateCreateForm(int in_cItemId);

	public ProtoData_ItemExchange__exchangedCount DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/exchangecount" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ItemExchange__exchangedCount()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_cItemId)
	{
		_form = new WWWForm();
		AddValue("cItemId", in_cItemId.ToString());
	}
}
