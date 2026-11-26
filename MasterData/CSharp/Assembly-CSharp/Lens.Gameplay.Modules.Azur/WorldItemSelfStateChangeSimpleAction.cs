using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Units.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemSelfStateChangeSimpleAction : WorldItemSimpleActionBase<WorldItemSelfStateChangeSimpleActionConfig>
{
	[SerializeField]
	private WorldItemVirtualStatesController m_VirtualStatesController;

	private ulong m_CachedWorldUnitId;

	private string m_CachedStateName;

	private OnTimer m_ActuallyChangeStateTimer;

	protected override void OnExecute(WorldItemSelfStateChangeSimpleActionConfig config)
	{
		if (!m_VirtualStatesController)
		{
			return;
		}
		WorldItemDataAggregate component = GetComponent<WorldItemDataAggregate>();
		if ((bool)component)
		{
			m_CachedWorldUnitId = component.WorldUnitId;
			m_CachedStateName = config.stateName;
			if (m_ActuallyChangeStateTimer == null)
			{
				m_ActuallyChangeStateTimer = ActuallyChangeState;
			}
			AzurWorld.Instance.worldTimer.Once(m_ActuallyChangeStateTimer, float.Epsilon);
		}
	}

	private void ActuallyChangeState(float dt)
	{
		if (m_CachedWorldUnitId != 0L)
		{
			AzurWorld.worldUnitMgr.GetWorldUnit(m_CachedWorldUnitId)?.GetComponent<WorldUnitVirtualStateComponent>()?.SetVirtualState(m_CachedStateName);
		}
	}
}
