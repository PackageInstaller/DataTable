using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_GetFinishReward : Proto_Base
{
	private delegate void delegateCreateForm(int chapterId);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/reward/chapter/finish" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dungeon_GetFinishReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int chapterId)
	{
		_form = new WWWForm();
		AddValue("id", chapterId);
	}
}
