using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_BuddyPlay_GetRewardHistory : Proto_Base
{
	private delegate void delegateCreateForm(int activityId);

	public ProtoData_BuddyPlay_ActInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/chara/play/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_BuddyPlay_GetRewardHistory()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int activityId)
	{
		_form = new WWWForm();
		AddValue("actId", activityId);
	}
}
