using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameChampionRedisInfo : BotGameChampionPlayerInfo
{
	[CompilerGenerated]
	private int _0024hbA;

	[CompilerGenerated]
	private List<CharSimplestInfo> _0024HbA;

	[CompilerGenerated]
	private List<BotGameJoinModeInfo> _0024ibA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024hbA;
		}
		[CompilerGenerated]
		set
		{
			_0024hbA = value;
		}
	}

	public List<CharSimplestInfo> FormationPosInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024HbA;
		}
		[CompilerGenerated]
		set
		{
			_0024HbA = value;
		}
	}

	public List<BotGameJoinModeInfo> JoinModeInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ibA;
		}
		[CompilerGenerated]
		set
		{
			_0024ibA = value;
		}
	}

	public bool _0024Vfb()
	{
		if (FormationPosInfos != null)
		{
			return FormationPosInfos.Count > 0;
		}
		return false;
	}

	public bool _0024wfb()
	{
		if (BattleDisplayInfo != null)
		{
			return BattleDisplayInfo._0024Pfb();
		}
		return false;
	}
}
