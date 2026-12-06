using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_getUserDataBatch : Proto_Base
{
	private delegate void delegateCreateForm(List<int> in_listUserId);

	public Proto_getUserDataBatch_userBriefData[] DATA;

	public Proto_getUserDataBatch_userBriefData[] _DATA => DATA ?? new Proto_getUserDataBatch_userBriefData[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/buddy/get/summary" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Buddy_getUserDataBatch()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> in_listUserId)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(in_listUserId));
	}
}
