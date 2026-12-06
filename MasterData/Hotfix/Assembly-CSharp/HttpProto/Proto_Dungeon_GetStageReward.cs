using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_GetStageReward : Proto_Base
{
	private delegate void delegateCreateForm(int chapterId, int[] stageIndexs);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/reward/chapter" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dungeon_GetStageReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int chapterId, int[] stageIndexs)
	{
		_form = new WWWForm();
		AddValue("id", chapterId);
		AddValue("list", Parser.GetJsonStringOfCharacterArray(stageIndexs));
	}
}
