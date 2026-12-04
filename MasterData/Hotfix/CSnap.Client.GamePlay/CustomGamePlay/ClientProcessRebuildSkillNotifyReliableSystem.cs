using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class ClientProcessRebuildSkillNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<S2CRebuildSkillNotify>
{
	protected override bool ProcessSingleReliableMsg(S2CRebuildSkillNotify notify)
	{
		World world = GetWorld();
		PropertyUtils.RebuildPropertyByForceRepInfo(world, notify.PropertyForceRepInfos);
		PassiveSkillUtils.RebuildPassiveSkillByForceRepInfo(world, notify.SkillForceRepInfos);
		BuffUtils.RebuildBuffByForceRepInfo(world, notify.BuffForceRepInfos);
		AbilityUtils.RebuildAbilityByForceRepInfo(world, notify.AbilityForceRepInfos);
		LockOnUtils.RebuildLockOnByForceRepInfo(world, notify.LockOnForceRepInfos);
		PropertyUtils.AfterRebuildPropertyByForceRepInfo(world);
		world.GetService<IMessageSystem>("MessageService").DoBroadCast(9015u);
		return true;
	}
}
