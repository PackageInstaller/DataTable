using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__newUnWear : Proto_Base
{
	private delegate void delegateCreateForm(int in_buddyId, List<long> in_equipList);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/unwear" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__newUnWear()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_buddyId, List<long> in_equipList)
	{
		_form = new WWWForm();
		AddValue("buddyId", in_buddyId.ToString());
		AddValue("list", Parser.GetJsonStringOfEquipWear(in_equipList));
	}
}
