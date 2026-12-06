using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Activity_Collection_Reward : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/collection/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Activity_Collection_Reward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
	}
}
