using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleDefFormationSimpleInfo
{
	[CompilerGenerated]
	private int _0024xiA;

	public UserSummary DeployerSummary = new UserSummary();

	[CompilerGenerated]
	private int _0024XiA;

	public List<int> CharacterIds = new List<int>();

	[CompilerGenerated]
	private int _0024yiA;

	public int Index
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

	public int BattlePower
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

	public int DefendTimes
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

	public GuildBattleDefFormationSimpleInfo()
	{
	}

	public GuildBattleDefFormationSimpleInfo(GuildBattleDefFormationSimpleInfo _1)
	{
		Index = _1.Index;
		DeployerSummary = _1.DeployerSummary._0024Rib();
		BattlePower = _1.BattlePower;
		CharacterIds.AddRange(_1.CharacterIds);
		DefendTimes = _1.DefendTimes;
	}
}
