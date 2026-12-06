using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Friend__acceptRequest : Proto_Base
{
	private delegate void delegateCreateForm(bool accept, int in_userId);

	public ProtoData_Friend__acceptRequest DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/agree" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Friend__acceptRequest()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(bool accept, int in_userId)
	{
		_form = new WWWForm();
		AddValue("result", accept ? "1" : "0");
		AddValue("friendId", in_userId.ToString());
	}
}
