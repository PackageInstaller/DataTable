using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class HomeDormRoleDailyTopicComponent : AzurUnitComponent
{
	private WorldUnit m_worldUnit;

	private EntityHandle m_worldEntity;

	private int m_roleId;

	protected override void OnCreate()
	{
		m_worldUnit = m_Target as WorldUnit;
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitEntityChange);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitEntityChange);
	}

	public void Populate(int roleId)
	{
		m_roleId = roleId;
	}

	private void OnWorldUnitEntityChange(EWorldObjectEvent id, VarList varList)
	{
		if (id == EWorldObjectEvent.WorldUnitGameObjectChange && varList.GetUlong(0) == m_worldUnit.id)
		{
			m_worldEntity = m_worldUnit.GetInstance<WorldEntity>()?.BindHandle;
			m_worldEntity?.entity.AddSystem(ClassManager.Get<HudSystem>());
		}
	}
}
