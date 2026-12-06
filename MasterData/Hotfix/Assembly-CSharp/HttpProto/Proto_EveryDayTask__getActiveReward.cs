using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_EveryDayTask__getActiveReward : Proto_Base
{
	private delegate void delegateCreateForm(int score, int type);

	public ProtoData_ActiveReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/score/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_EveryDayTask__getActiveReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int score, int type)
	{
		_form = new WWWForm();
		AddValue("score", score.ToString());
		AddValue("type", type.ToString());
	}
}
