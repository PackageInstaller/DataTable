using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private ulong _0024AjA;

	[CompilerGenerated]
	private GuildBattleReportBattleType _0024bjA;

	[CompilerGenerated]
	private int _0024BjA;

	[CompilerGenerated]
	private GuildBattleReportAttackerInfo _0024cjA;

	[CompilerGenerated]
	private string _0024CjA;

	[CompilerGenerated]
	private string _0024djA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024AjA;
		}
		[CompilerGenerated]
		set
		{
			_0024AjA = value;
		}
	}

	public GuildBattleReportBattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024bjA;
		}
		[CompilerGenerated]
		set
		{
			_0024bjA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024BjA;
		}
		[CompilerGenerated]
		set
		{
			_0024BjA = value;
		}
	}

	public GuildBattleReportAttackerInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024cjA;
		}
		[CompilerGenerated]
		set
		{
			_0024cjA = value;
		}
	}

	public string DefenderName
	{
		[CompilerGenerated]
		get
		{
			return _0024CjA;
		}
		[CompilerGenerated]
		set
		{
			_0024CjA = value;
		}
	}

	public string DefenderGuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024djA;
		}
		[CompilerGenerated]
		set
		{
			_0024djA = value;
		}
	}
}
