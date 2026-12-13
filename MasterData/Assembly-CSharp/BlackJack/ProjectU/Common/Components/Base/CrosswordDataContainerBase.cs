using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CrosswordDataContainerBase : ICrosswordDataContainerBase
{
	private CrosswordDataSectionBase _0024wRb;

	public virtual void _0024DED(CrosswordDataSectionBase _1)
	{
		_0024wRb = _1;
	}

	public void _0024Uwe(IEnumerable<int> _1)
	{
		_0024wRb.m_answerIds.Clear();
		foreach (int item in _1)
		{
			_0024wRb.m_answerIds.Add(item);
		}
		_0024wRb._0024uGd();
	}

	public IEnumerable<int> _0024vwe()
	{
		return _0024wRb.m_answerIds;
	}

	public int _0024Vwe()
	{
		return _0024wRb.m_answerBestCount;
	}

	public void _0024wwe(int _1)
	{
		_0024wRb.m_answerBestCount = _1;
		_0024wRb._0024uGd();
	}

	public void _0024Wwe(int _1)
	{
		if (!_0024wRb.m_completedLevelIds.Contains(_1))
		{
			_0024wRb.m_completedLevelIds.Add(_1);
			_0024wRb._0024uGd();
		}
	}

	public IEnumerable<int> _0024xwe()
	{
		return _0024wRb.m_completedLevelIds;
	}

	public void _0024Xwe()
	{
		_0024wRb.ClearInitedData();
		_0024wRb._0024uGd();
	}
}
