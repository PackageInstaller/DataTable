using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Tower__dungeonSettle : Proto_Base
{
	private delegate void delegateCreateForm(int dungeonId);

	public ProtoData_Tower__dungeonSettle DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/tower/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Tower__dungeonSettle()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int dungeonId)
	{
		_form = new WWWForm();
		AddValue("dungeonId", dungeonId);
	}
}
