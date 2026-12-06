using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_characterLvUp : Proto_Base
{
	private delegate void delegateCreateForm(int in_charId, List<VecLongInt> in_itemList);

	public Proto_characterLvUp_DATA DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/update/level" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_characterLvUp()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_charId, List<VecLongInt> in_itemList)
	{
		_form = new WWWForm();
		AddValue("charaId", in_charId.ToString());
		AddValue("itemList", Parser.GetJsonStringOfCharacterLvUpgrade(in_itemList));
	}
}
