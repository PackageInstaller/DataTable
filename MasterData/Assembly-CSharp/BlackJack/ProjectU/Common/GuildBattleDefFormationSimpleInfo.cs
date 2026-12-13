using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleDefFormationSimpleInfo
{
	[CompilerGenerated]
	private int _0024uiA;

	public UserSummary DeployerSummary = new UserSummary();

	[CompilerGenerated]
	private int _0024UiA;

	public List<int> CharacterIds = new List<int>();

	[CompilerGenerated]
	private int _0024viA;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _0024uiA;
		}
		[CompilerGenerated]
		set
		{
			_0024uiA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024UiA;
		}
		[CompilerGenerated]
		set
		{
			_0024UiA = value;
		}
	}

	public int DefendTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024viA;
		}
		[CompilerGenerated]
		set
		{
			_0024viA = value;
		}
	}

	public GuildBattleDefFormationSimpleInfo()
	{
	}

	public GuildBattleDefFormationSimpleInfo(GuildBattleDefFormationSimpleInfo _1)
	{
		Index = _1.Index;
		DeployerSummary = _1.DeployerSummary._0024pib();
		BattlePower = _1.BattlePower;
		CharacterIds.AddRange(_1.CharacterIds);
		DefendTimes = _1.DefendTimes;
	}
}
