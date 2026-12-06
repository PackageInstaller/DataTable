using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Task_getTypeList : Proto_Base
{
	private delegate void delegateCreateForm(int type);

	public ProtoData_Task_getTypeList DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/list/type" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Task_getTypeList()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int type)
	{
		_form = new WWWForm();
		AddValue("taskType", type);
	}
}
