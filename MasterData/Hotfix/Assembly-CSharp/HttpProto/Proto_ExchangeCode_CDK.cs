using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ExchangeCode_CDK : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_ExchangeCode_CDK DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/cdk/exchange" + SessionVarify.Get() + "/{0}", in_strArgs);
	}

	public Proto_ExchangeCode_CDK()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
