using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Task_completeActivity : Proto_Base
{
	private delegate void delegateCreateForm(int taskId);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/days/post" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Task_completeActivity()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int taskId)
	{
		_form = new WWWForm();
		AddValue("taskId", taskId.ToString());
	}
}
