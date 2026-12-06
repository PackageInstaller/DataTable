using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__newAwake : Proto_Base
{
	private delegate void delegateCreateForm(long in_itemId, List<VecLongInt> in_listChoose);

	public ProtoData_Equip__Promote DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/awake" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__newAwake()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(long in_itemId, List<VecLongInt> in_listChoose)
	{
		_form = new WWWForm();
		AddValue("itemId", in_itemId.ToString());
		AddValue("itemList", Parser.GetJsonStringOfNewEquipAwake(in_listChoose));
	}
}
