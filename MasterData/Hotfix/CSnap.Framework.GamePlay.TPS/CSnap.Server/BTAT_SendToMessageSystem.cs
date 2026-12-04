using CSnap.Core;
using CustomGamePlay.MessageService;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("发送消息", 0)]
[Category("实用节点")]
public class BTAT_SendToMessageSystem : BT_ActionTask
{
	[Name("消息", 0)]
	public EAIEvent Event;

	[Name("消息字符串", 0)]
	public BBParameter<string> Message = string.Empty;

	protected override void OnExecute()
	{
		base.OnExecute();
		Context.MessageSystem.DoBroadCast((uint)Event, Context.OwnerEntity.ID, Message.value);
		Context.MessageSystem.DoBroadCast((uint)Event, Context.OwnerEntity.ID, Message.value, false);
		EndAction(success: true);
	}
}
