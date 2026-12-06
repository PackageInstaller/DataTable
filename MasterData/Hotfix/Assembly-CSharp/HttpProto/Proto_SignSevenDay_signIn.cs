using System;
using System.Collections.Generic;

namespace HttpProto;

[Serializable]
public class Proto_SignSevenDay_signIn : Proto_Base
{
	private delegate void delegateCreateForm(List<int> days);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/sign/in/new" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_SignSevenDay_signIn()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> days)
	{
		AddValue("list", Parser.GetJsonStringOfList(days));
	}
}
