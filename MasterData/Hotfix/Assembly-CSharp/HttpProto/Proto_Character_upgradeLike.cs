using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Character_upgradeLike : Proto_Base
{
	private delegate void delegateCreateForm(int charaId, List<VecLongInt> items);

	public ProtoData_characterLikeData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/update/like/level" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Character_upgradeLike()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int charaId, List<VecLongInt> items)
	{
		_form = new WWWForm();
		AddValue("charaId", charaId);
		AddValue("itemList", Parser.GetJsonStringOfCharacterLvUpgrade(items));
	}
}
