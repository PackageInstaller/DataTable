using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SimulationGameOperateInfo
{
	[CompilerGenerated]
	private int _0024mrA;

	[CompilerGenerated]
	private int _0024MrA;

	[CompilerGenerated]
	private int _0024nrA;

	[CompilerGenerated]
	private int _0024NrA;

	[CompilerGenerated]
	private List<int> _0024orA;

	[CompilerGenerated]
	private HashSet<int> _0024OrA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameTuneTitleInfo> _0024prA;

	[CompilerGenerated]
	private HashSet<int> _0024PrA;

	[CompilerGenerated]
	private List<int> _0024qrA;

	public Dictionary<int, int> GiftHeadsRT = new Dictionary<int, int>();

	public int CurDays
	{
		[CompilerGenerated]
		get
		{
			return _0024mrA;
		}
		[CompilerGenerated]
		set
		{
			_0024mrA = value;
		}
	}

	public int ToFameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024MrA;
		}
		[CompilerGenerated]
		set
		{
			_0024MrA = value;
		}
	}

	public int IncFamePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024nrA;
		}
		[CompilerGenerated]
		set
		{
			_0024nrA = value;
		}
	}

	public int InComeFromFame
	{
		[CompilerGenerated]
		get
		{
			return _0024NrA;
		}
		[CompilerGenerated]
		set
		{
			_0024NrA = value;
		}
	}

	public List<int> GiftInComes
	{
		[CompilerGenerated]
		get
		{
			return _0024orA;
		}
		[CompilerGenerated]
		private set
		{
			_0024orA = value;
		}
	}

	public HashSet<int> NewUnlockActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024OrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OrA = value;
		}
	}

	public Dictionary<int, SimulationGameTuneTitleInfo> NewTuneTitles
	{
		[CompilerGenerated]
		get
		{
			return _0024prA;
		}
		[CompilerGenerated]
		private set
		{
			_0024prA = value;
		}
	}

	public HashSet<int> NewUnlockCommentIds
	{
		[CompilerGenerated]
		get
		{
			return _0024PrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024PrA = value;
		}
	}

	public List<int> PlayedTuneTitleIds
	{
		[CompilerGenerated]
		get
		{
			return _0024qrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024qrA = value;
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

	public int _0024aLb()
	{
		int cnt = InComeFromFame;
		GiftInComes.ForEach((int num) =>
		{
			cnt += num;
		});
		return cnt;
	}
}
