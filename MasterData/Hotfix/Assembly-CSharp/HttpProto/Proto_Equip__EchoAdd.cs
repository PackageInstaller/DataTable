using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__EchoAdd : Proto_Base
{
	private delegate void delegateCreateForm(long in_itemId);

	public ProtoData_Equip__EchoAddResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/echo/add" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__EchoAdd()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(long in_itemId)
	{
		_form = new WWWForm();
		AddValue("itemId", in_itemId.ToString());
	}
}
