using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Fate_unlock : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_Fate_rewards DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/fate/unlock" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Fate_unlock()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id);
	}
}
