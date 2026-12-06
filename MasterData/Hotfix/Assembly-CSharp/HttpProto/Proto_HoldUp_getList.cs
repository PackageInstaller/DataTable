using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_HoldUp_getList : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_HoldUp_task[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/holdup/list" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_HoldUp_getList()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
