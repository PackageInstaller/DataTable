using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_respawnInfo : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_Dungeon_respawnInfo RESPAWN_DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/get_respawan" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dungeon_respawnInfo()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
