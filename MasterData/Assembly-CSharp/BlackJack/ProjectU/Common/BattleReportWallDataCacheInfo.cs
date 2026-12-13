using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallDataCacheInfo
{
	[CompilerGenerated]
	private ulong _0024KaA;

	public List<int> WinCharIds = new List<int>();

	public List<int> LoseCharIds = new List<int>();

	public List<int> Tags = new List<int>();

	[CompilerGenerated]
	private long _0024laA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024KaA;
		}
		[CompilerGenerated]
		set
		{
			_0024KaA = value;
		}
	}

	public long CreatedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024laA;
		}
		[CompilerGenerated]
		set
		{
			_0024laA = value;
		}
	}
}
