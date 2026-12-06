using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_BlackList_Add : Proto_Base
{
	private delegate void delegateCreateForm(List<int> userIds);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/set/blacklist" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_BlackList_Add()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> userIds)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(userIds));
	}
}
