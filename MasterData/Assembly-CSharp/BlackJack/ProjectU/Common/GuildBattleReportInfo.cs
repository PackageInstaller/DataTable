using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private ulong _0024FIA;

	[CompilerGenerated]
	private GuildBattleReportBattleType _0024gIA;

	[CompilerGenerated]
	private int _0024GIA;

	[CompilerGenerated]
	private GuildBattleReportAttackerInfo _0024hIA;

	[CompilerGenerated]
	private string _0024HIA;

	[CompilerGenerated]
	private string _0024iIA;

	public ulong GuildId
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

	public GuildBattleReportBattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024gIA;
		}
		[CompilerGenerated]
		set
		{
			_0024gIA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024GIA;
		}
		[CompilerGenerated]
		set
		{
			_0024GIA = value;
		}
	}

	public GuildBattleReportAttackerInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024hIA;
		}
		[CompilerGenerated]
		set
		{
			_0024hIA = value;
		}
	}

	public string DefenderName
	{
		[CompilerGenerated]
		get
		{
			return _0024HIA;
		}
		[CompilerGenerated]
		set
		{
			_0024HIA = value;
		}
	}

	public string DefenderGuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024iIA;
		}
		[CompilerGenerated]
		set
		{
			_0024iIA = value;
		}
	}
}
