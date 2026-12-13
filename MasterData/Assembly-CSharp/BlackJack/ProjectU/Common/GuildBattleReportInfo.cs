using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private ulong _0024IIA;

	[CompilerGenerated]
	private GuildBattleReportBattleType _0024jIA;

	[CompilerGenerated]
	private int _0024JIA;

	[CompilerGenerated]
	private GuildBattleReportAttackerInfo _0024kIA;

	[CompilerGenerated]
	private string _0024KIA;

	[CompilerGenerated]
	private string _0024lIA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024IIA;
		}
		[CompilerGenerated]
		set
		{
			_0024IIA = value;
		}
	}

	public GuildBattleReportBattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024jIA;
		}
		[CompilerGenerated]
		set
		{
			_0024jIA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024JIA;
		}
		[CompilerGenerated]
		set
		{
			_0024JIA = value;
		}
	}

	public GuildBattleReportAttackerInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024kIA;
		}
		[CompilerGenerated]
		set
		{
			_0024kIA = value;
		}
	}

	public string DefenderName
	{
		[CompilerGenerated]
		get
		{
			return _0024KIA;
		}
		[CompilerGenerated]
		set
		{
			_0024KIA = value;
		}
	}

	public string DefenderGuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024lIA;
		}
		[CompilerGenerated]
		set
		{
			_0024lIA = value;
		}
	}
}
