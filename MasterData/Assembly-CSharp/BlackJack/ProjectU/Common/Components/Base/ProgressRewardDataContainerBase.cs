using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ProgressRewardDataContainerBase : IProgressRewardDataContainerBase
{
	private ProgressRewardDataSectionBase _0024wSb;

	public virtual void _0024wFD(ProgressRewardDataSectionBase p1)
	{
		_0024wSb = p1;
	}

	public List<int> _0024UFE(int p1)
	{
		if (!_0024wSb.m_progressRewardInfos.TryGetValue(p1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value.ReceivedProgressList;
	}

	public void _0024vFE(int p1, int p2)
	{
		if (!_0024wSb.m_progressRewardInfos.TryGetValue(p1, out var value))
		{
			value = new ProgressRewardInfo();
			value.Id = p1;
			_0024wSb.m_progressRewardInfos.Add(p1, value);
		}
		if (!value.ReceivedProgressList.Contains(p2))
		{
			value.ReceivedProgressList.Add(p2);
			_0024wSb._0024wHd();
		}
	}

	public Dictionary<int, ProgressRewardInfo> _0024VFE()
	{
		return _0024wSb.m_progressRewardInfos;
	}

	public void _0024wFE(int p1)
	{
		_0024wSb.m_progressRewardInfos.Remove(p1);
		_0024wSb._0024wHd();
	}
}
