using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattlePVEBattleInfo
{
	[CompilerGenerated]
	private int _0024dIA;

	[CompilerGenerated]
	private int _0024DIA;

	[CompilerGenerated]
	private int _0024eIA;

	[CompilerGenerated]
	private int _0024EIA;

	[CompilerGenerated]
	private int _0024fIA;

	[CompilerGenerated]
	private int _0024FIA;

	public List<PlayerTeamBattleFormationInfo.Item> ActorDetailInfos = new List<PlayerTeamBattleFormationInfo.Item>();

	public List<int> EnvBufIds = new List<int>();

	public List<int> TalentTriggers = new List<int>();

	public List<int> TalentExtraDropIds = new List<int>();

	public int StartSeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024dIA;
		}
		[CompilerGenerated]
		set
		{
			_0024dIA = value;
		}
	}

	public int StartStage
	{
		[CompilerGenerated]
		get
		{
			return _0024DIA;
		}
		[CompilerGenerated]
		set
		{
			_0024DIA = value;
		}
	}

	public int LibraryId
	{
		[CompilerGenerated]
		get
		{
			return _0024eIA;
		}
		[CompilerGenerated]
		set
		{
			_0024eIA = value;
		}
	}

	public int LevelGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024EIA;
		}
		[CompilerGenerated]
		set
		{
			_0024EIA = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024fIA;
		}
		[CompilerGenerated]
		set
		{
			_0024fIA = value;
		}
	}

	public int HeroInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024FIA;
		}
		[CompilerGenerated]
		set
		{
			_0024FIA = value;
		}
	}
}
