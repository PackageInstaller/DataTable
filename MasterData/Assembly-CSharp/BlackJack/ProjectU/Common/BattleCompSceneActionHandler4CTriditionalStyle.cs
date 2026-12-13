using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompSceneActionHandler4CTriditionalStyle(IBattleCompOwner _1) : BattleCompSceneActionHandler(_1)
{
	private readonly List<ExploreLevelUpEvent> _0024FU = new List<ExploreLevelUpEvent>();

	private IBattleCompChoose _0024gU;

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024gU = m_owner._0024yCd();
		if (m_compSelectBuf == null)
		{
			return false;
		}
		return true;
	}

	public override bool _0024UAd()
	{
		if (base._0024UAd())
		{
			return true;
		}
		return _0024FU.Count > 0;
	}

	public override bool _0024vAd()
	{
		if (m_isBlock)
		{
			return true;
		}
		if (_0024FU.Count > 0)
		{
			ExploreLevelUpEvent levelUpEvent = _0024FU.get_Item(0);
			_0024FU.RemoveAt(0);
			if (m_compSelectBuf._0024PGd(levelUpEvent))
			{
				m_compProcessQueue._0024jAb(levelUpEvent.m_level, levelUpEvent.m_isLevelUp, levelUpEvent.m_bufList);
				m_compProcessQueue._0024WDC();
				m_isBlock = true;
				_0024gU._0024GFd((int num2, int num) =>
				{
					_0024wRA(num, ChooseType.CTriditionalStyle_Buf);
					_0024UTA(levelUpEvent, num);
					m_isBlock = false;
					return true;
				});
				_0024WRA();
				return true;
			}
		}
		return base._0024vAd();
	}

	public void _0024uTA(int _1, bool _1, List<int> _1)
	{
		ExploreLevelUpEvent exploreLevelUpEvent = new ExploreLevelUpEvent
		{
			m_level = _1,
			m_isLevelUp = _1
		};
		exploreLevelUpEvent.m_bufGroupList.AddRange(_1);
		_0024FU.Add(exploreLevelUpEvent);
	}

	private void _0024UTA(ExploreLevelUpEvent _1, int _1)
	{
		DebugUtility._0024qdb("SelectBufIndex, level:{0}, index:{1}, count:{2}", _1.m_level, _1, _1.m_bufList.Count);
		if (_1 < _1.m_bufList.Count)
		{
			int num = _1.m_bufList.get_Item(_1);
			m_compSelectBuf._0024OGd(num);
		}
	}
}
