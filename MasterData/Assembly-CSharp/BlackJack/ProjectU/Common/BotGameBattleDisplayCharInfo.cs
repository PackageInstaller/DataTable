using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleDisplayCharInfo
{
	[CompilerGenerated]
	private int _0024dbA;

	[CompilerGenerated]
	private int _0024DbA;

	[CompilerGenerated]
	private int _0024ebA;

	[CompilerGenerated]
	private int _0024EbA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024dbA;
		}
		[CompilerGenerated]
		set
		{
			_0024dbA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024DbA;
		}
		[CompilerGenerated]
		set
		{
			_0024DbA = value;
		}
	}

	public int BeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024ebA;
		}
		[CompilerGenerated]
		set
		{
			_0024ebA = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024EbA;
		}
		[CompilerGenerated]
		set
		{
			_0024EbA = value;
		}
	}

	public BotGameBattleDisplayCharInfo _0024wFb()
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
