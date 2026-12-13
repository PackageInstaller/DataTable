using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouBossInfo
{
	[CompilerGenerated]
	private DateTime _0024lWA;

	[CompilerGenerated]
	private Dictionary<int, XiyouBossBattleInfo> _0024LWA;

	public DateTime UnlockTime
	{
		[CompilerGenerated]
		get
		{
			return _0024lWA;
		}
		[CompilerGenerated]
		set
		{
			_0024lWA = value;
		}
	}

	public Dictionary<int, XiyouBossBattleInfo> BossBattleInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024LWA;
		}
		[CompilerGenerated]
		private set
		{
			_0024LWA = value;
		}
	}

	public XiyouBossInfo()
	{
		UnlockTime = DateTime.MinValue;
		BossBattleInfos = new Dictionary<int, XiyouBossBattleInfo>();
	}

	public bool _0024Pnb()
	{
		return UnlockTime != DateTime.MinValue;
	}

	public XiyouBossBattleInfo _0024qnb(int _1)
	{
		if (!BossBattleInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}
}
