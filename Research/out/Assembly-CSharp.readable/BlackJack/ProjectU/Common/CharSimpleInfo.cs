using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class CharSimpleInfo
{
	[CompilerGenerated]
	private int _0024ZcA;

	[CompilerGenerated]
	private int _0024aCA;

	[CompilerGenerated]
	private int _0024ACA;

	[CompilerGenerated]
	private int _0024bCA;

	[CompilerGenerated]
	private int _0024BCA;

	public List<int> SelectedActiveSkillIds = new List<int>();

	public List<int> SelectedPassiveSkillIds = new List<int>();

	[CompilerGenerated]
	private int _0024cCA;

	[CompilerGenerated]
	private Property _0024CCA;

	[CompilerGenerated]
	private WeaponInstanceInfo _0024dCA;

	[CompilerGenerated]
	private Dictionary<CharacterEquipType, CharacterEquipInfo> _0024DCA;

	[CompilerGenerated]
	private CharInstanceStarCrystalInfo _0024eCA;

	[CompilerGenerated]
	private CharDivineWeaponSimpleInfo _0024ECA;

	[CompilerGenerated]
	private CharInstanceGodDemonRefInfo _0024fCA;

	[CompilerGenerated]
	private bool _0024FCA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZcA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZcA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024aCA;
		}
		[CompilerGenerated]
		set
		{
			_0024aCA = value;
		}
	}

	public int CharLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ACA;
		}
		[CompilerGenerated]
		set
		{
			_0024ACA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024bCA;
		}
		[CompilerGenerated]
		set
		{
			_0024bCA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024BCA;
		}
		[CompilerGenerated]
		set
		{
			_0024BCA = value;
		}
	}

	public int TalentSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024cCA;
		}
		[CompilerGenerated]
		set
		{
			_0024cCA = value;
		}
	}

	public Property Property
	{
		[CompilerGenerated]
		get
		{
			return _0024CCA;
		}
		[CompilerGenerated]
		set
		{
			_0024CCA = value;
		}
	}

	public WeaponInstanceInfo WeaponInstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024dCA;
		}
		[CompilerGenerated]
		set
		{
			_0024dCA = value;
		}
	}

	public Dictionary<CharacterEquipType, CharacterEquipInfo> EquipInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024DCA;
		}
		[CompilerGenerated]
		set
		{
			_0024DCA = value;
		}
	}

	public CharInstanceStarCrystalInfo CharInstanceStarCrystalInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024eCA;
		}
		[CompilerGenerated]
		set
		{
			_0024eCA = value;
		}
	}

	public CharDivineWeaponSimpleInfo DivineWeaponSimpleInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ECA;
		}
		[CompilerGenerated]
		set
		{
			_0024ECA = value;
		}
	}

	public CharInstanceGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024fCA;
		}
		[CompilerGenerated]
		set
		{
			_0024fCA = value;
		}
	}

	public bool HaveInnerForceArcaneSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024FCA;
		}
		[CompilerGenerated]
		set
		{
			_0024FCA = value;
		}
	}

	public CharSimpleInfo()
	{
		Property = new Property();
		WeaponInstanceInfo = new WeaponInstanceInfo();
		EquipInfos = new Dictionary<CharacterEquipType, CharacterEquipInfo>();
		CharInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		DivineWeaponSimpleInfo = new CharDivineWeaponSimpleInfo();
	}

	public bool _0024hGb()
	{
		if (GodDemonInfo == null)
		{
			return true;
		}
		if ((GodDemonInfo.GodDemonAttackLinks == null || GodDemonInfo.GodDemonAttackLinks.Count == 0) && (GodDemonInfo.GodDemonDefendLinks == null || GodDemonInfo.GodDemonDefendLinks.Count == 0))
		{
			return true;
		}
		return false;
	}

	public Rarity _0024HGb()
	{
		return CharacterHelper.GetRarity(CharId, Star);
	}
}
