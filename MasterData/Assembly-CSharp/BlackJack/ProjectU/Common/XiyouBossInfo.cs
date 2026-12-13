using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouBossInfo
{
	[CompilerGenerated]
	private DateTime _0024uUA;

	[CompilerGenerated]
	private Dictionary<int, XiyouBossBattleInfo> _0024UUA;

	public DateTime UnlockTime
	{
		[CompilerGenerated]
		get
		{
			return _0024uUA;
		}
		[CompilerGenerated]
		set
		{
			_0024uUA = value;
		}
	}

	public Dictionary<int, XiyouBossBattleInfo> BossBattleInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024UUA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UUA = value;
		}
	}

	public XiyouBossInfo()
	{
		UnlockTime = DateTime.MinValue;
		BossBattleInfos = new Dictionary<int, XiyouBossBattleInfo>();
	}

	public bool _0024mnb()
	{
		return UnlockTime != DateTime.MinValue;
	}

	public XiyouBossBattleInfo _0024Mnb(int _1)
	{
		if (!BossBattleInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}
}
