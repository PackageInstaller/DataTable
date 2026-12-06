using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_chooseSupply : Proto_Base
{
	private delegate void delegateCreateForm(int in_choice);

	public ProtoData_Rogue_chooseSupply DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/choose/supply" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Rogue_chooseSupply()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_choice)
	{
		_form = new WWWForm();
		AddValue("choice", in_choice.ToString());
	}
}
