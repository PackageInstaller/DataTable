using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeNodeInfo
{
	[CompilerGenerated]
	private int _0024QaA;

	[CompilerGenerated]
	private int _0024raA;

	public HashSet<int> UsedCharIds = new HashSet<int>();

	public int NodeId
	{
		[CompilerGenerated]
		get
		{
			return _0024QaA;
		}
		[CompilerGenerated]
		private set
		{
			_0024QaA = value;
		}
	}

	public int NodeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024raA;
		}
		[CompilerGenerated]
		set
		{
			_0024raA = value;
		}
	}

	public BossChallengeNodeInfo(int _1, int _1, IEnumerable<int> _1)
	{
		NodeId = _1;
		NodeScore = _1;
		foreach (int item in _1)
		{
			UsedCharIds.Add(item);
		}
	}

	public void _0024Jfb()
	{
		NodeScore = 0;
		UsedCharIds.Clear();
	}
}
