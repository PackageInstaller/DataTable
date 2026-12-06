using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Register_getRandomName : Proto_Base
{
	private delegate void delegateCreateForm(int in_serverId);

	public string DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/generate/name" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Register_getRandomName()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_serverId)
	{
		_form = new WWWForm();
		AddValue("serverId", in_serverId.ToString());
	}
}
