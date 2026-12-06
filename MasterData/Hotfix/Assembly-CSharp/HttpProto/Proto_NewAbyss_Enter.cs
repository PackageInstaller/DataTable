using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_Enter : Proto_Base
{
	private delegate void delegateCreateForm(int[] charaList);

	public ProtoData_NewAbyss_EnterResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/enter/{0}" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_NewAbyss_Enter()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int[] charaList)
	{
		_form = new WWWForm();
		AddValue("charaList", Parser.GetJsonStringOfCharacterArray(charaList));
	}
}
