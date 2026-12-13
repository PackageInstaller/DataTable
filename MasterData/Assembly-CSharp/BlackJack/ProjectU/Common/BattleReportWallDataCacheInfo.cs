using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallDataCacheInfo
{
	[CompilerGenerated]
	private ulong _0024NaA;

	public List<int> WinCharIds = new List<int>();

	public List<int> LoseCharIds = new List<int>();

	public List<int> Tags = new List<int>();

	[CompilerGenerated]
	private long _0024oaA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024NaA;
		}
		[CompilerGenerated]
		set
		{
			_0024NaA = value;
		}
	}

	public long CreatedTime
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
}
