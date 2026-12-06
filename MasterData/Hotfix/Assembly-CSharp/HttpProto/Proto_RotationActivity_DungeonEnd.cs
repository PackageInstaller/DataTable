using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_RotationActivity_DungeonEnd : Proto_Base
{
	private delegate void delegateCreateForm(int activity_id, List<int> scoreList);

	public int[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/rotation/end" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_RotationActivity_DungeonEnd()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int rotationId, List<int> scoreList)
	{
		_form = new WWWForm();
		AddValue("rdId", rotationId);
		AddValue("scoreList", Parser.GetJsonStringOfList(scoreList));
	}
}
