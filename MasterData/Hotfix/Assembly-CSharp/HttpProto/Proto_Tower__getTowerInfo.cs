using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Tower__getTowerInfo : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_Tower__info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/tower/get/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Tower__getTowerInfo()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
