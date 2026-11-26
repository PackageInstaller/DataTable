using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class EcologyManager : BasePlay, IEcologyManager
{
	private Dictionary<EcologyActionType, IEcologyAction> m_actionToType = new Dictionary<EcologyActionType, IEcologyAction>();

	private static int m_rid;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private int GetRid()
	{
		return ++m_rid;
	}

	public bool StartEcology(IEcologyData data, out int ecologyId)
	{
		ecologyId = 0;
		if (!m_actionToType.TryGetValue(data.GetEcologyActionType(), out var value))
		{
			value = CreateActionByType(data);
			m_actionToType.Add(data.GetEcologyActionType(), value);
		}
		ecologyId = GetRid();
		data.SetEcologyId(ecologyId);
		value.StartGroupAction(data);
		return true;
	}

	public bool StopEcology(EcologyActionType type, int ecologyId)
	{
		if (!m_actionToType.TryGetValue(type, out var value))
		{
			return false;
		}
		return value.StopGroupAction(ecologyId);
	}

	private IEcologyAction CreateActionByType(IEcologyData data)
	{
		switch (data.GetEcologyActionType())
		{
		case EcologyActionType.GroupMove:
		{
			EcologyGroupMoveAction ecologyGroupMoveAction = new EcologyGroupMoveAction();
			ecologyGroupMoveAction.Init();
			return ecologyGroupMoveAction;
		}
		case EcologyActionType.NpcGroupAction:
		{
			NpcGroupPerformAction npcGroupPerformAction = new NpcGroupPerformAction();
			npcGroupPerformAction.Init();
			return npcGroupPerformAction;
		}
		case EcologyActionType.RangeFilterAction:
		{
			RangeFilterAction rangeFilterAction = new RangeFilterAction();
			rangeFilterAction.Init();
			return rangeFilterAction;
		}
		case EcologyActionType.NpcGroupMove:
		{
			EcologyNpcGroupMoveSubManager ecologyNpcGroupMoveSubManager = new EcologyNpcGroupMoveSubManager();
			ecologyNpcGroupMoveSubManager.Init();
			return ecologyNpcGroupMoveSubManager;
		}
		default:
			return null;
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			return;
		}
		foreach (KeyValuePair<EcologyActionType, IEcologyAction> item in m_actionToType)
		{
			item.Value.Update(deltaTime);
		}
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		m_actionToType.Clear();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		foreach (KeyValuePair<EcologyActionType, IEcologyAction> item in m_actionToType)
		{
			item.Value.Dispose();
		}
		m_actionToType.Clear();
	}

	private bool NpcGroupMove_TryGetSubManager(out EcologyNpcGroupMoveSubManager subManager)
	{
		subManager = null;
		if (m_actionToType.TryGetValue(EcologyActionType.NpcGroupMove, out var value) && value is EcologyNpcGroupMoveSubManager ecologyNpcGroupMoveSubManager)
		{
			subManager = ecologyNpcGroupMoveSubManager;
			return true;
		}
		return false;
	}

	public bool NpcGroupMove_IsStarted(int npcGroupId)
	{
		if (!NpcGroupMove_TryGetSubManager(out var subManager))
		{
			return false;
		}
		return subManager.IsGroupActionStarted(npcGroupId);
	}

	public bool NpcGroupMove_Join(int npcGroupId, int worldMapId, IReadOnlyList<NpcGroupMovePerformData> performData, NpcGroupMoveJoinedOnOnceFinish tOnceFinishCallback = null)
	{
		if (!NpcGroupMove_TryGetSubManager(out var subManager))
		{
			return false;
		}
		return subManager.JoinGroupAction(npcGroupId, worldMapId, performData, tOnceFinishCallback);
	}

	public bool NpcGroupMove_Leave(int npcGroupId, int worldMapId, NpcGroupMoveJoinedOnOnceFinish tOnceFinishCallback = null)
	{
		if (!NpcGroupMove_TryGetSubManager(out var subManager))
		{
			return false;
		}
		return subManager.LeaveGroupAction(npcGroupId, worldMapId, tOnceFinishCallback);
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("EcologyManager.OnUpdate", Macro.EWorldDegradeSlot.EcologyManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
