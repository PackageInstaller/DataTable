using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_HoldUp_getReward : Proto_Base
{
	private delegate void delegateCreateForm(int dungeonId, int rewardId);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/holdup/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_HoldUp_getReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int dungeonId, int rewardId)
	{
		_form = new WWWForm();
		AddValue("dungeonId", dungeonId.ToString());
		AddValue("rewardId", rewardId.ToString());
	}
}
