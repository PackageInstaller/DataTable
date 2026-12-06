using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Message_finishLike : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_Message_PostLikeResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/sms/like/post" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Message_finishLike()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id);
	}
}
