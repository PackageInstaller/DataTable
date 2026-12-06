using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class ProtoData_Message_finish : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/sms/post" + SessionVarify.Get(), in_strArgs);
	}

	public ProtoData_Message_finish()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id);
	}
}
