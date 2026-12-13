using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleStageRecordGuildInfo
{
	[CompilerGenerated]
	private ulong _0024qIA;

	[CompilerGenerated]
	private string _0024QIA;

	public PlayerSimpleInfo Chairman = new PlayerSimpleInfo();

	[CompilerGenerated]
	private int _0024rIA;

	[CompilerGenerated]
	private int _0024RIA;

	[CompilerGenerated]
	private int _0024sIA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024qIA;
		}
		[CompilerGenerated]
		set
		{
			_0024qIA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024QIA;
		}
		[CompilerGenerated]
		set
		{
			_0024QIA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024rIA;
		}
		[CompilerGenerated]
		set
		{
			_0024rIA = value;
		}
	}

	public int Distance
	{
		[CompilerGenerated]
		get
		{
			return _0024RIA;
		}
		[CompilerGenerated]
		set
		{
			_0024RIA = value;
		}
	}

	public int LastDistance
	{
		[CompilerGenerated]
		get
		{
			return _0024sIA;
		}
		[CompilerGenerated]
		set
		{
			_0024sIA = value;
		}
	}
}
