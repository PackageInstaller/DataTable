using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Tutorial__set : Proto_Base
{
	private delegate void delegateCreateForm(int in_id, int in_status);

	public override bool NeedWaitNet => false;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/settutorial" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Tutorial__set()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_id, int in_status)
	{
		_form = new WWWForm();
		AddValue("tutorialId", in_id.ToString());
		AddValue("status", in_status.ToString());
	}
}
