using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class CharSimplestInfo
{
	[CompilerGenerated]
	private int _0024gCA;

	[CompilerGenerated]
	private int _0024GCA;

	[CompilerGenerated]
	private int _0024hCA;

	[CompilerGenerated]
	private int _0024HCA;

	[CompilerGenerated]
	private int _0024iCA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024gCA;
		}
		[CompilerGenerated]
		set
		{
			_0024gCA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024GCA;
		}
		[CompilerGenerated]
		set
		{
			_0024GCA = value;
		}
	}

	public int WeaponGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024hCA;
		}
		[CompilerGenerated]
		set
		{
			_0024hCA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024HCA;
		}
		[CompilerGenerated]
		set
		{
			_0024HCA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024iCA;
		}
		[CompilerGenerated]
		set
		{
			_0024iCA = value;
		}
	}

	public Rarity _0024iGb()
	{
		return CharacterHelper.GetRarity(CharId, Star);
	}

	public CharSimplestInfo _0024IGb()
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
