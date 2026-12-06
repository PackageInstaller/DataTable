using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Avg_EndDay : Proto_Base
{
	private delegate void delegateCreateForm(int eventId);

	public ProtoData_Avg_Event DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/end/day" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Avg_EndDay()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int eventId)
	{
		_form = new WWWForm();
		AddValue("eventId", eventId);
	}
}
