using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Package_addItems : Proto_Base
{
	private delegate void delegateCreateForm(List<VecInt2> in_list);

	public ProtoData_Item[] DATA;

	public ProtoData_Item[] _GET_ITEMLIST => DATA ?? new ProtoData_Item[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/op/" + Singleton<PlayerManager>.Get().Master.UserID + "/1", in_strArgs);
	}

	public Proto_Package_addItems()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<VecInt2> in_list)
	{
		_form = new WWWForm();
		AddValue("itemList", Parser.GetJsonStringOfAddItemsList(in_list));
	}
}
