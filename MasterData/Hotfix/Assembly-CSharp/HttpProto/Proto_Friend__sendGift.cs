using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Friend__sendGift : Proto_Base
{
	private delegate void delegateCreateForm(int in_userId);

	public ProtoData_Friend__brief FRIEND_DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/send/gift" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Friend__sendGift()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_userId)
	{
		_form = new WWWForm();
		AddValue("friendId", in_userId.ToString());
	}
}
