using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NoticeEditor_update : Proto_Base
{
	private delegate void delegateCreateForm(int noticeId, int serverId, string content, List<int> channelList);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/update/notice", in_strArgs);
	}

	public Proto_NoticeEditor_update()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int noticeId, int serverId, string content, List<int> channelList)
	{
		_form = new WWWForm();
		AddValue("noticeId", noticeId.ToString());
		AddValue("serverId", serverId.ToString());
		AddValue("content", content);
		AddValue("channelList", Parser.GetJsonStringOfList(channelList));
	}
}
