using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_BuddyPlay_GetReward : Proto_Base
{
	private delegate void delegateCreateForm(int buddyPlayId);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/chara/play/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_BuddyPlay_GetReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int buddyPlayId)
	{
		_form = new WWWForm();
		AddValue("id", buddyPlayId);
	}
}
