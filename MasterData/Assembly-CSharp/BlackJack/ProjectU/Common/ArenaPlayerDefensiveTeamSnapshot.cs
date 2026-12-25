using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerDefensiveTeamSnapshot
{
	[CompilerGenerated]
	private int _0024xY;

	[CompilerGenerated]
	private int _0024XY;

	public ArenaPlayerSimpleInfo PlayerInfo = new ArenaPlayerSimpleInfo();

	public List<PlayerTeamBattleFormationInfo.Item> Members = new List<PlayerTeamBattleFormationInfo.Item>();

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024xY;
		}
		[CompilerGenerated]
		set
		{
			_0024xY = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024XY;
		}
		[CompilerGenerated]
		set
		{
			_0024XY = value;
		}
	}
}
