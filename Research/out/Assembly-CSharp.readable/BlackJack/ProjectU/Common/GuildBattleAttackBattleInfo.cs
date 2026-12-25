using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleAttackBattleInfo
{
	[CompilerGenerated]
	private ulong _0024uIA;

	[CompilerGenerated]
	private DateTime _0024UIA;

	public GuildBattleDefFormationDetailInfo FormationInfo = new GuildBattleDefFormationDetailInfo();

	public GuildBattleAttackIndexInfo AttackIndexInfo = new GuildBattleAttackIndexInfo();

	public List<int> TalentTriggers = new List<int>();

	public List<int> TalentExtraDropIds = new List<int>();

	public ulong TargetGuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024uIA;
		}
		[CompilerGenerated]
		set
		{
			_0024uIA = value;
		}
	}

	public DateTime BattleExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024UIA;
		}
		[CompilerGenerated]
		set
		{
			_0024UIA = value;
		}
	}
}
