using System;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.MessageModule;

[Serializable]
public class MessageData_System : MessageData
{
	public string context;

	public int end;

	public override void Excute()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshSystemData>()?.Invoke(this);
	}
}
