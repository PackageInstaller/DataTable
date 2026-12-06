using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Package_consume : Proto_Base
{
	private delegate void delegateCreateForm(long in_itemId, int in_itemNum, int in_buddyId, int in_confirmed);

	public ProtoData_Package_useData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/use" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Package_consume()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(long in_itemId, int in_itemNum, int in_buddyId, int in_confirmed)
	{
		_form = new WWWForm();
		AddValue("itemId", in_itemId.ToString());
		AddValue("itemNum", in_itemNum.ToString());
		AddValue("buddyid", in_buddyId.ToString());
		AddValue("isconfirmed", in_confirmed.ToString());
	}
}
