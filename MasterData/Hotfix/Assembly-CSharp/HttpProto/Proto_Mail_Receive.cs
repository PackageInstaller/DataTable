using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Mail_Receive : Proto_Base
{
	private delegate void delegateCreateForm(List<int> mailids);

	public ProtoData_Mail_Receive_Data DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/mail/receive" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Mail_Receive()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> mailids)
	{
		_form = new WWWForm();
		AddValue("ids", Parser.GetJsonStringOfList(mailids));
	}
}
