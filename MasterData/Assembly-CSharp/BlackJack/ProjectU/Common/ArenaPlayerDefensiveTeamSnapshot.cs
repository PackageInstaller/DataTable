using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerDefensiveTeamSnapshot
{
	[CompilerGenerated]
	private int _0024DY;

	[CompilerGenerated]
	private int _0024eY;

	public ArenaPlayerSimpleInfo PlayerInfo = new ArenaPlayerSimpleInfo();

	public List<PlayerTeamBattleFormationInfo.Item> Members = new List<PlayerTeamBattleFormationInfo.Item>();

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024DY;
		}
		[CompilerGenerated]
		set
		{
			_0024DY = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024eY;
		}
		[CompilerGenerated]
		set
		{
			_0024eY = value;
		}
	}
}
