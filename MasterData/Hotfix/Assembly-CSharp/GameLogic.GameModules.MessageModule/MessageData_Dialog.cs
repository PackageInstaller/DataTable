using System;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.MessageModule;

[Serializable]
public class MessageData_Dialog : MessageData
{
	public int self;

	public string name;

	public string portrait;

	public string context;

	public string pic;

	public string emo;

	public MessageData_Gift gift;

	public bool ShowAnim { get; set; }

	public override void Excute()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshDialogData>()?.Invoke(this, ShowAnim);
	}
}
