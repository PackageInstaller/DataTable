using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleDisplayCharInfo
{
	[CompilerGenerated]
	private int _0024iAA;

	[CompilerGenerated]
	private int _0024IAA;

	[CompilerGenerated]
	private int _0024jAA;

	[CompilerGenerated]
	private int _0024JAA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024iAA;
		}
		[CompilerGenerated]
		set
		{
			_0024iAA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024IAA;
		}
		[CompilerGenerated]
		set
		{
			_0024IAA = value;
		}
	}

	public int BeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024jAA;
		}
		[CompilerGenerated]
		set
		{
			_0024jAA = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024JAA;
		}
		[CompilerGenerated]
		set
		{
			_0024JAA = value;
		}
	}

	public BotGameBattleDisplayCharInfo _0024Ofb()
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
