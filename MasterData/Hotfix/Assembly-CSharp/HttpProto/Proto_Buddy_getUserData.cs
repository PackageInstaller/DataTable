using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_getUserData : Proto_Base
{
	private delegate void delegateCreateForm(int in_userId, int in_dataFlag);

	public Proto_Buddy_getUserData_userData USER_DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/buddy/getUserData" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Buddy_getUserData()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_userId, int in_dataBitFlag)
	{
		_form = new WWWForm();
		AddValue("flag", in_dataBitFlag.ToString());
		AddValue("userId", in_userId.ToString());
	}
}
