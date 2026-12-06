using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Task_completeTaskDaily : Proto_Base
{
	private delegate void delegateCreateForm(List<int> list, int actId);

	public ProtoData_Task_compList[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/post/ref" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Task_completeTaskDaily()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> list, int actId)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(list));
		AddValue("actId", actId);
	}
}
