using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class KibossRangeCheckAction : WorldInteractActionBase
{
	private bool m_AffectedByCD;

	private float m_CdInSeconds;

	private float m_LastTriggerTime = -1f;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_CdInSeconds = ((interact.Data != null) ? ((float)interact.Data.Config.interactCD * 0.001f) : 0f);
		m_AffectedByCD = m_CdInSeconds > 0f;
		m_LastTriggerTime = -1f;
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null && (!(worldEntity is MonsterEntity) || !EntityManager.IsEntityDead(worldEntity.data.entityId)))
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKibossEnterRange, VarList.Get() < worldEntity.data.entityId);
				if ((!m_AffectedByCD || !(m_LastTriggerTime > 0f) || !(TimeManager.globalTime - m_LastTriggerTime < m_CdInSeconds)) && Data.Config.interactSE != null)
				{
					m_LastTriggerTime = TimeManager.globalTime;
					AudioManager.Play(Data.Config.interactSE);
				}
			}
			break;
		}
		case WorldInteractActionInvoker.InteractReason.Leave:
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKibossExitRange);
			break;
		}
	}
}
