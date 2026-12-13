using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class CharSimplestInfo
{
	[CompilerGenerated]
	private int _0024ocA;

	[CompilerGenerated]
	private int _0024OcA;

	[CompilerGenerated]
	private int _0024pcA;

	[CompilerGenerated]
	private int _0024PcA;

	[CompilerGenerated]
	private int _0024qcA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024ocA;
		}
		[CompilerGenerated]
		set
		{
			_0024ocA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024OcA;
		}
		[CompilerGenerated]
		set
		{
			_0024OcA = value;
		}
	}

	public int WeaponGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024pcA;
		}
		[CompilerGenerated]
		set
		{
			_0024pcA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024PcA;
		}
		[CompilerGenerated]
		set
		{
			_0024PcA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024qcA;
		}
		[CompilerGenerated]
		set
		{
			_0024qcA = value;
		}
	}

	public Rarity _0024cgb()
	{
		return CharacterHelper.GetRarity(CharId, Star);
	}

	public CharSimplestInfo _0024Cgb()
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
