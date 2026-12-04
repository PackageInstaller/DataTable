using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class HeroData : IReusableClass
{
	public bool showPet;

	private Dictionary<int, HeroSkill> m_skills;

	private int[] _attrs;

	private Dictionary<int, long> m_equips;

	private readonly List<int> _accessories = new List<int>();

	private CfgHero _cfgData;

	private SkinData _cacheDefaultSkin;

	public long id { get; private set; }

	public int cid { get; private set; }

	public int awakenLevel { get; private set; }

	public int level { get; private set; }

	public int exp { get; private set; }

	public int star { get; private set; }

	public int skinCid { get; set; }

	public int fightPower { get; set; }

	public long petId { get; private set; }

	public int fateTrajectoryStage { get; private set; }

	public Dictionary<int, HeroSkill> skills
	{
		get
		{
			if (m_skills == null)
			{
				m_skills = new Dictionary<int, HeroSkill>(4);
			}
			return m_skills;
		}
		private set
		{
			m_skills = value;
		}
	}

	public Dictionary<int, long> equips
	{
		get
		{
			if (m_equips == null)
			{
				m_equips = new Dictionary<int, long>();
			}
			return m_equips;
		}
		private set
		{
			m_equips = value;
		}
	}

	public List<int> accessories => _accessories;

	public bool isGeted => id > 0;

	public CfgHero cfgData
	{
		get
		{
			if (_cfgData == null && cid > 0)
			{
				_cfgData = TableCenter.hero.Get(cid);
			}
			return _cfgData;
		}
	}

	public CfgSkin cfgSkin => TableCenter.skin.Get(skinCid);

	public CfgSoul cfgSoul => TableCenter.soul.Get(cfgData.SoulId);

	public CfgHeroLevel cfgLv => TableCenter.heroLevel.Get(level);

	public CfgHeroFateTrajectory NextCfgHeroFateTrajectory => TableCenter.heroFateTrajectory.GetCfg(cid, fateTrajectoryStage + 1);

	public CfgHeroStar cfgStar => TableCenter.heroStar.GetCfg(cid, star);

	public CfgHeroAwaken cfgAwaken => GetCfgHeroAwaken(awakenLevel);

	public int maxAwakenLv
	{
		get
		{
			int val = TableCenter.heroAwaken.MaxCfg(cid)?.AwakenLevel ?? (-1);
			int maxHeroAwakenLv = TableCenter.global.MaxHeroAwakenLv;
			return Math.Min(val, maxHeroAwakenLv);
		}
	}

	public int maxFateTrajectoryStage => TableCenter.heroFateTrajectory.MaxStage(cid);

	private int maxLimitHeorLv
	{
		get
		{
			int awakenLv = maxAwakenLv;
			return GetCfgHeroAwaken(awakenLv)?.MaxHeroLevel ?? 30;
		}
	}

	public int maxLv => cfgAwaken?.MaxHeroLevel ?? maxLimitHeorLv;

	public bool IsMaxStar => TableCenter.heroStar.MaxCfg(cid) == cfgStar;

	public bool isMaxLvCanAwaken
	{
		get
		{
			if (maxLv <= level)
			{
				return level < maxLimitHeorLv;
			}
			return false;
		}
	}

	public SkinData cacheDefaultSkin
	{
		get
		{
			if (_cacheDefaultSkin == null)
			{
				_cacheDefaultSkin = ClassPool<SkinData>.Get();
				_cacheDefaultSkin.Update(cfgData.DefaultSkin);
			}
			return _cacheDefaultSkin;
		}
	}

	public uint MaxStore => 30u;

	public int GetAttr(int attrType)
	{
		int num = _attrs[attrType];
		switch ((EAttributeType)attrType)
		{
		case EAttributeType.MaxHp:
			num = (int)((float)num * (10000f + (float)GetAttr(EAttributeType.MaxHp_Percent)) / 10000f);
			break;
		case EAttributeType.Atk:
			num = (int)((float)num * (10000f + (float)GetAttr(EAttributeType.Atk_Percent)) / 10000f);
			break;
		case EAttributeType.Def:
			num = (int)((float)num * (10000f + (float)GetAttr(EAttributeType.Def_Percent)) / 10000f);
			break;
		case EAttributeType.Speed:
			num = (int)((float)num * (10000f + (float)GetAttr(EAttributeType.Speed_Percent)) / 10000f);
			break;
		}
		return num;
	}

	private int GetAttr(EAttributeType attrType)
	{
		return GetAttr((int)attrType);
	}

	public CfgHeroAwaken GetCfgHeroAwaken(int awakenLv)
	{
		return TableCenter.heroAwaken.GetCfg(cid, awakenLv);
	}

	public HeroData Sync(HeroPOD pod)
	{
		id = pod.id;
		_attrs = pod.attrs;
		awakenLevel = pod.awakenLevel;
		cid = pod.cid;
		equips = pod.equips;
		exp = pod.exp;
		level = pod.level;
		skinCid = pod.skinCid;
		fightPower = pod.fightPower;
		star = pod.star;
		petId = pod.petId;
		fateTrajectoryStage = pod.fateTrajectory;
		int count = pod.skills.Count;
		foreach (KeyValuePair<int, int> skill in pod.skills)
		{
			if (!skills.TryGetValue(skill.Key, out var value))
			{
				value = HeroSkill.NewInstance();
				skills.set_Item(skill.Key, value);
			}
			value.Sync(skill.Key, skill.Value, isUnlock: true, this);
		}
		IReadOnlyList<int> defaultSkill = cfgData.DefaultSkill;
		int count2 = defaultSkill.Count;
		if (count < count2)
		{
			foreach (int item in defaultSkill)
			{
				if (!skills.TryGetValue(item, out var value2))
				{
					value2 = HeroSkill.NewInstance().Sync(item, 1, isUnlock: false, this);
					skills.set_Item(item, value2);
				}
			}
		}
		accessories.Clear();
		accessories.AddRange(pod.accessory);
		return this;
	}

	public ItemEquipmentData GetWearEquipItem(int equipPos)
	{
		if (equipPos > 0 && equips.TryGetValue(equipPos, out var value) && Singleton<ItemModule>.Instance.TryGetItem(value, out var item))
		{
			return item as ItemEquipmentData;
		}
		return null;
	}

	public int GetWearEquipPos(ItemEquipmentData equipItem)
	{
		foreach (KeyValuePair<int, long> equip in equips)
		{
			if (equip.Value == equipItem.id)
			{
				return equip.Key;
			}
		}
		return -1;
	}

	public int GetWearSameCidEquipPos(ItemEquipmentData equipItem)
	{
		foreach (KeyValuePair<int, long> equip in equips)
		{
			if (equip.Value > 0 && Singleton<ItemModule>.Instance.TryGetItem(equip.Value, out var item) && item.cid == equipItem.cid)
			{
				return equip.Key;
			}
		}
		return -1;
	}

	public bool IsWearEquip()
	{
		foreach (KeyValuePair<int, long> equip in equips)
		{
			if (equip.Value > 0 && GameDataCenter.PlayerData.item.IsContainsItem(equip.Value))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsWearPet()
	{
		if (petId > 0)
		{
			return GameDataCenter.PlayerData.pet.ContainsKey(petId);
		}
		return false;
	}

	public SkinData GetUsingSkin()
	{
		if (skinCid == cacheDefaultSkin.cid)
		{
			return cacheDefaultSkin;
		}
		if (GameDataCenter.PlayerData.skin.skins.TryGetValue(skinCid, out var value))
		{
			return value;
		}
		return null;
	}

	public void GetSkis(List<SkinData> result, SkinFuncModuleType type)
	{
		result.Add(cacheDefaultSkin);
		if (!GameDataCenter.PlayerData.skin.heroSkinMap.TryGetValue(cid, out var value))
		{
			return;
		}
		foreach (SkinData item in value)
		{
			if (SkinUtil.MatchModule(item.cid, type))
			{
				result.Add(item);
			}
		}
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		_cfgData = null;
		awakenLevel = 0;
		level = 0;
		exp = 0;
		star = 0;
		skinCid = 0;
		fightPower = 0;
		petId = 0L;
		fateTrajectoryStage = 0;
		showPet = false;
		m_skills = null;
		_attrs = null;
		m_equips = null;
		_accessories.Clear();
		if (_cacheDefaultSkin != null)
		{
			ClassPool<SkinData>.Put(_cacheDefaultSkin);
			_cacheDefaultSkin = null;
		}
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public static HeroData NewFromPool()
	{
		return ClassPool.Get<HeroData>();
	}

	public static HeroData ConvertFromPOD(HeroPOD pod)
	{
		if (pod == null)
		{
			return null;
		}
		return NewFromPool().Sync(pod);
	}

	public static HeroData ConvertFromCfg(CfgHero cfg)
	{
		HeroData heroData = NewFromPool();
		IReadOnlyList<CfgAttribute> dataList = TableCenter.attribute.DataList;
		heroData._attrs = new int[dataList.Count + 1];
		for (int i = 0; i < cfg.AttType.Count; i++)
		{
			heroData._attrs[cfg.AttType.get_Item(i)] = cfg.AttValue.get_Item(i);
		}
		heroData.cid = cfg.Id;
		heroData.exp = 0;
		heroData.level = 1;
		Dictionary<int, HeroSkill> dictionary = heroData.skills;
		foreach (int item in cfg.DefaultSkill)
		{
			CfgSkill cfgSkill = TableCenter.skill.Get(item);
			dictionary.set_Item(item, HeroSkill.NewInstance().Sync(item, 1, cfgSkill.UnlockHeroLevel <= 1, heroData));
		}
		heroData.star = cfg.DefaultStar;
		heroData.skinCid = cfg.DefaultSkin;
		return heroData;
	}
}
