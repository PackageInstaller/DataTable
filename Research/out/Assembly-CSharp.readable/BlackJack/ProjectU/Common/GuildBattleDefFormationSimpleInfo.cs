using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleDefFormationSimpleInfo
{
	[CompilerGenerated]
	private int _0024pIA;

	public UserSummary DeployerSummary = new UserSummary();

	[CompilerGenerated]
	private int _0024PIA;

	public List<int> CharacterIds = new List<int>();

	[CompilerGenerated]
	private int _0024qIA;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _0024pIA;
		}
		[CompilerGenerated]
		set
		{
			_0024pIA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024PIA;
		}
		[CompilerGenerated]
		set
		{
			_0024PIA = value;
		}
	}

	public int DefendTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024qIA;
		}
		[CompilerGenerated]
		set
		{
			_0024qIA = value;
		}
	}

	public GuildBattleDefFormationSimpleInfo()
	{
	}

	public GuildBattleDefFormationSimpleInfo(GuildBattleDefFormationSimpleInfo p1)
	{
		Index = p1.Index;
		DeployerSummary = p1.DeployerSummary._0024XIb();
		BattlePower = p1.BattlePower;
		CharacterIds.AddRange(p1.CharacterIds);
		DefendTimes = p1.DefendTimes;
	}
}
