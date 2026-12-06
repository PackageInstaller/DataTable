using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_RotationActivity_Info : Proto_Base
{
	private delegate void delegateCreateForm(int activity_id);

	public ProtoData_RotationActivity_Info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/rotation/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_RotationActivity_Info()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int activity_id)
	{
		_form = new WWWForm();
		AddValue("actId", activity_id);
	}
}
