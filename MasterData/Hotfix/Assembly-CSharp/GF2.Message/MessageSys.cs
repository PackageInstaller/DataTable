using CommonFrameWork;

namespace GF2.Message;

public class MessageSys : MessageSystemEx
{
	public override void ClearSysData()
	{
		base.ClearSysData();
		Singleton<MessageSystemEx>.Instance.RemoveAllListener();
	}
}
