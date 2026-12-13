using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattlePVEBattleInfo
{
	[CompilerGenerated]
	private int _0024aIA;

	[CompilerGenerated]
	private int _0024AIA;

	[CompilerGenerated]
	private int _0024bIA;

	[CompilerGenerated]
	private int _0024BIA;

	[CompilerGenerated]
	private int _0024cIA;

	[CompilerGenerated]
	private int _0024CIA;

	public List<PlayerTeamBattleFormationInfo.Item> ActorDetailInfos = new List<PlayerTeamBattleFormationInfo.Item>();

	public List<int> EnvBufIds = new List<int>();

	public List<int> TalentTriggers = new List<int>();

	public List<int> TalentExtraDropIds = new List<int>();

	public int StartSeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024aIA;
		}
		[CompilerGenerated]
		set
		{
			_0024aIA = value;
		}
	}

	public int StartStage
	{
		[CompilerGenerated]
		get
		{
			return _0024AIA;
		}
		[CompilerGenerated]
		set
		{
			_0024AIA = value;
		}
	}

	public int LibraryId
	{
		[CompilerGenerated]
		get
		{
			return _0024bIA;
		}
		[CompilerGenerated]
		set
		{
			_0024bIA = value;
		}
	}

	public int LevelGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024BIA;
		}
		[CompilerGenerated]
		set
		{
			_0024BIA = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024cIA;
		}
		[CompilerGenerated]
		set
		{
			_0024cIA = value;
		}
	}

	public int HeroInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024CIA;
		}
		[CompilerGenerated]
		set
		{
			_0024CIA = value;
		}
	}
}
