using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CondBufFilterBase
{
	protected readonly IBattleCompOwner m_owner;

	private readonly List<int> _0024rV = new List<int>();

	public CondBufFilterBase(IBattleCompOwner _1, List<int> _1)
	{
		m_owner = _1;
		_0024rV.AddRange(_1);
	}

	public IEnumerable<int> _0024FzA()
	{
		foreach (int item in _0024rV)
		{
			yield return item;
		}
	}
}
