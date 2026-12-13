using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameChampionRedisInfo : BotGameChampionPlayerInfo
{
	[CompilerGenerated]
	private int _0024kbA;

	[CompilerGenerated]
	private List<CharSimplestInfo> _0024KbA;

	[CompilerGenerated]
	private List<BotGameJoinModeInfo> _0024lbA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024kbA;
		}
		[CompilerGenerated]
		set
		{
			_0024kbA = value;
		}
	}

	public List<CharSimplestInfo> FormationPosInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024KbA;
		}
		[CompilerGenerated]
		set
		{
			_0024KbA = value;
		}
	}

	public List<BotGameJoinModeInfo> JoinModeInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024lbA;
		}
		[CompilerGenerated]
		set
		{
			_0024lbA = value;
		}
	}

	public bool _0024xfb()
	{
		if (FormationPosInfos != null)
		{
			return FormationPosInfos.Count > 0;
		}
		return false;
	}

	public bool _0024Xfb()
	{
		if (BattleDisplayInfo != null)
		{
			return BattleDisplayInfo._0024rfb();
		}
		return false;
	}
}
