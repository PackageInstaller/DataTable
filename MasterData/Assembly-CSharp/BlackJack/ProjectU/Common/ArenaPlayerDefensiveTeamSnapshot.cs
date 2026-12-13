using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerDefensiveTeamSnapshot
{
	[CompilerGenerated]
	private int _0024GY;

	[CompilerGenerated]
	private int _0024hY;

	public ArenaPlayerSimpleInfo PlayerInfo = new ArenaPlayerSimpleInfo();

	public List<PlayerTeamBattleFormationInfo.Item> Members = new List<PlayerTeamBattleFormationInfo.Item>();

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024GY;
		}
		[CompilerGenerated]
		set
		{
			_0024GY = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024hY;
		}
		[CompilerGenerated]
		set
		{
			_0024hY = value;
		}
	}
}
