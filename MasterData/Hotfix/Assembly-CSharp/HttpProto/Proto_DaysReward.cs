using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_DaysReward : Proto_Base
{
	private delegate void delegateCreateForm(int mainId, int days);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/days/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_DaysReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id, int days)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
		AddValue("days", days.ToString());
	}
}
