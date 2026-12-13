using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompSceneActionHandler4CTriditionalStyle(IBattleCompOwner _1) : BattleCompSceneActionHandler(_1)
{
	private readonly List<ExploreLevelUpEvent> _0024cU = new List<ExploreLevelUpEvent>();

	private IBattleCompChoose _0024CU;

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024CU = m_owner._0024wyC();
		if (m_compSelectBuf == null)
		{
			return false;
		}
		return true;
	}

	public override bool _0024SwC()
	{
		if (base._0024SwC())
		{
			return true;
		}
		return _0024cU.Count > 0;
	}

	public override bool _0024twC()
	{
		if (m_isBlock)
		{
			return true;
		}
		if (_0024cU.Count > 0)
		{
			ExploreLevelUpEvent levelUpEvent = _0024cU.get_Item(0);
			_0024cU.RemoveAt(0);
			if (m_compSelectBuf._0024Ncd(levelUpEvent))
			{
				m_compProcessQueue._0024HAb(levelUpEvent.m_level, levelUpEvent.m_isLevelUp, levelUpEvent.m_bufList);
				m_compProcessQueue._0024AZc();
				m_isBlock = true;
				_0024CU._0024Ebd((int num2, int num) =>
				{
					_0024uRA(num, ChooseType.CTriditionalStyle_Buf);
					_0024tTA(levelUpEvent, num);
					m_isBlock = false;
					return true;
				});
				_0024URA();
				return true;
			}
		}
		return base._0024twC();
	}

	public void _0024STA(int _1, bool _1, List<int> _1)
	{
		ExploreLevelUpEvent exploreLevelUpEvent = new ExploreLevelUpEvent
		{
			m_level = _1,
			m_isLevelUp = _1
		};
		exploreLevelUpEvent.m_bufGroupList.AddRange(_1);
		_0024cU.Add(exploreLevelUpEvent);
	}

	private void _0024tTA(ExploreLevelUpEvent _1, int _1)
	{
		DebugUtility._0024Odb("SelectBufIndex, level:{0}, index:{1}, count:{2}", _1.m_level, _1, _1.m_bufList.Count);
		if (_1 < _1.m_bufList.Count)
		{
			int num = _1.m_bufList.get_Item(_1);
			m_compSelectBuf._0024Mcd(num);
		}
	}
}
