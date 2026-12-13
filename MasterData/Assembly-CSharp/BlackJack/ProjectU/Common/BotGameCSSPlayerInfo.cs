using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSPlayerInfo
{
	[CompilerGenerated]
	private int _0024WAA;

	[CompilerGenerated]
	private bool _0024xAA;

	[CompilerGenerated]
	private DateTime _0024XAA;

	[CompilerGenerated]
	private string _0024yAA;

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	public BotGameBottedInfo BottedInfo = new BotGameBottedInfo();

	public List<CharInstanceInfo> FormationCharInfos = new List<CharInstanceInfo>();

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024YAA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024WAA;
		}
		[CompilerGenerated]
		set
		{
			_0024WAA = value;
		}
	}

	public bool IsJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024xAA;
		}
		[CompilerGenerated]
		set
		{
			_0024xAA = value;
		}
	}

	public DateTime JoinTime
	{
		[CompilerGenerated]
		get
		{
			return _0024XAA;
		}
		[CompilerGenerated]
		set
		{
			_0024XAA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024yAA;
		}
		[CompilerGenerated]
		set
		{
			_0024yAA = value;
		}
	}

	public BotGameBattleDisplayInfo BestBattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024YAA;
		}
		[CompilerGenerated]
		set
		{
			_0024YAA = value;
		}
	}

	public BotGameCSSPlayerInfo()
	{
		IsJoin = false;
		JoinTime = DateTime.MinValue;
	}

	public BotGamePlayerRedisInfo _0024tfb()
	{
		return new BotGamePlayerRedisInfo
		{
			UserId = UserId,
			DisplayInfo = DisplayInfo._0024Mfb(),
			BottedInfo = BottedInfo._0024Jfb()
		};
	}
}
