using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ItemCombineSelect__combine : Proto_Base
{
	private delegate void delegateCreateForm(int in_id, List<VecInt2> in_list);

	public ProtoData_ItemCombine__combine DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/combine/select" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ItemCombineSelect__combine()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_id, List<VecInt2> in_list)
	{
		_form = new WWWForm();
		AddValue("id", in_id.ToString());
		AddValue("list", Parser.GetJsonStringOfAddItemsList(in_list).Replace("itemId", "cItemId"));
	}
}
