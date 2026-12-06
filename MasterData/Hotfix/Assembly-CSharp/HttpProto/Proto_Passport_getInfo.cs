using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Passport_getInfo : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_Passport_info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/passport/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Passport_getInfo()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
