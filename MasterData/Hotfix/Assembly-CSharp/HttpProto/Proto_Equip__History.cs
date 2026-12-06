using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__History : Proto_Base
{
	private delegate void delegateCreateForm();

	public int[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/history/list" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__History()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
