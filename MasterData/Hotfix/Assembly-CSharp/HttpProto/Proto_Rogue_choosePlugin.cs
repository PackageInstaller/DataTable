using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_choosePlugin : Proto_Base
{
	private delegate void delegateCreateForm(int in_choice);

	public ProtoData_Rogue_choosePlugin DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/choose/plugin" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Rogue_choosePlugin()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_choice)
	{
		_form = new WWWForm();
		AddValue("choice", in_choice.ToString());
	}
}
