using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_exploreReward : Proto_Base
{
	private delegate void delegateCreateForm(int activityId, int rewardId);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/explore/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_exploreReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int activityId, int rewardId)
	{
		_form = new WWWForm();
		AddValue("actId", activityId);
		AddValue("id", rewardId);
	}
}
