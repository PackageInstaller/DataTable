using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_BountyEvent_DungeonResult : Proto_Base
{
	private delegate void delegateCreateForm(int pos, int star);

	public ProtoData_BountyEvent_DungeonResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/wanted/post" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_BountyEvent_DungeonResult()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int pos, int star)
	{
		_form = new WWWForm();
		AddValue("pos", pos.ToString());
		AddValue("star", star.ToString());
	}
}
