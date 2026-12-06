using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_exploreSet : Proto_Base
{
	private delegate void delegateCreateForm(int activityId, int markId, int markData);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/explore/set" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_exploreSet()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int activityId, int markId, int markData)
	{
		_form = new WWWForm();
		AddValue("actId", activityId);
		AddValue("id", markId);
		AddValue("data", markData.ToString());
	}
}
