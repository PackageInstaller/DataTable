using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class ProtoData_Message_getGift : Proto_Base
{
	private delegate void delegateCreateForm(int id, int index);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/sms/get/gift" + SessionVarify.Get(), in_strArgs);
	}

	public ProtoData_Message_getGift()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id, int index)
	{
		_form = new WWWForm();
		AddValue("id", id);
		AddValue("inx", index);
	}
}
