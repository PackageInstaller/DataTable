using System;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.MessageModule;

[Serializable]
public class MessageData_Wait : MessageData
{
	public int click;

	public float delay;

	public int think;

	public override void Excute()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshWaitData>()?.Invoke(this);
	}
}
