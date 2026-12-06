using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Player_rename : Proto_Base
{
	private delegate void delegateCreateForm(string rename);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/rename" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Player_rename()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string rename)
	{
		_form = new WWWForm();
		AddValue("rename", rename);
	}
}
