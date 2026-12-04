using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导发送BD", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_AddBD : Flow_Guide_Action_UIBase
{
	public override void Invoke()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			LogError("world is null");
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity != null)
		{
			Entity entity2 = PawnUtil.LocalRoleEntity(world);
			if (entity2 != null && ReliableMsgManager.Alloc(ReliableEventIndex<SimulateRequestBDReliableMsg>.Index) is SimulateRequestBDReliableMsg simulateRequestBDReliableMsg)
			{
				Log($"[BD]:{entity2.ID}  Send ProcessEntityAboutBD at {simulateRequestBDReliableMsg.RequestFrame} On SimulateRequestBDReliableMsg");
				simulateRequestBDReliableMsg.RequestFrame = world.CommandFrame;
				simulateRequestBDReliableMsg.Exp = 1;
				simulateRequestBDReliableMsg.PlayerEntityId = entity.ID;
				simulateRequestBDReliableMsg.RoleEntityId = entity2.ID;
				ReliableEventUtil.ClientSendReliableEvent(world, simulateRequestBDReliableMsg);
			}
		}
	}
}
