using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ProgressRewardDataContainerBase : IProgressRewardDataContainerBase
{
	private ProgressRewardDataSectionBase _0024Zsb;

	public virtual void _0024uED(ProgressRewardDataSectionBase _1)
	{
		_0024Zsb = _1;
	}

	public List<int> _0024eEE(int _1)
	{
		if (!_0024Zsb.m_progressRewardInfos.TryGetValue(_1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value.ReceivedProgressList;
	}

	public void _0024EEE(int _1, int _1)
	{
		if (!_0024Zsb.m_progressRewardInfos.TryGetValue(_1, out var value))
		{
			value = new ProgressRewardInfo();
			value.Id = _1;
			_0024Zsb.m_progressRewardInfos.Add(_1, value);
		}
		if (!value.ReceivedProgressList.Contains(_1))
		{
			value.ReceivedProgressList.Add(_1);
			_0024Zsb._0024uGd();
		}
	}

	public Dictionary<int, ProgressRewardInfo> _0024fEE()
	{
		return _0024Zsb.m_progressRewardInfos;
	}

	public void _0024FEE(int _1)
	{
		_0024Zsb.m_progressRewardInfos.Remove(_1);
		_0024Zsb._0024uGd();
	}
}
