using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Team_Select : Proto_Base
{
	private delegate void delegateCreateForm(int in_id);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/team/select" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Team_Select()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_id)
	{
		_form = new WWWForm();
		AddValue("id", in_id.ToString());
	}
}
