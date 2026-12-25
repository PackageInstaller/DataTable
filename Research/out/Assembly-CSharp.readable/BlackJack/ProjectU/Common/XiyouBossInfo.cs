using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouBossInfo
{
	[CompilerGenerated]
	private DateTime _0024GxA;

	[CompilerGenerated]
	private Dictionary<int, XiyouBossBattleInfo> _0024hxA;

	public DateTime UnlockTime
	{
		[CompilerGenerated]
		get
		{
			return _0024GxA;
		}
		[CompilerGenerated]
		set
		{
			_0024GxA = value;
		}
	}

	public Dictionary<int, XiyouBossBattleInfo> BossBattleInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024hxA;
		}
		[CompilerGenerated]
		private set
		{
			_0024hxA = value;
		}
	}

	public XiyouBossInfo()
	{
		UnlockTime = DateTime.MinValue;
		BossBattleInfos = new Dictionary<int, XiyouBossBattleInfo>();
	}

	public bool _0024VNb()
	{
		return UnlockTime != DateTime.MinValue;
	}

	public XiyouBossBattleInfo _0024wNb(int p1)
	{
		if (!BossBattleInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}
}
