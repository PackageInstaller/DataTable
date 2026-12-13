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
	private int _0024HcA;

	[CompilerGenerated]
	private int _0024icA;

	[CompilerGenerated]
	private int _0024IcA;

	[CompilerGenerated]
	private int _0024jcA;

	[CompilerGenerated]
	private int _0024JcA;

	public List<int> SelectedActiveSkillIds = new List<int>();

	public List<int> SelectedPassiveSkillIds = new List<int>();

	[CompilerGenerated]
	private int _0024kcA;

	[CompilerGenerated]
	private Property _0024KcA;

	[CompilerGenerated]
	private WeaponInstanceInfo _0024lcA;

	[CompilerGenerated]
	private Dictionary<CharacterEquipType, CharacterEquipInfo> _0024LcA;

	[CompilerGenerated]
	private CharInstanceStarCrystalInfo _0024mcA;

	[CompilerGenerated]
	private CharDivineWeaponSimpleInfo _0024McA;

	[CompilerGenerated]
	private CharInstanceGodDemonRefInfo _0024ncA;

	[CompilerGenerated]
	private bool _0024NcA;

	public int CharId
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

	public int SkinId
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

	public int CharLevel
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

	public int Star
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

	public int BattlePower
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

	public int TalentSkillId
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

	public Property Property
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

	public WeaponInstanceInfo WeaponInstanceInfo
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

	public Dictionary<CharacterEquipType, CharacterEquipInfo> EquipInfos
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

	public CharInstanceStarCrystalInfo CharInstanceStarCrystalInfo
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

	public CharDivineWeaponSimpleInfo DivineWeaponSimpleInfo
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

	public CharInstanceGodDemonRefInfo GodDemonInfo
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

	public bool HaveInnerForceArcaneSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024NcA;
		}
		[CompilerGenerated]
		set
		{
			_0024NcA = value;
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

	public bool _0024bgb()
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

	public Rarity _0024Bgb()
	{
		return CharacterHelper.GetRarity(CharId, Star);
	}
}
