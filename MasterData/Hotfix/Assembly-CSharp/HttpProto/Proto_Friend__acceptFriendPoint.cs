using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Friend__acceptFriendPoint : Proto_Base
{
	private delegate void delegateCreateForm(int in_userId);

	public ProtoData_Item[] DATA;

	public ProtoData_Item[] _DATA => DATA ?? new ProtoData_Item[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/acceptgift" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Friend__acceptFriendPoint()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_userId)
	{
		_form = new WWWForm();
		AddValue("friendId", in_userId.ToString());
	}
}
