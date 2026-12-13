using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JiuruCompanionDataContainerBase : IJiuruCompanionDataContainerBase
{
	private JiuruCompanionDataSectionBase _0024aPb;

	public virtual void _0024tZd(JiuruCompanionDataSectionBase _1)
	{
		_0024aPb = _1;
	}

	public int _0024Bve()
	{
		return _0024aPb.m_lastDifficultyLevel;
	}

	public bool _0024cve(int _1)
	{
		return _0024aPb.m_finishedGrades.Contains(_1);
	}

	public bool _0024Cve(int _1)
	{
		return _0024aPb.m_usedEnterInfos.ContainsKey(_1);
	}

	public void _0024dve(int _1, int _1, int _1, List<int> _1)
	{
		_0024aPb.m_lastDifficultyLevel = _1;
		_0024aPb.m_finishedGrades.Add(_1);
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = new JiuruCompanionEnterInfo
		{
			EnterType = _1,
			Grade = _1,
			DifficultyLevel = _1
		};
		if (!_0024aPb.m_usedEnterInfos.ContainsKey(_1))
		{
			_0024aPb.m_usedEnterInfos.Add(_1, jiuruCompanionEnterInfo);
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				_0024aPb.m_rewardedDifficulties.Add(item);
			}
		}
		if (!_0024aPb.m_passedEnterInfos.TryGetValue(_1, out var value) || JiuruCompanionEnterInfo._0024Fjb(value, jiuruCompanionEnterInfo))
		{
			_0024aPb.m_passedEnterInfos.set_Item(_1, jiuruCompanionEnterInfo);
		}
		_0024aPb._0024scd();
	}

	public JiuruCompanionEnterInfo _0024Dve(int _1)
	{
		_0024aPb.m_passedEnterInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024eve()
	{
		_0024aPb._0024Erc();
	}

	public void _0024Eve()
	{
		_0024aPb._0024frc();
	}
}
