using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__SuitReroll : Proto_Base
{
	private delegate void delegateCreateForm(long in_itemId1, long in_itemId2);

	public ProtoData_Equip__SuitReroll DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/reroll" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__SuitReroll()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(long in_itemId1, long in_itemId2)
	{
		_form = new WWWForm();
		AddValue("itemId1", in_itemId1.ToString());
		AddValue("itemId2", in_itemId2.ToString());
	}
}
