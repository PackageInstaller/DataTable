using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattlePVEBattleInfo
{
	[CompilerGenerated]
	private int _0024vIA;

	[CompilerGenerated]
	private int _0024VIA;

	[CompilerGenerated]
	private int _0024wIA;

	[CompilerGenerated]
	private int _0024WIA;

	[CompilerGenerated]
	private int _0024xIA;

	[CompilerGenerated]
	private int _0024XIA;

	public List<PlayerTeamBattleFormationInfo.Item> ActorDetailInfos = new List<PlayerTeamBattleFormationInfo.Item>();

	public List<int> EnvBufIds = new List<int>();

	public List<int> TalentTriggers = new List<int>();

	public List<int> TalentExtraDropIds = new List<int>();

	public int StartSeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024vIA;
		}
		[CompilerGenerated]
		set
		{
			_0024vIA = value;
		}
	}

	public int StartStage
	{
		[CompilerGenerated]
		get
		{
			return _0024VIA;
		}
		[CompilerGenerated]
		set
		{
			_0024VIA = value;
		}
	}

	public int LibraryId
	{
		[CompilerGenerated]
		get
		{
			return _0024wIA;
		}
		[CompilerGenerated]
		set
		{
			_0024wIA = value;
		}
	}

	public int LevelGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024WIA;
		}
		[CompilerGenerated]
		set
		{
			_0024WIA = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024xIA;
		}
		[CompilerGenerated]
		set
		{
			_0024xIA = value;
		}
	}

	public int HeroInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024XIA;
		}
		[CompilerGenerated]
		set
		{
			_0024XIA = value;
		}
	}
}
