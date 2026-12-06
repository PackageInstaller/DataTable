using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_pvp_report : Proto_Base
{
	private delegate void delegateCreateForm(int sceneID, int targetID, int type);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/pvp/reportCheating" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_pvp_report()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int sceneID, int targetID, int type)
	{
		_form = new WWWForm();
		AddValue("sceneID", sceneID.ToString());
		AddValue("targetID", targetID.ToString());
		AddValue("type", type.ToString());
	}
}
