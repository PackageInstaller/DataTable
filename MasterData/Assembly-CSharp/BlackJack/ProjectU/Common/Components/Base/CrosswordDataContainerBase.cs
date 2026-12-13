using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CrosswordDataContainerBase : ICrosswordDataContainerBase
{
	private CrosswordDataSectionBase _0024ZOb;

	public virtual void _0024gZd(CrosswordDataSectionBase _1)
	{
		_0024ZOb = _1;
	}

	public void _0024Aqe(IEnumerable<int> _1)
	{
		_0024ZOb.m_answerIds.Clear();
		foreach (int item in _1)
		{
			_0024ZOb.m_answerIds.Add(item);
		}
		_0024ZOb._0024scd();
	}

	public IEnumerable<int> _0024bqe()
	{
		return _0024ZOb.m_answerIds;
	}

	public int _0024Bqe()
	{
		return _0024ZOb.m_answerBestCount;
	}

	public void _0024cqe(int _1)
	{
		_0024ZOb.m_answerBestCount = _1;
		_0024ZOb._0024scd();
	}

	public void _0024Cqe(int _1)
	{
		if (!_0024ZOb.m_completedLevelIds.Contains(_1))
		{
			_0024ZOb.m_completedLevelIds.Add(_1);
			_0024ZOb._0024scd();
		}
	}

	public IEnumerable<int> _0024dqe()
	{
		return _0024ZOb.m_completedLevelIds;
	}

	public void _0024Dqe()
	{
		_0024ZOb.ClearInitedData();
		_0024ZOb._0024scd();
	}
}
