using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CondBufFilterBase
{
	protected readonly IBattleCompOwner m_owner;

	private readonly List<int> _0024Hw = new List<int>();

	public CondBufFilterBase(IBattleCompOwner p1, List<int> p2)
	{
		m_owner = p1;
		_0024Hw.AddRange(p2);
	}

	public IEnumerable<int> _0024kZA()
	{
		foreach (int item in _0024Hw)
		{
			yield return item;
		}
	}
}
