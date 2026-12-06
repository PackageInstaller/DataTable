using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Player_setGachaSign : Proto_Base
{
	private delegate void delegateCreateForm(int day);

	public ProtoData_GachaSign__reward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/sign/overlap" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Player_setGachaSign()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int day)
	{
		_form = new WWWForm();
		AddValue("day", day);
	}
}
