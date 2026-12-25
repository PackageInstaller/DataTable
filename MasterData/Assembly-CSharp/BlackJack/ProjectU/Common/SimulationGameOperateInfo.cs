using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SimulationGameOperateInfo
{
	[CompilerGenerated]
	private int _0024fRA;

	[CompilerGenerated]
	private int _0024FRA;

	[CompilerGenerated]
	private int _0024gRA;

	[CompilerGenerated]
	private int _0024GRA;

	[CompilerGenerated]
	private List<int> _0024hRA;

	[CompilerGenerated]
	private HashSet<int> _0024HRA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameTuneTitleInfo> _0024iRA;

	[CompilerGenerated]
	private HashSet<int> _0024IRA;

	[CompilerGenerated]
	private List<int> _0024jRA;

	public Dictionary<int, int> GiftHeadsRT = new Dictionary<int, int>();

	public int CurDays
	{
		[CompilerGenerated]
		get
		{
			return _0024fRA;
		}
		[CompilerGenerated]
		set
		{
			_0024fRA = value;
		}
	}

	public int ToFameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FRA;
		}
		[CompilerGenerated]
		set
		{
			_0024FRA = value;
		}
	}

	public int IncFamePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024gRA;
		}
		[CompilerGenerated]
		set
		{
			_0024gRA = value;
		}
	}

	public int InComeFromFame
	{
		[CompilerGenerated]
		get
		{
			return _0024GRA;
		}
		[CompilerGenerated]
		set
		{
			_0024GRA = value;
		}
	}

	public List<int> GiftInComes
	{
		[CompilerGenerated]
		get
		{
			return _0024hRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024hRA = value;
		}
	}

	public HashSet<int> NewUnlockActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024HRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024HRA = value;
		}
	}

	public Dictionary<int, SimulationGameTuneTitleInfo> NewTuneTitles
	{
		[CompilerGenerated]
		get
		{
			return _0024iRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024iRA = value;
		}
	}

	public HashSet<int> NewUnlockCommentIds
	{
		[CompilerGenerated]
		get
		{
			return _0024IRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024IRA = value;
		}
	}

	public List<int> PlayedTuneTitleIds
	{
		[CompilerGenerated]
		get
		{
			return _0024jRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024jRA = value;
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

	public int _0024gmb()
	{
		int cnt = InComeFromFame;
		GiftInComes.ForEach((int p1) =>
		{
			cnt += p1;
		});
		return cnt;
	}
}
