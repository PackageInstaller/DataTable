using System;
using GameLogic.GameModules.MessageModule;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class ProtoData_Message_update : Proto_Base
{
	private delegate void delegateCreateForm(int id, ProtoData_Message_step step);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/sms/update/step" + SessionVarify.Get(), in_strArgs);
	}

	public ProtoData_Message_update()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id, ProtoData_Message_step step)
	{
		_form = new WWWForm();
		AddValue("id", id);
		AddValue("value", Parser.GetJsonStringOfMessageStep(step));
	}
}
