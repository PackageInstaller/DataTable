using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NoticeEditor_set : Proto_Base
{
	private delegate void delegateCreateForm(int type, int serverId, string content, List<int> channelList);

	public int DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/set/notice", in_strArgs);
	}

	public Proto_NoticeEditor_set()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int type, int serverId, string content, List<int> channelList)
	{
		_form = new WWWForm();
		AddValue("type", type.ToString());
		AddValue("serverId", serverId.ToString());
		AddValue("content", content);
		AddValue("channelList", Parser.GetJsonStringOfList(channelList));
	}
}
