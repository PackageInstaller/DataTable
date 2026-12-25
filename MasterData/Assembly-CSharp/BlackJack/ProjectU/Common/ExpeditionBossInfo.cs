using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ExpeditionBossInfo
{
	[CompilerGenerated]
	private int _0024xiA;

	[CompilerGenerated]
	private int _0024XiA;

	[CompilerGenerated]
	private DateTime _0024yiA;

	public List<string> FightMemebers = new List<string>();

	public List<string> GetRewardMembers = new List<string>();

	public List<GuildExpeditionFightInfo> ExpeditionFightRecords = new List<GuildExpeditionFightInfo>();

	public int BossId
	{
		[CompilerGenerated]
		get
		{
			return _0024xiA;
		}
		[CompilerGenerated]
		set
		{
			_0024xiA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024XiA;
		}
		[CompilerGenerated]
		set
		{
			_0024XiA = value;
		}
	}

	public DateTime FightStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024yiA;
		}
		[CompilerGenerated]
		set
		{
			_0024yiA = value;
		}
	}
}
