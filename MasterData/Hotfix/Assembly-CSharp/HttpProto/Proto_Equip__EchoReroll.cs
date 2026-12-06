using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__EchoReroll : Proto_Base
{
	private delegate void delegateCreateForm(long in_itemId, int[] in_lockEchoIndex);

	public ProtoData_Equip__EchoRerollResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/echo/reroll" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__EchoReroll()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(long in_itemId, int[] in_lockEchoIndex)
	{
		_form = new WWWForm();
		AddValue("itemId", in_itemId.ToString());
		List<int> in_list = ((in_lockEchoIndex != null) ? new List<int>(in_lockEchoIndex) : new List<int>());
		AddValue("lockEchoIndex", Parser.GetJsonStringOfList(in_list));
	}
}
