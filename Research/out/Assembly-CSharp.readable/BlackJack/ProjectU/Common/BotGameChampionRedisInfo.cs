using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameChampionRedisInfo : BotGameChampionPlayerInfo
{
	[CompilerGenerated]
	private int _0024cBA;

	[CompilerGenerated]
	private List<CharSimplestInfo> _0024CBA;

	[CompilerGenerated]
	private List<BotGameJoinModeInfo> _0024dBA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024cBA;
		}
		[CompilerGenerated]
		set
		{
			_0024cBA = value;
		}
	}

	public List<CharSimplestInfo> FormationPosInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024CBA;
		}
		[CompilerGenerated]
		set
		{
			_0024CBA = value;
		}
	}

	public List<BotGameJoinModeInfo> JoinModeInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024dBA;
		}
		[CompilerGenerated]
		set
		{
			_0024dBA = value;
		}
	}

	public bool _0024dgb()
	{
		if (FormationPosInfos != null)
		{
			return FormationPosInfos.Count > 0;
		}
		return false;
	}

	public bool _0024Dgb()
	{
		if (BattleDisplayInfo != null)
		{
			return BattleDisplayInfo._0024xFb();
		}
		return false;
	}
}
