using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_LikeUser : Proto_Base
{
	private delegate void delegateCreateForm(int in_userId);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/like" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_LikeUser()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_userId)
	{
		_form = new WWWForm();
		AddValue("recvUserId", in_userId.ToString());
	}
}
