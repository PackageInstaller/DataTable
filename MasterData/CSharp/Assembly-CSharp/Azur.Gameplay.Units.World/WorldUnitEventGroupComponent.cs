using Azur.Gameplay.Log;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class WorldUnitEventGroupComponent : AzurUnitComponent
{
	private WorldUnitVirtualStateComponent m_WorldUnitVirtualStateComp;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_WorldUnitVirtualStateComp = null;
	}

	public void TriggerEvent(EWorldUnitGroupEventType eventType, string eventData)
	{
		EventDispatchDataBase eventDispatchDataBase = EventDispatchDataBase.Create(eventType);
		if (eventDispatchDataBase == null)
		{
			MJLog.LogError("[WorldUnitEventGroupComponent] 触发事件失败, 尚未支持的: {0}", eventType, ELogModule.WorldUnitGroup);
			return;
		}
		eventDispatchDataBase.FromEventData(eventData);
		if (eventType == EWorldUnitGroupEventType.ModifyVirtualStateEvent)
		{
			TriggerStateModifyEvent(eventDispatchDataBase);
		}
	}

	private void TriggerStateModifyEvent(EventDispatchDataBase data)
	{
		if (data is ModifyVirtualStateEventData modifyVirtualStateEventData)
		{
			if (m_WorldUnitVirtualStateComp == null)
			{
				m_WorldUnitVirtualStateComp = m_Target.GetComponent<WorldUnitVirtualStateComponent>();
			}
			if (m_WorldUnitVirtualStateComp != null)
			{
				m_WorldUnitVirtualStateComp.SetVirtualState(modifyVirtualStateEventData.stateName, forcePlay: true, modifyVirtualStateEventData.controllerName);
			}
		}
	}
}
