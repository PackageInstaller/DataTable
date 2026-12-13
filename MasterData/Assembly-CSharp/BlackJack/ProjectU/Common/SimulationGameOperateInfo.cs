using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SimulationGameOperateInfo
{
	[CompilerGenerated]
	private int _0024BQA;

	[CompilerGenerated]
	private int _0024cQA;

	[CompilerGenerated]
	private int _0024CQA;

	[CompilerGenerated]
	private int _0024dQA;

	[CompilerGenerated]
	private List<int> _0024DQA;

	[CompilerGenerated]
	private HashSet<int> _0024eQA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameTuneTitleInfo> _0024EQA;

	[CompilerGenerated]
	private HashSet<int> _0024fQA;

	[CompilerGenerated]
	private List<int> _0024FQA;

	public Dictionary<int, int> GiftHeadsRT = new Dictionary<int, int>();

	public int CurDays
	{
		[CompilerGenerated]
		get
		{
			return _0024BQA;
		}
		[CompilerGenerated]
		set
		{
			_0024BQA = value;
		}
	}

	public int ToFameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024cQA;
		}
		[CompilerGenerated]
		set
		{
			_0024cQA = value;
		}
	}

	public int IncFamePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024CQA;
		}
		[CompilerGenerated]
		set
		{
			_0024CQA = value;
		}
	}

	public int InComeFromFame
	{
		[CompilerGenerated]
		get
		{
			return _0024dQA;
		}
		[CompilerGenerated]
		set
		{
			_0024dQA = value;
		}
	}

	public List<int> GiftInComes
	{
		[CompilerGenerated]
		get
		{
			return _0024DQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DQA = value;
		}
	}

	public HashSet<int> NewUnlockActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024eQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024eQA = value;
		}
	}

	public Dictionary<int, SimulationGameTuneTitleInfo> NewTuneTitles
	{
		[CompilerGenerated]
		get
		{
			return _0024EQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024EQA = value;
		}
	}

	public HashSet<int> NewUnlockCommentIds
	{
		[CompilerGenerated]
		get
		{
			return _0024fQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024fQA = value;
		}
	}

	public List<int> PlayedTuneTitleIds
	{
		[CompilerGenerated]
		get
		{
			return _0024FQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024FQA = value;
		}
	}

	public SimulationGameOperateInfo()
	{
		NewUnlockActorIds = new HashSet<int>();
		NewTuneTitles = new Dictionary<int, SimulationGameTuneTitleInfo>();
		GiftInComes = new List<int>();
		NewUnlockCommentIds = new HashSet<int>();
		PlayedTuneTitleIds = new List<int>();
	}

	public int _0024Wlb()
	{
		int cnt = InComeFromFame;
		GiftInComes.ForEach((int num) =>
		{
			cnt += num;
		});
		return cnt;
	}
}
