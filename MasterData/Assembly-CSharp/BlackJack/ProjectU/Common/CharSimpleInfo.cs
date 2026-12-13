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
	private int _0024EcA;

	[CompilerGenerated]
	private int _0024fcA;

	[CompilerGenerated]
	private int _0024FcA;

	[CompilerGenerated]
	private int _0024gcA;

	[CompilerGenerated]
	private int _0024GcA;

	public List<int> SelectedActiveSkillIds = new List<int>();

	public List<int> SelectedPassiveSkillIds = new List<int>();

	[CompilerGenerated]
	private int _0024hcA;

	[CompilerGenerated]
	private Property _0024HcA;

	[CompilerGenerated]
	private WeaponInstanceInfo _0024icA;

	[CompilerGenerated]
	private Dictionary<CharacterEquipType, CharacterEquipInfo> _0024IcA;

	[CompilerGenerated]
	private CharInstanceStarCrystalInfo _0024jcA;

	[CompilerGenerated]
	private CharDivineWeaponSimpleInfo _0024JcA;

	[CompilerGenerated]
	private CharInstanceGodDemonRefInfo _0024kcA;

	[CompilerGenerated]
	private bool _0024KcA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024EcA;
		}
		[CompilerGenerated]
		set
		{
			_0024EcA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024fcA;
		}
		[CompilerGenerated]
		set
		{
			_0024fcA = value;
		}
	}

	public int CharLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024FcA;
		}
		[CompilerGenerated]
		set
		{
			_0024FcA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024gcA;
		}
		[CompilerGenerated]
		set
		{
			_0024gcA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024GcA;
		}
		[CompilerGenerated]
		set
		{
			_0024GcA = value;
		}
	}

	public int TalentSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024hcA;
		}
		[CompilerGenerated]
		set
		{
			_0024hcA = value;
		}
	}

	public Property Property
	{
		[CompilerGenerated]
		get
		{
			return _0024HcA;
		}
		[CompilerGenerated]
		set
		{
			_0024HcA = value;
		}
	}

	public WeaponInstanceInfo WeaponInstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024icA;
		}
		[CompilerGenerated]
		set
		{
			_0024icA = value;
		}
	}

	public Dictionary<CharacterEquipType, CharacterEquipInfo> EquipInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024IcA;
		}
		[CompilerGenerated]
		set
		{
			_0024IcA = value;
		}
	}

	public CharInstanceStarCrystalInfo CharInstanceStarCrystalInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jcA;
		}
		[CompilerGenerated]
		set
		{
			_0024jcA = value;
		}
	}

	public CharDivineWeaponSimpleInfo DivineWeaponSimpleInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024JcA;
		}
		[CompilerGenerated]
		set
		{
			_0024JcA = value;
		}
	}

	public CharInstanceGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024kcA;
		}
		[CompilerGenerated]
		set
		{
			_0024kcA = value;
		}
	}

	public bool HaveInnerForceArcaneSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024KcA;
		}
		[CompilerGenerated]
		set
		{
			_0024KcA = value;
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

	public bool _0024YFb()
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

	public Rarity _0024zFb()
	{
		return CharacterHelper.GetRarity(CharId, Star);
	}
}
