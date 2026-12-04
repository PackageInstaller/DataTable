using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessGuideNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<GuideNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(GuideNotifyReliable notify)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return true;
		}
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent == null)
		{
			return true;
		}
		uint localRoleEntityId = singletonComponent.LocalRoleEntityId;
		if (notify.PlayerId == 0)
		{
			if (notify.TeamGroupId == ETeam.NoTeam || notify.TeamGroupId == (ETeam)TeamUtils.GetTeamGroupId(world, localRoleEntityId))
			{
				Signals.Get<FlowGuideDSTriggerSignal>().Dispatch(notify.GuideId, notify.GuideStepId);
			}
		}
		else
		{
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			if (entity == null)
			{
				return true;
			}
			PlayerIdComponent component = entity.GetComponent<PlayerIdComponent>();
			if (notify.PlayerId != 0 && component.PlayerId == notify.PlayerId)
			{
				Signals.Get<FlowGuideDSTriggerSignal>().Dispatch(notify.GuideId, notify.GuideStepId);
			}
		}
		return true;
	}
}
