using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSPlayerInfo
{
	[CompilerGenerated]
	private int _0024RbA;

	[CompilerGenerated]
	private bool _0024sbA;

	[CompilerGenerated]
	private DateTime _0024SbA;

	[CompilerGenerated]
	private string _0024tbA;

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	public BotGameBottedInfo BottedInfo = new BotGameBottedInfo();

	public List<CharInstanceInfo> FormationCharInfos = new List<CharInstanceInfo>();

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024TbA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024RbA;
		}
		[CompilerGenerated]
		set
		{
			_0024RbA = value;
		}
	}

	public bool IsJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024sbA;
		}
		[CompilerGenerated]
		set
		{
			_0024sbA = value;
		}
	}

	public DateTime JoinTime
	{
		[CompilerGenerated]
		get
		{
			return _0024SbA;
		}
		[CompilerGenerated]
		set
		{
			_0024SbA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024tbA;
		}
		[CompilerGenerated]
		set
		{
			_0024tbA = value;
		}
	}

	public BotGameBattleDisplayInfo BestBattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TbA;
		}
		[CompilerGenerated]
		set
		{
			_0024TbA = value;
		}
	}

	public BotGameCSSPlayerInfo()
	{
		IsJoin = false;
		JoinTime = DateTime.MinValue;
	}

	public BotGamePlayerRedisInfo _0024Agb()
	{
		return new BotGamePlayerRedisInfo
		{
			UserId = UserId,
			DisplayInfo = DisplayInfo._0024uFb(),
			BottedInfo = BottedInfo._0024rFb()
		};
	}
}
