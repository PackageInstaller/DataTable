using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Package_selectOptionalGift : Proto_Base
{
	private delegate void delegateCreateForm(int in_cItemId, int num, List<int> list);

	public ProtoData_Package_optionalGiftData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/open/gift" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Package_selectOptionalGift()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_cItemId, int num, List<int> in_list)
	{
		_form = new WWWForm();
		AddValue("id", in_cItemId.ToString());
		AddValue("list", Parser.GetJsonStringOfList(in_list));
		AddValue("num", num.ToString());
	}
}
