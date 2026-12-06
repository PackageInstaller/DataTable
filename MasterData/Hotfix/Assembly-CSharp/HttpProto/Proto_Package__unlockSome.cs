using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Package__unlockSome : Proto_Base
{
	private delegate void delegateCreateForm(int locked, List<long> in_equipList);

	public ProtoData_Package__unlockSome DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/lock/some" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Package__unlockSome()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int locked, List<long> in_equipList)
	{
		_form = new WWWForm();
		AddValue("locked", locked.ToString());
		AddValue("list", Parser.GetJsonStringOfEquipWear(in_equipList));
	}
}
