using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NoticeContext_get : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_NoticeContext DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/get/notice/{0}?channel={1}&pchannel={2}&os={3}", in_strArgs);
	}

	public Proto_NoticeContext_get()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
