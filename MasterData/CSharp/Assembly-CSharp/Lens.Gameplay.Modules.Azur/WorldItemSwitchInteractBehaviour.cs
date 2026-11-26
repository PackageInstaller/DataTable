using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemSwitchInteractBehaviour : WorldItemBehaviourBaseV2<WorldItemSwitchInteractState>
{
	private ulong m_WorldUnitId;

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		m_WorldUnitId = dataAggregate.WorldUnitId;
	}

	protected override void OnPlay(WorldItemSwitchInteractState state)
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId);
		if (worldUnit == null)
		{
			m_IsPlaying = false;
			return;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance == null)
		{
			m_IsPlaying = false;
			return;
		}
		EntityHandle bindHandle = instance.BindHandle;
		AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(bindHandle, state.InteractShow, createIfNull: true);
		foreach (int item in state.ToActiveInteract)
		{
			int interactSidWithConfigId = AzurWorld.InteractMgr.GetInteractSidWithConfigId(bindHandle, item);
			AzurWorld.InteractMgr.SetWorldInteractEnabled(interactSidWithConfigId, enabled: true);
		}
		foreach (int item2 in state.ToDeactiveInteract)
		{
			int interactSidWithConfigId2 = AzurWorld.InteractMgr.GetInteractSidWithConfigId(bindHandle, item2);
			AzurWorld.InteractMgr.SetWorldInteractEnabled(interactSidWithConfigId2, enabled: false);
		}
		m_IsPlaying = false;
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (m_WorldUnitId != 0L)
		{
			m_IsPlaying = true;
		}
	}

	protected override void OnStop(string performName)
	{
		m_WorldUnitId = 0uL;
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
	}
}
