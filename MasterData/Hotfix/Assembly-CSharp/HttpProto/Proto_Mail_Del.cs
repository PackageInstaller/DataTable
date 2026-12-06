using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Mail_Del : Proto_Base
{
	private delegate void delegateCreateForm(List<int> mailids);

	public int[] DATA;

	public int[] _DATA => DATA ?? new int[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/mail/delete" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Mail_Del()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> mailids)
	{
		_form = new WWWForm();
		AddValue("ids", Parser.GetJsonStringOfList(mailids));
	}
}
