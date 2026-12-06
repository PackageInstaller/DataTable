using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Task_completeTaskAchieve : Proto_Base
{
	private delegate void delegateCreateForm(List<int> list);

	public ProtoData_Task_achievePost[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/post/achieve" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Task_completeTaskAchieve()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(list));
	}
}
