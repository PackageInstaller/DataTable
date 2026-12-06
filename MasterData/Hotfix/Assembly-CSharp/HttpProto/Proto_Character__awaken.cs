using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Character__awaken : Proto_Base
{
	private delegate void delegateCreateForm(int in_charId);

	public Proto_Character__awaken_DATA DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/update/awaken" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Character__awaken()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_charId)
	{
		_form = new WWWForm();
		AddValue("charaId", in_charId.ToString());
	}
}
