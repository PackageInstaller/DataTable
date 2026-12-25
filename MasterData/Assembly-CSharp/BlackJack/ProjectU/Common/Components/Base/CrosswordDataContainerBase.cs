using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CrosswordDataContainerBase : ICrosswordDataContainerBase
{
	private CrosswordDataSectionBase _0024Ssb;

	public virtual void _0024FFD(CrosswordDataSectionBase p1)
	{
		_0024Ssb = p1;
	}

	public void _0024JXe(IEnumerable<int> p1)
	{
		_0024Ssb.m_answerIds.Clear();
		foreach (int item in p1)
		{
			_0024Ssb.m_answerIds.Add(item);
		}
		_0024Ssb._0024wHd();
	}

	public IEnumerable<int> _0024kXe()
	{
		return _0024Ssb.m_answerIds;
	}

	public int _0024KXe()
	{
		return _0024Ssb.m_answerBestCount;
	}

	public void _0024lXe(int p1)
	{
		_0024Ssb.m_answerBestCount = p1;
		_0024Ssb._0024wHd();
	}

	public void _0024LXe(int p1)
	{
		if (!_0024Ssb.m_completedLevelIds.Contains(p1))
		{
			_0024Ssb.m_completedLevelIds.Add(p1);
			_0024Ssb._0024wHd();
		}
	}

	public IEnumerable<int> _0024mXe()
	{
		return _0024Ssb.m_completedLevelIds;
	}

	public void _0024MXe()
	{
		_0024Ssb.ClearInitedData();
		_0024Ssb._0024wHd();
	}
}
