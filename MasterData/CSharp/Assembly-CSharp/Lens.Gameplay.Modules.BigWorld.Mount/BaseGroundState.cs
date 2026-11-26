using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class BaseGroundState : MountState
{
	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		p_MountEntity.GetEntity<MountEntity>()?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstGround);
		RiderCameraTacticsManager.SetFixFollowCameraOffset(p_MountEntity);
		if (!(this is RunState))
		{
			using (HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>())
			{
				heroSetIKWeightTransmitArgs.weight = 1f;
				m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			}
		}
	}

	public override void Leave(long toStateId)
	{
		using HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = 0f;
		m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
		base.Leave(toStateId);
	}
}
