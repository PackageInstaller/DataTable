using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Passport_buyLevel : Proto_Base
{
	private delegate void delegateCreateForm(int level);

	public ProtoData_Passport_buyLevelInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/passport/buy/level" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Passport_buyLevel()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int level)
	{
		_form = new WWWForm();
		AddValue("count", level.ToString());
	}
}
