using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_bindAccount : Proto_Base
{
	private delegate void delegateCreateForm(string in_extraParams);

	public ProtoData_bindAccount DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/rebind" + SessionVarify.Get() + "/{0}/{1}/{2}", in_strArgs);
	}

	public Proto_bindAccount()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string in_extraParams)
	{
		_form = new WWWForm();
		AddValue("extParams", in_extraParams);
	}
}
