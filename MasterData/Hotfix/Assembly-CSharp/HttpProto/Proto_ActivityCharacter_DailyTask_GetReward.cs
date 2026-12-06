using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ActivityCharacter_DailyTask_GetReward : Proto_Base
{
	private delegate void delegateCreateForm(List<int> listTask);

	public ProtoData_ActiveReward[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/daily/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ActivityCharacter_DailyTask_GetReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> listTask)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(listTask));
	}
}
