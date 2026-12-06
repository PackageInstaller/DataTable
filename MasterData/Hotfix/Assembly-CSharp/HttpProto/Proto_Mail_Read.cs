using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Mail_Read : Proto_Base
{
	private delegate void delegateCreateForm(List<int> mailids);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/mail/read" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Mail_Read()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> mailids)
	{
		_form = new WWWForm();
		AddValue("ids", Parser.GetJsonStringOfList(mailids));
	}
}
