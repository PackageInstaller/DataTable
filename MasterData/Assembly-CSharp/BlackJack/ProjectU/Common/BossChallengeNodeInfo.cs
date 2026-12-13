using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeNodeInfo
{
	[CompilerGenerated]
	private int _0024NaA;

	[CompilerGenerated]
	private int _0024oaA;

	public HashSet<int> UsedCharIds = new HashSet<int>();

	public int NodeId
	{
		[CompilerGenerated]
		get
		{
			return _0024NaA;
		}
		[CompilerGenerated]
		private set
		{
			_0024NaA = value;
		}
	}

	public int NodeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024oaA;
		}
		[CompilerGenerated]
		set
		{
			_0024oaA = value;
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

	public void _0024ifb()
	{
		NodeScore = 0;
		UsedCharIds.Clear();
	}
}
