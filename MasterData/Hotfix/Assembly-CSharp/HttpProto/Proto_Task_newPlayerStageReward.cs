using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Task_newPlayerStageReward : Proto_Base
{
	private delegate void delegateCreateForm(int id, int flag);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/new/user/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Task_newPlayerStageReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id, int flag)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
		AddValue("flag", flag.ToString());
	}
}
