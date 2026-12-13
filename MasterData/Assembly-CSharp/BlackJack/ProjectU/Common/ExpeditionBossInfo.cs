using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ExpeditionBossInfo
{
	[CompilerGenerated]
	private int _0024fiA;

	[CompilerGenerated]
	private int _0024FiA;

	[CompilerGenerated]
	private DateTime _0024giA;

	public List<string> FightMemebers = new List<string>();

	public List<string> GetRewardMembers = new List<string>();

	public List<GuildExpeditionFightInfo> ExpeditionFightRecords = new List<GuildExpeditionFightInfo>();

	public int BossId
	{
		[CompilerGenerated]
		get
		{
			return _0024fiA;
		}
		[CompilerGenerated]
		set
		{
			_0024fiA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024FiA;
		}
		[CompilerGenerated]
		set
		{
			_0024FiA = value;
		}
	}

	public DateTime FightStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024giA;
		}
		[CompilerGenerated]
		set
		{
			_0024giA = value;
		}
	}
}
