using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_GetNetSecProtectConfig : Proto_Base
{
	private delegate void delegateCreateForm(string bid, string sdata);

	public string DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/fwg/get/config", in_strArgs);
	}

	public Proto_GetNetSecProtectConfig()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string bid, string sdata)
	{
		_form = new WWWForm();
		AddValue("bid", bid);
		AddValue("sdata", sdata);
	}
}
