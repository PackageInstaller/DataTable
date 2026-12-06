using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ItemExchange__exchange : Proto_Base
{
	private delegate void delegateCreateForm(int in_cItemId, int in_itemNum);

	public ProtoData_ItemExchange__exchanged DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/exchange" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ItemExchange__exchange()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_cItemId, int in_itemNum)
	{
		_form = new WWWForm();
		AddValue("cItemId", in_cItemId.ToString());
		AddValue("count", in_itemNum.ToString());
	}
}
