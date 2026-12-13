using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleDisplayCharInfo
{
	[CompilerGenerated]
	private int _0024lAA;

	[CompilerGenerated]
	private int _0024LAA;

	[CompilerGenerated]
	private int _0024mAA;

	[CompilerGenerated]
	private int _0024MAA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024lAA;
		}
		[CompilerGenerated]
		set
		{
			_0024lAA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024LAA;
		}
		[CompilerGenerated]
		set
		{
			_0024LAA = value;
		}
	}

	public int BeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024mAA;
		}
		[CompilerGenerated]
		set
		{
			_0024mAA = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024MAA;
		}
		[CompilerGenerated]
		set
		{
			_0024MAA = value;
		}
	}

	public BotGameBattleDisplayCharInfo _0024qfb()
	{
		return new BotGameBattleDisplayCharInfo
		{
			CharId = CharId,
			Damage = Damage,
			BeDamaged = BeDamaged,
			Heal = Heal
		};
	}
}
