using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_scoreReward : Proto_Base
{
	private delegate void delegateCreateForm(int[] ids);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/reward/score" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Rogue_scoreReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int[] ids)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfCharacterArray(ids));
	}
}
