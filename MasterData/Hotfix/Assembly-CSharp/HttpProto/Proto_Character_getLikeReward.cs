using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Character_getLikeReward : Proto_Base
{
	private delegate void delegateCreateForm(int charaId, List<int> likeList);

	public ProtoData_likeReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/get/like/gift" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Character_getLikeReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int charaId, List<int> likeList)
	{
		_form = new WWWForm();
		AddValue("charaId", charaId);
		AddValue("levelList", Parser.GetJsonStringOfList(likeList));
	}
}
