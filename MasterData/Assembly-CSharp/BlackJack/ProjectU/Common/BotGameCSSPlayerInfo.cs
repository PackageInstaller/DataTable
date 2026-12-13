using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSPlayerInfo
{
	[CompilerGenerated]
	private int _0024ZAA;

	[CompilerGenerated]
	private bool _0024abA;

	[CompilerGenerated]
	private DateTime _0024AbA;

	[CompilerGenerated]
	private string _0024bbA;

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	public BotGameBottedInfo BottedInfo = new BotGameBottedInfo();

	public List<CharInstanceInfo> FormationCharInfos = new List<CharInstanceInfo>();

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024BbA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZAA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZAA = value;
		}
	}

	public bool IsJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024abA;
		}
		[CompilerGenerated]
		set
		{
			_0024abA = value;
		}
	}

	public DateTime JoinTime
	{
		[CompilerGenerated]
		get
		{
			return _0024AbA;
		}
		[CompilerGenerated]
		set
		{
			_0024AbA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024bbA;
		}
		[CompilerGenerated]
		set
		{
			_0024bbA = value;
		}
	}

	public BotGameBattleDisplayInfo BestBattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024BbA;
		}
		[CompilerGenerated]
		set
		{
			_0024BbA = value;
		}
	}

	public BotGameCSSPlayerInfo()
	{
		IsJoin = false;
		JoinTime = DateTime.MinValue;
	}

	public BotGamePlayerRedisInfo _0024Ufb()
	{
		return new BotGamePlayerRedisInfo
		{
			UserId = UserId,
			DisplayInfo = DisplayInfo._0024ofb(),
			BottedInfo = BottedInfo._0024lfb()
		};
	}
}
