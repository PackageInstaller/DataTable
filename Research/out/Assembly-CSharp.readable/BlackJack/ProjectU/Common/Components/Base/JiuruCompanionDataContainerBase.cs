using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JiuruCompanionDataContainerBase : IJiuruCompanionDataContainerBase
{
	private JiuruCompanionDataSectionBase _0024tSb;

	public virtual void _0024SFD(JiuruCompanionDataSectionBase p1)
	{
		_0024tSb = p1;
	}

	public int _0024KCE()
	{
		return _0024tSb.m_lastDifficultyLevel;
	}

	public bool _0024lCE(int p1)
	{
		return _0024tSb.m_finishedGrades.Contains(p1);
	}

	public bool _0024LCE(int p1)
	{
		return _0024tSb.m_usedEnterInfos.ContainsKey(p1);
	}

	public void _0024mCE(int p1, int p2, int p3, List<int> p4)
	{
		_0024tSb.m_lastDifficultyLevel = p2;
		_0024tSb.m_finishedGrades.Add(p3);
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = new JiuruCompanionEnterInfo
		{
			EnterType = p1,
			Grade = p3,
			DifficultyLevel = p2
		};
		if (!_0024tSb.m_usedEnterInfos.ContainsKey(p1))
		{
			_0024tSb.m_usedEnterInfos.Add(p1, jiuruCompanionEnterInfo);
		}
		if (p4 != null)
		{
			foreach (int item in p4)
			{
				_0024tSb.m_rewardedDifficulties.Add(item);
			}
		}
		if (!_0024tSb.m_passedEnterInfos.TryGetValue(p1, out var value) || JiuruCompanionEnterInfo._0024oJb(value, jiuruCompanionEnterInfo))
		{
			_0024tSb.m_passedEnterInfos.set_Item(p1, jiuruCompanionEnterInfo);
		}
		_0024tSb._0024wHd();
	}

	public JiuruCompanionEnterInfo _0024MCE(int p1)
	{
		_0024tSb.m_passedEnterInfos.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024nCE()
	{
		_0024tSb._0024Uwc();
	}

	public void _0024NCE()
	{
		_0024tSb._0024vwc();
	}
}
