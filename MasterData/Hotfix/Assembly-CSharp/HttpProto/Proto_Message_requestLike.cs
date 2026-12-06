using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Message_requestLike : Proto_Base
{
	private delegate void delegateCreateForm(int[] listCharacter);

	public int[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/sms/like/make" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Message_requestLike()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int[] listCharacter)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfCharacterArray(listCharacter));
	}
}
