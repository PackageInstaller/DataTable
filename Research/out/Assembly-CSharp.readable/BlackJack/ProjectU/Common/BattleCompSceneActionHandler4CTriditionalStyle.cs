using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompSceneActionHandler4CTriditionalStyle(IBattleCompOwner p1) : BattleCompSceneActionHandler(p1)
{
	private readonly List<ExploreLevelUpEvent> _0024rU = new List<ExploreLevelUpEvent>();

	private IBattleCompChoose _0024RU;

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024RU = m_owner._0024aed();
		if (m_compSelectBuf == null)
		{
			return false;
		}
		return true;
	}

	public override bool _0024VBd()
	{
		if (base._0024VBd())
		{
			return true;
		}
		return _0024rU.Count > 0;
	}

	public override bool _0024wBd()
	{
		if (m_isBlock)
		{
			return true;
		}
		if (_0024rU.Count > 0)
		{
			ExploreLevelUpEvent levelUpEvent = _0024rU.get_Item(0);
			_0024rU.RemoveAt(0);
			if (m_compSelectBuf._0024RHd(levelUpEvent))
			{
				m_compProcessQueue._0024obb(levelUpEvent.m_level, levelUpEvent.m_isLevelUp, levelUpEvent.m_bufList);
				m_compProcessQueue._0024REC();
				m_isBlock = true;
				_0024RU._0024IGd((int p1, int p2) =>
				{
					_0024PsA(p2, ChooseType.CTriditionalStyle_Buf);
					_0024OuA(levelUpEvent, p2);
					m_isBlock = false;
					return true;
				});
				_0024qsA();
				return true;
			}
		}
		return base._0024wBd();
	}

	public void _0024ouA(int p1, bool p2, List<int> p3)
	{
		ExploreLevelUpEvent exploreLevelUpEvent = new ExploreLevelUpEvent
		{
			m_level = p1,
			m_isLevelUp = p2
		};
		exploreLevelUpEvent.m_bufGroupList.AddRange(p3);
		_0024rU.Add(exploreLevelUpEvent);
	}

	private void _0024OuA(ExploreLevelUpEvent p1, int p2)
	{
		DebugUtility._0024VDb("SelectBufIndex, level:{0}, index:{1}, count:{2}", p1.m_level, p2, p1.m_bufList.Count);
		if (p2 < p1.m_bufList.Count)
		{
			int p3 = p1.m_bufList.get_Item(p2);
			m_compSelectBuf._0024QHd(p3);
		}
	}
}
