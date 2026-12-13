using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleEventTrigger
{
	public readonly ConfigDataBattleEventTriggerInfo m_triggerInfo;

	private BattleEventTriggerStatus _0024yv;

	private int _0024Yv;

	private HashSet<int> _0024zv;

	public BattleEventTrigger(ConfigDataBattleEventTriggerInfo _1)
	{
		m_triggerInfo = _1;
	}

	public BattleEventTriggerStatus _0024bYA()
	{
		return _0024yv;
	}

	public int _0024BYA()
	{
		return m_triggerInfo.ID;
	}

	public BattleEventTriggerType _0024cYA()
	{
		return m_triggerInfo.TriggerType;
	}

	public void _0024CYA()
	{
		_0024yv = BattleEventTriggerStatus.Success;
	}

	public bool _0024dYA(int _1, bool _1, int _1)
	{
		if (!_1)
		{
			if (_0024zv == null)
			{
				_0024zv = new HashSet<int>();
			}
			if (!_0024zv.Add(_1))
			{
				return false;
			}
		}
		_0024Yv++;
		return _0024Yv >= _1;
	}

	public void _0024DYA()
	{
		_0024yv = BattleEventTriggerStatus.Fail;
	}

	public void _0024eYA(BattleEventTriggerStatus _1)
	{
		_0024yv = _1;
	}

	public virtual ConfigDataSceneActionGroup _0024pad(Dictionary<int, bool> _1, IBattleCompBasicCtx _1)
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
		int num = SelectByWeight._0024Tf((int num2) =>
		{
			ConfigDataSceneActionGroup configDataSceneActionGroup = ((m_triggerInfo.TriggerSceneActionGroupList.Count > num2) ? null : m_triggerInfo.TriggerSceneActionGroupList.get_Item(num2));
			if (configDataSceneActionGroup == null)
			{
				return -1;
			}
			return (!_1.ContainsKey(configDataSceneActionGroup.ConfigSceneActionGroup.ID)) ? configDataSceneActionGroup.Weight : 0;
		}, (int num2) => _1._0024jzc(num2));
		if (num < 0 || num >= m_triggerInfo.TriggerSceneActionGroupList.Count)
		{
			return null;
		}
		return m_triggerInfo.TriggerSceneActionGroupList.get_Item(num);
	}
}
