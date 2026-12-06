using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ActivitySignIn_SignInReward : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_ActivitySignIn_SignInReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/sign/in" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ActivitySignIn_SignInReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
	}
}
