using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Player_setSign : Proto_Base
{
	private delegate void delegateCreateForm(string sign);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/set/phrase" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Player_setSign()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string sign)
	{
		_form = new WWWForm();
		AddValue("phrase", sign);
	}
}
