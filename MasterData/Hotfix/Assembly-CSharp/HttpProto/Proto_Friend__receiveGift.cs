using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Friend__receiveGift : Proto_Base
{
	private delegate void delegateCreateForm(List<int> userIds);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/receive/gift" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Friend__receiveGift()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> userIds)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(userIds));
	}
}
