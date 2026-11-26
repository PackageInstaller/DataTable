using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

internal class BattleStateMonitor
{
	private bool m_Initialized;

	private List<bool> m_LastBattleStates = new List<bool>(4);

	private List<int> m_triggeredIndices = new List<int>();

	public bool IsInitialized => m_Initialized;

	public void Initialize(List<EntityHandle> targetList)
	{
		if (m_LastBattleStates.Count != targetList.Count)
		{
			m_LastBattleStates.Clear();
			for (int i = 0; i < targetList.Count; i++)
			{
				m_LastBattleStates.Add(item: false);
			}
		}
		for (int j = 0; j < targetList.Count; j++)
		{
			m_LastBattleStates.set_Item(j, BattleManager.IsInBattle(targetList.get_Item(j)));
		}
		m_Initialized = true;
	}

	public void Reset()
	{
		m_Initialized = false;
		m_LastBattleStates?.Clear();
	}

	public List<int> CheckEdgeTriggers(List<EntityHandle> targetList, EElementTriggerEventType eventType)
	{
		m_triggeredIndices.Clear();
		if (!m_Initialized || m_LastBattleStates.Count != targetList.Count)
		{
			return m_triggeredIndices;
		}
		for (int i = 0; i < targetList.Count; i++)
		{
			bool flag = BattleManager.IsInBattle(targetList.get_Item(i));
			bool flag2 = m_LastBattleStates.get_Item(i);
			bool flag3 = false;
			switch (eventType)
			{
			case EElementTriggerEventType.EnterBattle:
				flag3 = !flag2 & flag;
				break;
			case EElementTriggerEventType.LeaveBattle:
				flag3 = flag2 && !flag;
				break;
			}
			if (flag3)
			{
				m_triggeredIndices.Add(i);
			}
			m_LastBattleStates.set_Item(i, flag);
		}
		return m_triggeredIndices;
	}

	public void SyncLastStates(List<EntityHandle> targetList)
	{
		for (int i = 0; i < targetList.Count && i < m_LastBattleStates.Count; i++)
		{
			m_LastBattleStates.set_Item(i, BattleManager.IsInBattle(targetList.get_Item(i)));
		}
	}

	public bool GetLastState(int index)
	{
		if (index >= 0 && index < m_LastBattleStates.Count)
		{
			return m_LastBattleStates.get_Item(index);
		}
		return false;
	}

	public void SetLastState(int index, bool state)
	{
		if (index >= 0 && index < m_LastBattleStates.Count)
		{
			m_LastBattleStates.set_Item(index, state);
		}
	}
}
