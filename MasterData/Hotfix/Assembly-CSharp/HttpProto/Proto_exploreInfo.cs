using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_exploreInfo : Proto_Base
{
	private delegate void delegateCreateForm(int activityId);

	public ProtoData_exploreInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/explore/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_exploreInfo()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int activityId)
	{
		_form = new WWWForm();
		AddValue("actId", activityId);
	}
}
