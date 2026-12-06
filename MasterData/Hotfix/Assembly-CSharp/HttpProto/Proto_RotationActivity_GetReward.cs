using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_RotationActivity_GetReward : Proto_Base
{
	private delegate void delegateCreateForm(int activity_id, List<int> list);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/rotation/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_RotationActivity_GetReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int activity_id, List<int> list)
	{
		_form = new WWWForm();
		AddValue("actId", activity_id);
		AddValue("list", Parser.GetJsonStringOfList(list));
	}
}
