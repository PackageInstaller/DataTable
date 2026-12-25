using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleStageRecordGuildInfo
{
	[CompilerGenerated]
	private ulong _0024ijA;

	[CompilerGenerated]
	private string _0024IjA;

	public PlayerSimpleInfo Chairman = new PlayerSimpleInfo();

	[CompilerGenerated]
	private int _0024jjA;

	[CompilerGenerated]
	private int _0024JjA;

	[CompilerGenerated]
	private int _0024kjA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024ijA;
		}
		[CompilerGenerated]
		set
		{
			_0024ijA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024IjA;
		}
		[CompilerGenerated]
		set
		{
			_0024IjA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024jjA;
		}
		[CompilerGenerated]
		set
		{
			_0024jjA = value;
		}
	}

	public int Distance
	{
		[CompilerGenerated]
		get
		{
			return _0024JjA;
		}
		[CompilerGenerated]
		set
		{
			_0024JjA = value;
		}
	}

	public int LastDistance
	{
		[CompilerGenerated]
		get
		{
			return _0024kjA;
		}
		[CompilerGenerated]
		set
		{
			_0024kjA = value;
		}
	}
}
