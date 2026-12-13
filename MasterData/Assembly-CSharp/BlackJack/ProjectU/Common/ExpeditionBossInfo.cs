using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ExpeditionBossInfo
{
	[CompilerGenerated]
	private int _0024ciA;

	[CompilerGenerated]
	private int _0024CiA;

	[CompilerGenerated]
	private DateTime _0024diA;

	public List<string> FightMemebers = new List<string>();

	public List<string> GetRewardMembers = new List<string>();

	public List<GuildExpeditionFightInfo> ExpeditionFightRecords = new List<GuildExpeditionFightInfo>();

	public int BossId
	{
		[CompilerGenerated]
		get
		{
			return _0024ciA;
		}
		[CompilerGenerated]
		set
		{
			_0024ciA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024CiA;
		}
		[CompilerGenerated]
		set
		{
			_0024CiA = value;
		}
	}

	public DateTime FightStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024diA;
		}
		[CompilerGenerated]
		set
		{
			_0024diA = value;
		}
	}
}
