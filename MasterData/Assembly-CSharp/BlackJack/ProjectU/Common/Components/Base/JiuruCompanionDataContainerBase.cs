using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JiuruCompanionDataContainerBase : IJiuruCompanionDataContainerBase
{
	private JiuruCompanionDataSectionBase _0024Wsb;

	public virtual void _0024QED(JiuruCompanionDataSectionBase _1)
	{
		_0024Wsb = _1;
	}

	public int _0024VbE()
	{
		return _0024Wsb.m_lastDifficultyLevel;
	}

	public bool _0024wbE(int _1)
	{
		return _0024Wsb.m_finishedGrades.Contains(_1);
	}

	public bool _0024WbE(int _1)
	{
		return _0024Wsb.m_usedEnterInfos.ContainsKey(_1);
	}

	public void _0024xbE(int _1, int _1, int _1, List<int> _1)
	{
		_0024Wsb.m_lastDifficultyLevel = _1;
		_0024Wsb.m_finishedGrades.Add(_1);
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = new JiuruCompanionEnterInfo
		{
			EnterType = _1,
			Grade = _1,
			DifficultyLevel = _1
		};
		if (!_0024Wsb.m_usedEnterInfos.ContainsKey(_1))
		{
			_0024Wsb.m_usedEnterInfos.Add(_1, jiuruCompanionEnterInfo);
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				_0024Wsb.m_rewardedDifficulties.Add(item);
			}
		}
		if (!_0024Wsb.m_passedEnterInfos.TryGetValue(_1, out var value) || JiuruCompanionEnterInfo._0024ijb(value, jiuruCompanionEnterInfo))
		{
			_0024Wsb.m_passedEnterInfos.set_Item(_1, jiuruCompanionEnterInfo);
		}
		_0024Wsb._0024uGd();
	}

	public JiuruCompanionEnterInfo _0024XbE(int _1)
	{
		_0024Wsb.m_passedEnterInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024ybE()
	{
		_0024Wsb._0024Zvc();
	}

	public void _0024YbE()
	{
		_0024Wsb._0024aVc();
	}
}
