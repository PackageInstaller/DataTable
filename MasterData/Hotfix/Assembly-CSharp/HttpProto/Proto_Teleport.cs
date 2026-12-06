using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Teleport : Proto_Base
{
	private delegate void delegateCreateForm(int in_from, int in_to);

	public ProtoData_UseItem[] USE_ITEMLIST;

	public ProtoData_UseItem[] _USE_ITEMLIST => USE_ITEMLIST ?? new ProtoData_UseItem[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/buddy/consumestamina" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Teleport()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_from, int in_to)
	{
		_form = new WWWForm();
		AddValue("srcTeleportId", in_from.ToString());
		AddValue("desTeleportId", in_to.ToString());
	}
}
