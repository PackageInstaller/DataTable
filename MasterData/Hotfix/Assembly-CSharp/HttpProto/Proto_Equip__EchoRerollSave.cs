using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__EchoRerollSave : Proto_Base
{
	private delegate void delegateCreateForm(long in_itemId);

	public ProtoData_Equip__EchoRerollSaveResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/echo/reroll/save" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__EchoRerollSave()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(long in_itemId)
	{
		_form = new WWWForm();
		AddValue("itemId", in_itemId.ToString());
	}
}
