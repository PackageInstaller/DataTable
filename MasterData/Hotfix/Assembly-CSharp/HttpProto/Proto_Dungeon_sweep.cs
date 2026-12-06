using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_sweep : Proto_Base
{
	private delegate void delegateCreateForm(int dungeonId, int count);

	public ProtoData_DungeonGeneralResult[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/sweep" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dungeon_sweep()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int dungeonId, int count)
	{
		_form = new WWWForm();
		AddValue("dungeonId", dungeonId);
		AddValue("count", count);
	}
}
