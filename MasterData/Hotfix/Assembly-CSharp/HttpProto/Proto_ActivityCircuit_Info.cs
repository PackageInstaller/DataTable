using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ActivityCircuit_Info : Proto_Base
{
	private delegate void delegateCreateForm(int actId);

	public ProtoData_ActivityCircuit_Info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/circuit/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ActivityCircuit_Info()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int actId)
	{
		_form = new WWWForm();
		AddValue("actId", actId);
	}
}
