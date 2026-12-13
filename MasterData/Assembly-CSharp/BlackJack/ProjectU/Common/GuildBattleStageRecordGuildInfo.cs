using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleStageRecordGuildInfo
{
	[CompilerGenerated]
	private ulong _0024nIA;

	[CompilerGenerated]
	private string _0024NIA;

	public PlayerSimpleInfo Chairman = new PlayerSimpleInfo();

	[CompilerGenerated]
	private int _0024oIA;

	[CompilerGenerated]
	private int _0024OIA;

	[CompilerGenerated]
	private int _0024pIA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024nIA;
		}
		[CompilerGenerated]
		set
		{
			_0024nIA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024NIA;
		}
		[CompilerGenerated]
		set
		{
			_0024NIA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024oIA;
		}
		[CompilerGenerated]
		set
		{
			_0024oIA = value;
		}
	}

	public int Distance
	{
		[CompilerGenerated]
		get
		{
			return _0024OIA;
		}
		[CompilerGenerated]
		set
		{
			_0024OIA = value;
		}
	}

	public int LastDistance
	{
		[CompilerGenerated]
		get
		{
			return _0024pIA;
		}
		[CompilerGenerated]
		set
		{
			_0024pIA = value;
		}
	}
}
