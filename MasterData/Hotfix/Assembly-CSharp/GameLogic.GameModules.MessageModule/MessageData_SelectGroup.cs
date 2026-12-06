using System;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.MessageModule;

[Serializable]
public class MessageData_SelectGroup : MessageData
{
	public MessageData_Select[] context;

	public MessageData_Select[] emo;

	public override void Excute()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshSelectData>()?.Invoke(this, init: false);
	}
}
