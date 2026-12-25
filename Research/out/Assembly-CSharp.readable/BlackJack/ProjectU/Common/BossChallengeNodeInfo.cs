using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeNodeInfo
{
	[CompilerGenerated]
	private int _0024IAA;

	[CompilerGenerated]
	private int _0024jAA;

	public HashSet<int> UsedCharIds = new HashSet<int>();

	public int NodeId
	{
		[CompilerGenerated]
		get
		{
			return _0024IAA;
		}
		[CompilerGenerated]
		private set
		{
			_0024IAA = value;
		}
	}

	public int NodeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024jAA;
		}
		[CompilerGenerated]
		set
		{
			_0024jAA = value;
		}
	}

	public BossChallengeNodeInfo(int p1, int p2, IEnumerable<int> p3)
	{
		NodeId = p1;
		NodeScore = p2;
		foreach (int item in p3)
		{
			UsedCharIds.Add(item);
		}
	}

	public void _0024PFb()
	{
		NodeScore = 0;
		UsedCharIds.Clear();
	}
}
