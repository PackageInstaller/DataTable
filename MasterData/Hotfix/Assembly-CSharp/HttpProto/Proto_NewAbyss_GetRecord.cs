using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_GetRecord : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_NewAbyss_StageRecord[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/get/dungeon" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_NewAbyss_GetRecord()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int userId)
	{
		_form = new WWWForm();
		AddValue("id", userId);
	}
}
