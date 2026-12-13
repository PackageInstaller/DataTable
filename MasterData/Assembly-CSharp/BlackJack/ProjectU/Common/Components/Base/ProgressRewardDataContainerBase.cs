using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ProgressRewardDataContainerBase : IProgressRewardDataContainerBase
{
	private ProgressRewardDataSectionBase _0024dPb;

	public virtual void _0024WZd(ProgressRewardDataSectionBase _1)
	{
		_0024dPb = _1;
	}

	public List<int> _0024VXe(int _1)
	{
		if (!_0024dPb.m_progressRewardInfos.TryGetValue(_1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value.ReceivedProgressList;
	}

	public void _0024wXe(int _1, int _1)
	{
		if (!_0024dPb.m_progressRewardInfos.TryGetValue(_1, out var value))
		{
			value = new ProgressRewardInfo();
			value.Id = _1;
			_0024dPb.m_progressRewardInfos.Add(_1, value);
		}
		if (!value.ReceivedProgressList.Contains(_1))
		{
			value.ReceivedProgressList.Add(_1);
			_0024dPb._0024scd();
		}
	}

	public Dictionary<int, ProgressRewardInfo> _0024WXe()
	{
		return _0024dPb.m_progressRewardInfos;
	}

	public void _0024xXe(int _1)
	{
		_0024dPb.m_progressRewardInfos.Remove(_1);
		_0024dPb._0024scd();
	}
}
