using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleEventTrigger
{
	public readonly ConfigDataBattleEventTriggerInfo m_triggerInfo;

	private BattleEventTriggerStatus _0024nV;

	private int _0024NV;

	private HashSet<int> _0024oV;

	public BattleEventTrigger(ConfigDataBattleEventTriggerInfo p1)
	{
		m_triggerInfo = p1;
	}

	public BattleEventTriggerStatus _0024WYA()
	{
		return _0024nV;
	}

	public int _0024xYA()
	{
		return m_triggerInfo.ID;
	}

	public BattleEventTriggerType _0024XYA()
	{
		return m_triggerInfo.TriggerType;
	}

	public void _0024yYA()
	{
		_0024nV = BattleEventTriggerStatus.Success;
	}

	public bool _0024YYA(int p1, bool p2, int p3)
	{
		if (!p2)
		{
			if (_0024oV == null)
			{
				_0024oV = new HashSet<int>();
			}
			if (!_0024oV.Add(p1))
			{
				return false;
			}
		}
		_0024NV++;
		return _0024NV >= p3;
	}

	public void _0024zYA()
	{
		_0024nV = BattleEventTriggerStatus.Fail;
	}

	public void _0024ZYA(BattleEventTriggerStatus p1)
	{
		_0024nV = p1;
	}

	public virtual ConfigDataSceneActionGroup _0024tFd(Dictionary<int, bool> p1, IBattleCompBasicCtx p2)
	{
		if (m_triggerInfo.TriggerSceneActionGroupList.Count == 0)
		{
			return null;
		}
		if (m_triggerInfo.TriggerSceneActionGroupList.Count == 1)
		{
			if (p1.ContainsKey(m_triggerInfo.TriggerSceneActionGroupList.get_Item(0).ConfigSceneActionGroup.ID))
			{
				return null;
			}
			return m_triggerInfo.TriggerSceneActionGroupList.get_Item(0);
		}
		int num = SelectByWeight._0024uf((int num2) =>
		{
			ConfigDataSceneActionGroup configDataSceneActionGroup = ((m_triggerInfo.TriggerSceneActionGroupList.Count > num2) ? null : m_triggerInfo.TriggerSceneActionGroupList.get_Item(num2));
			if (configDataSceneActionGroup == null)
			{
				return -1;
			}
			return (!p1.ContainsKey(configDataSceneActionGroup.ConfigSceneActionGroup.ID)) ? configDataSceneActionGroup.Weight : 0;
		}, (int p3) => p2._0024aEC(p3));
		if (num < 0 || num >= m_triggerInfo.TriggerSceneActionGroupList.Count)
		{
			return null;
		}
		return m_triggerInfo.TriggerSceneActionGroupList.get_Item(num);
	}
}
