using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleEventTrigger
{
	public readonly ConfigDataBattleEventTriggerInfo m_triggerInfo;

	private BattleEventTriggerStatus _0024BV;

	private int _0024Aq;

	private HashSet<int> _0024bq;

	public BattleEventTrigger(ConfigDataBattleEventTriggerInfo _1)
	{
		m_triggerInfo = _1;
	}

	public BattleEventTriggerStatus _0024CYA()
	{
		return _0024BV;
	}

	public int _0024dYA()
	{
		return m_triggerInfo.ID;
	}

	public BattleEventTriggerType _0024DYA()
	{
		return m_triggerInfo.TriggerType;
	}

	public void _0024eYA()
	{
		_0024BV = BattleEventTriggerStatus.Success;
	}

	public bool _0024BOA(int _1, bool _1, int _1)
	{
		if (!_1)
		{
			if (_0024bq == null)
			{
				_0024bq = new HashSet<int>();
			}
			if (!_0024bq.Add(_1))
			{
				return false;
			}
		}
		_0024Aq++;
		return _0024Aq >= _1;
	}

	public void _0024EYA()
	{
		_0024BV = BattleEventTriggerStatus.Fail;
	}

	public void _0024fYA(BattleEventTriggerStatus _1)
	{
		_0024BV = _1;
	}

	public virtual ConfigDataSceneActionGroup _0024rEd(Dictionary<int, bool> _1, IBattleCompBasicCtx _1)
	{
		if (m_triggerInfo.TriggerSceneActionGroupList.Count == 0)
		{
			return null;
		}
		if (m_triggerInfo.TriggerSceneActionGroupList.Count == 1)
		{
			if (_1.ContainsKey(m_triggerInfo.TriggerSceneActionGroupList.get_Item(0).ConfigSceneActionGroup.ID))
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
			return (!_1.ContainsKey(configDataSceneActionGroup.ConfigSceneActionGroup.ID)) ? configDataSceneActionGroup.Weight : 0;
		}, (int num2) => _1._0024fDC(num2));
		if (num < 0 || num >= m_triggerInfo.TriggerSceneActionGroupList.Count)
		{
			return null;
		}
		return m_triggerInfo.TriggerSceneActionGroupList.get_Item(num);
	}
}
