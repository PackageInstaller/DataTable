using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleAttackBattleInfo
{
	[CompilerGenerated]
	private ulong _0024cIA;

	[CompilerGenerated]
	private DateTime _0024CIA;

	public GuildBattleDefFormationDetailInfo FormationInfo = new GuildBattleDefFormationDetailInfo();

	public GuildBattleAttackIndexInfo AttackIndexInfo = new GuildBattleAttackIndexInfo();

	public List<int> TalentTriggers = new List<int>();

	public List<int> TalentExtraDropIds = new List<int>();

	public ulong TargetGuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024cIA;
		}
		[CompilerGenerated]
		set
		{
			_0024cIA = value;
		}
	}

	public DateTime BattleExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024CIA;
		}
		[CompilerGenerated]
		set
		{
			_0024CIA = value;
		}
	}
}
