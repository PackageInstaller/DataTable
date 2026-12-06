using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Passport_completeTask : Proto_Base
{
	private delegate void delegateCreateForm(List<int> list);

	public ProtoData_Passport_taskInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/passport/post/task" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Passport_completeTask()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(list));
	}
}
