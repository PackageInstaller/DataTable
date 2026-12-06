using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_unlockBuddy : Proto_Base
{
	private delegate void delegateCreateForm(int in_buddyId);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/buddy/unlockBuddy" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Buddy_unlockBuddy()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_buddyId)
	{
		_form = new WWWForm();
		AddValue("buddyId", in_buddyId.ToString());
	}
}
