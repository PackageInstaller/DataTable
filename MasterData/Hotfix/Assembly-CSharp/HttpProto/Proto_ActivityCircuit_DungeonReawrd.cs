using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ActivityCircuit_DungeonReawrd : Proto_Base
{
	private delegate void delegateCreateForm(int dungeonId);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/circuit/reward/dungeon" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ActivityCircuit_DungeonReawrd()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int dungeonId)
	{
		_form = new WWWForm();
		AddValue("dunId", dungeonId);
	}
}
