using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class CharSimplestInfo
{
	[CompilerGenerated]
	private int _0024lcA;

	[CompilerGenerated]
	private int _0024LcA;

	[CompilerGenerated]
	private int _0024mcA;

	[CompilerGenerated]
	private int _0024McA;

	[CompilerGenerated]
	private int _0024ncA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024lcA;
		}
		[CompilerGenerated]
		set
		{
			_0024lcA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024LcA;
		}
		[CompilerGenerated]
		set
		{
			_0024LcA = value;
		}
	}

	public int WeaponGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024mcA;
		}
		[CompilerGenerated]
		set
		{
			_0024mcA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024McA;
		}
		[CompilerGenerated]
		set
		{
			_0024McA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024ncA;
		}
		[CompilerGenerated]
		set
		{
			_0024ncA = value;
		}
	}

	public Rarity _0024ZFb()
	{
		return CharacterHelper.GetRarity(CharId, Star);
	}

	public CharSimplestInfo _0024agb()
	{
		return new CharSimplestInfo
		{
			CharId = CharId,
			BattlePower = BattlePower,
			WeaponGrade = WeaponGrade,
			SkinId = SkinId,
			Star = Star
		};
	}
}
