using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.BattlePower;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using FixMath.NET;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class StaticActor : IStaticActor, ICommonActorBase, ICommonActorWeapon, ICommonActorEquip, ICommonActorBasic, ICommonActorPropertiesEntry, ICommonActorSkill, ICommonActorStargazing, ICommonActorBattlePower, ICommonActorInnerPower, ICommonActorFetterGroup, ICommonActorDivineWeapon, ICommonActorStarCrystal, ICommonActorGodDemon, ICommonActorBasePropertiesEntry, ICommonActorWeaponPropertiesEntry, IStaticActorSkill, IStaticActorWeapon, IStaticActorEquip, IStaticActorBasic, IStaticActorStargazing, IStaticActorAchievement, IStaticActorCompEventDispatcher, IStaticActorEventDispatcher, IStaticActorInnerPower, IStaticActorFetterGroup, IStaticActorDivineWeapon, IStaticActorStarCrystal, IStaticActorItemUse, ICharacterSkillHelper, ICommonActorShield, IStaticActorCondition, IStaticActorCompOwner, ICommonActorCompOwner, IStaticActorEnv
{
	public class StaticActorBuilder
	{
		internal StaticActorBuilder()
		{
		}

		public IStaticActor _0024VOB(CharacterInfo p1, IGamePlayerActorEnv p2, IStaticActorCharacterDCProvider p3, IPropertiesCalculaterPool p4, StaticActorSourceFromType p5 = StaticActorSourceFromType.Character)
		{
			StaticActor staticActor = new StaticActor(p1, p2, p3, p4, p5);
			if (staticActor._0024qOB())
			{
				return staticActor;
			}
			p2._0024qOd("StaticActorBuilder::Build fail");
			return null;
		}

		public IStaticActor _0024wOB(int p1, StaticActorSourceFromType p2 = StaticActorSourceFromType.Character)
		{
			CharacterInfo p3 = CharacterInfo._0024RGb(p1);
			PresetGamePlayerActorEnv p4 = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider p5 = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(p3, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024VOB(p3, p4, p5, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true), p2);
		}

		public IStaticActor _0024WOB(int p1, int p2, StaticActorSourceFromType p3 = StaticActorSourceFromType.Character)
		{
			CharacterInfo p4 = CharacterInfo._0024sGb(p1, p2);
			PresetGamePlayerActorEnv p5 = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider p6 = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(p4, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024VOB(p4, p5, p6, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true), p3);
		}

		public IStaticActor _0024xOB(int p1, int p2, StaticActorSourceFromType p3 = StaticActorSourceFromType.Character)
		{
			CharacterInfo p4 = CharacterInfo._0024SGb(p1, p2);
			PresetGamePlayerActorEnv p5 = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider p6 = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(p4, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024VOB(p4, p5, p6, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true), p3);
		}

		public IStaticActor _0024XOB(int p1, int p2, bool p3, StaticActorSourceFromType p4 = StaticActorSourceFromType.Character)
		{
			CharacterInfo p5 = CharacterInfo._0024SGb(p1, p2, p3);
			PresetGamePlayerActorEnv p6 = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider p7 = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(p5, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024VOB(p5, p6, p7, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true), p4);
		}

		public IStaticActor _0024yOB(CharInstanceInfo p1, Action<CharacterInfo> p2 = null, StaticActorSourceFromType p3 = StaticActorSourceFromType.Character)
		{
			IStaticActor result = null;
			CharacterInfo characterInfo = CharacterInfo._0024tGb(p1);
			if (characterInfo != null)
			{
				SoulItemInfo[] soulItemInfos = p1.m_weapon.SoulItemInfos;
				Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
				foreach (CharacterEquipInstanceInfo equip in p1.m_equips)
				{
					dictionary.set_Item(equip.m_equipType, equip.m_scrollInfo);
				}
				StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(characterInfo, soulItemInfos, dictionary);
				if (p2 != null)
				{
					staticActorCharacterDataContainer._0024xRb(p2);
				}
				StaticActorCharacterDCProvider p4 = new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
				PresetGamePlayerActorEnv p5 = new PresetGamePlayerActorEnv();
				result = _0024VOB(characterInfo, p5, p4, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true), p3);
			}
			return result;
		}

		public IStaticActor _0024YOB(SoulItemInfo[] p1, Dictionary<CharacterEquipType, InstanceBagItem> p2, CharacterInfo p3, Action<CharacterInfo> p4 = null, StaticActorSourceFromType p5 = StaticActorSourceFromType.Character)
		{
			StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(p3, p1, p2);
			if (p4 != null)
			{
				staticActorCharacterDataContainer._0024xRb(p4);
			}
			StaticActorCharacterDCProvider p6 = new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
			PresetGamePlayerActorEnv p7 = new PresetGamePlayerActorEnv();
			return _0024VOB(p3, p7, p6, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true), p5);
		}

		public IStaticActor _0024zOB(int p1, int p2, int p3)
		{
			CharacterInfo characterInfo = CharacterInfo._0024SGb(p1, p2);
			int skillEffectByCharId = ConfigDataLoader.Instance.GetSkillEffectByCharId(p3);
			characterInfo.CurrentSkillEffectId = skillEffectByCharId;
			characterInfo.InnerPowerInfo = CharacterInnerPowerInfo._0024dhb(p3);
			PresetGamePlayerActorEnv p4 = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider p5 = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024VOB(characterInfo, p4, p5, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true), StaticActorSourceFromType.Mercenary);
		}
	}

	private readonly ConfigDataCharacterInfo _0024fjb;

	private string _0024Fjb;

	protected CharacterInfo m_charInfo;

	private ICommonActorCompPropertiesEntry _0024gjb;

	private ICommonActorCompBasePropertiesEntry _0024Gjb;

	private ICommonActorCompWeaponPropertiesEntry _0024hjb;

	private IActorCompPropertiesCalc _0024Hjb;

	private IActorCompPropertiesCalc _0024ijb;

	protected ICommonActorCompBufContainer m_compBufContainerCommon;

	protected ICommonActorCompBasic m_compBasicCommon;

	protected ICommonActorCompEquip m_compEquipCommon;

	protected ICommonActorCompWeapon m_compWeaponCommon;

	protected ICommonActorCompTalent m_compTalentCommon;

	protected ICommonActorCompSkill m_compSkillCommon;

	protected ICommonActorCompPassiveSkill m_compPassiveSkillCommon;

	protected ICommonActorCompStargazing m_compStargazingCommon;

	protected ICommonActorCompBattlePower m_compBattlePowerCommon;

	protected ICommonActorCompInnerPower m_compInnerPowerCommon;

	protected ICommonActorCompFetterGroup m_compFetterGroupCommon;

	protected ICommonActorCompDivineWeapon m_compDivineWeaponCommon;

	protected ICommonActorCompStarCrystal m_compStarCrystalCommon;

	protected ICommonActorCompShield m_compShieldCommon;

	protected ICommonActorCompFaBao m_compFaBaoCommon;

	protected ICommonActorCompExtraProperties m_compExtraProperties;

	protected StaticActorCompSkill m_compSkill;

	protected StaticActorCompWeapon m_compWeapon;

	protected StaticActorCompEquip m_compEquip;

	protected IStaticActorCompBasic m_compBasic;

	protected StaticActorCompStargazing m_compStargazing;

	protected StaticActorCompAchievement m_compAchievement;

	protected StaticActorCompEventDispatcher m_compEventDispatcher;

	protected IStaticActorCompInnerPower m_compInnerPower;

	protected IStaticActorCompFetterGroup m_compFetterGroup;

	protected IStaticActorCompDivineWeapon m_compDivineWeapon;

	protected StaticActorCompStarCrystal m_compStarCrystal;

	protected StaticActorCompItemUse m_compItemUse;

	protected IStaticActorCompCondition m_compCondition;

	protected ICommonActorCompTopLevelPropsFix m_compTopLevelPropsFix;

	protected CommonActorCompCharacterCostFix m_compSouShenCostPropsFix;

	protected ICommonActorCompGodDemon m_compGodDemonCommon;

	private IGamePlayerActorEnv _0024Ijb;

	private IStaticActorCharacterDCProvider _0024jjb;

	protected List<ICommonActorComp> m_comps = new List<ICommonActorComp>();

	private IPropertiesCalculaterPool _0024Jjb;

	private StaticActorSourceFromType _0024kjb;

	private static readonly StaticActorBuilder _0024Kjb = new StaticActorBuilder();

	public static StaticActorBuilder Builder => _0024Kjb;

	protected StaticActor(CharacterInfo p1, IGamePlayerActorEnv p2, IStaticActorCharacterDCProvider p3, IPropertiesCalculaterPool p4, StaticActorSourceFromType p5)
	{
		m_charInfo = p1;
		_0024fjb = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		_0024Ijb = p2;
		_0024jjb = p3;
		_0024Jjb = p4;
		_0024kjb = p5;
	}

	private void _0024POB()
	{
		_0024gjb = new CommonActorCompPropertiesEntry(this);
		_0024Gjb = new CommonActorCompBasePropertiesEntry(this);
		_0024hjb = new CommonActorCompWeaponPropertiesEntry(this);
		_0024Hjb = new CommonActorCompPropertiesCalc(this);
		_0024ijb = _0024Hjb;
		m_compBufContainerCommon = new CommonActorCompBufContainer(this);
		m_compBasicCommon = new CommonActorCompBasic(this, _0024jjb._0024Wod());
		m_compEquipCommon = _0024FnD();
		m_compWeaponCommon = _0024fnD();
		m_compTalentCommon = new CommonActorCompTalent(this);
		m_compSkillCommon = new CommonActorCompSkill(this, _0024fjb.InitNormalSkillId, _0024jjb._0024cOd());
		m_compPassiveSkillCommon = new CommonActorCompPassiveSkill(this);
		m_compStargazingCommon = _0024HnD();
		m_compBattlePowerCommon = new CommonActorCompBattlePower(this, _0024jjb._0024Yod());
		m_compInnerPowerCommon = _0024EnD();
		m_compFetterGroupCommon = _0024gnD();
		m_compStarCrystalCommon = _0024inD();
		m_compDivineWeaponCommon = _0024GnD();
		m_compShieldCommon = new CommonActorCompShield(this, _0024jjb._0024Wod());
		m_compFaBaoCommon = new CommonActorCompFaBaoFake();
		m_compExtraProperties = new CommonActorCompExtraProperties(this);
		m_compGodDemonCommon = _0024hnD();
		m_compBasic = new StaticActorCompBasic(this, _0024jjb._0024COd());
		m_compSkill = new StaticActorCompSkill(this, _0024jjb._0024cOd());
		m_compWeapon = new StaticActorCompWeapon(this, _0024jjb._0024DOd());
		m_compEquip = new StaticActorCompEquip(this, _0024jjb._0024dOd());
		m_compStargazing = new StaticActorCompStargazing(this, _0024jjb._0024bOd());
		m_compAchievement = new StaticActorCompAchievement(this, _0024jjb._0024BOd(), _0024kjb);
		m_compEventDispatcher = new StaticActorCompEventDispatcher(this);
		m_compInnerPower = new StaticActorCompInnerPower(this, _0024jjb._0024eOd());
		m_compFetterGroup = new StaticActorCompFetterGroup(this, _0024jjb._0024EOd());
		m_compStarCrystal = new StaticActorCompStarCrystal(this, _0024jjb._0024FOd());
		m_compDivineWeapon = new StaticActorCompDivineWeapon(this, _0024jjb._0024fOd());
		m_compItemUse = new StaticActorCompItemUse(this);
		m_compCondition = new StaticActorCompCondition(this);
		m_comps.Add(_0024gjb);
		m_comps.Add(_0024Gjb);
		m_comps.Add(_0024hjb);
		m_comps.Add(_0024Hjb);
		m_comps.Add(_0024ijb);
		m_comps.Add(m_compBufContainerCommon);
		m_comps.Add(m_compBasicCommon);
		m_comps.Add(m_compEquipCommon);
		m_comps.Add(m_compWeaponCommon);
		m_comps.Add(m_compTalentCommon);
		m_comps.Add(m_compSkillCommon);
		m_comps.Add(m_compPassiveSkillCommon);
		m_comps.Add(m_compStargazingCommon);
		m_comps.Add(m_compSkill);
		m_comps.Add(m_compWeapon);
		m_comps.Add(m_compEquip);
		m_comps.Add(m_compBasic);
		m_comps.Add(m_compStargazing);
		m_comps.Add(m_compAchievement);
		m_comps.Add(m_compEventDispatcher);
		m_comps.Add(m_compBattlePowerCommon);
		m_comps.Add(m_compInnerPowerCommon);
		m_comps.Add(m_compInnerPower);
		m_comps.Add(m_compFetterGroupCommon);
		m_comps.Add(m_compFetterGroup);
		m_comps.Add(m_compStarCrystalCommon);
		m_comps.Add(m_compStarCrystal);
		m_comps.Add(m_compDivineWeapon);
		m_comps.Add(m_compDivineWeaponCommon);
		m_comps.Add(m_compItemUse);
		m_comps.Add(m_compShieldCommon);
		m_comps.Add(m_compCondition);
		m_comps.Add(m_compExtraProperties);
		m_comps.Add(m_compGodDemonCommon);
		if (m_charInfo.TopLevelFixPropGroupIdRT > 0)
		{
			m_compTopLevelPropsFix = new CommonActorTopLevelPropsFix(this, m_charInfo.TopLevelFixPropGroupIdRT);
			m_comps.Add(m_compTopLevelPropsFix);
		}
		if (m_charInfo.SouShenCostPropsFixRT > 0)
		{
			m_compSouShenCostPropsFix = new CommonActorCompCharacterCostFix(this);
			m_comps.Add(m_compSouShenCostPropsFix);
		}
	}

	public void _0024QMD()
	{
		foreach (ICommonActorComp comp in m_comps)
		{
			if (comp is CommonActorCompBase commonActorCompBase)
			{
				commonActorCompBase._0024koC();
			}
			else
			{
				_0024Ijb._0024POd(comp.GetType().FullName + " is not CommonActorCompBase");
			}
		}
	}

	public bool _0024qOB()
	{
		_0024POB();
		foreach (ICommonActorComp comp in m_comps)
		{
			if (!comp._0024BoC())
			{
				_0024Ijb._0024qOd("Comp:{0} Init Error", comp.GetType());
				return false;
			}
		}
		foreach (ICommonActorComp comp2 in m_comps)
		{
			if (!comp2._0024coC())
			{
				_0024Ijb._0024qOd("Comp:{0} Init Error", comp2.GetType());
				return false;
			}
		}
		m_compBattlePowerCommon._0024SoE();
		if (m_compSouShenCostPropsFix != null)
		{
			m_compSouShenCostPropsFix._0024Pv(m_charInfo.SouShenCostPropsFixRT);
		}
		return true;
	}

	protected bool _0024QOB()
	{
		int p = _0024IJC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p) != null;
	}

	protected ICommonActorCompInnerPower _0024EnD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompInnerPower(this, _0024jjb._0024zod());
		}
		if (_0024rOB())
		{
			return new CommonActorCompInnerPowerFakeForSixSkillPoint(this, _0024jjb._0024zod());
		}
		if (_0024ROB())
		{
			return new CommonActorCompInnerPower4SkillEffectPreview(this, _0024jjb._0024zod(), _0024IJC());
		}
		return new CommonActorCompInnerPowerFake(this);
	}

	protected ICommonActorCompWeapon _0024fnD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompWeapon(this, _0024jjb._0024Xod());
		}
		return new CommonActorCompWeaponFake(this);
	}

	protected ICommonActorCompEquip _0024FnD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompEquip(this, _0024jjb._0024xod());
		}
		return new CommonActorCompEquipFake(this);
	}

	protected ICommonActorCompFetterGroup _0024gnD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompFetterGroup(this, _0024jjb._0024Zod());
		}
		return new CommonActorCompFetterGroupFake(this);
	}

	protected ICommonActorCompDivineWeapon _0024GnD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompDivineWeapon(this, _0024jjb._0024AOd());
		}
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected ICommonActorCompGodDemon _0024hnD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompGodDemon(this, _0024jjb._0024gOd());
		}
		if (_0024fjb.GodDemonSlotInfoID != 0 && ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(_0024fjb.GodDemonSlotInfoID) != null)
		{
			return new CommonActorCompGodDemonNpc(this);
		}
		return new CommonActorCompGodDemonFake();
	}

	protected ICommonActorCompStargazing _0024HnD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompStargazing(this, _0024jjb._0024yod());
		}
		return new CommonActorCompStargazingFake(this);
	}

	protected ICommonActorCompStarCrystal _0024inD()
	{
		if (_0024QOB())
		{
			return new CommonActorCompStarCrystal(this, _0024jjb._0024aOd());
		}
		return new CommonActorCompStarCrystalFake(this);
	}

	public CharInstanceInfo _0024OMD()
	{
		return InstanceTransformer._0024Stb(m_compBasic._0024Rmd(), m_compWeaponCommon._0024njC(), m_compEquipCommon._0024SoC(), _0024kjb);
	}

	public CharSimpleInfo _0024pMD()
	{
		CharSimpleInfo charSimpleInfo = new CharSimpleInfo
		{
			CharId = m_compBasicCommon._0024IJC(),
			SkinId = _0024JJC(),
			CharLevel = m_compBasicCommon._0024WgC(),
			Star = m_compBasicCommon._0024xgC(),
			BattlePower = _0024AKC(),
			TalentSkillId = _0024xpC()
		};
		charSimpleInfo.SelectedActiveSkillIds.AddRange(_0024giC());
		charSimpleInfo.SelectedPassiveSkillIds.AddRange(_0024JiC());
		charSimpleInfo.Property = new Property
		{
			HpMaxBase = (int)(long)_0024XOC(),
			PhysicDefendBase = (int)(long)_0024YOC(),
			MagicDefendBase = (int)(long)_0024ZOC(),
			AttackBase = (int)(long)_0024yOC(),
			SpiritBase = (int)(long)_0024zOC(),
			CriticalRateBase = (int)(long)_0024apC(),
			HpMax = (int)(long)_0024vpC(),
			PhysicDefend = (int)(long)_0024ogC(),
			MagicDefend = (int)(long)_0024pgC(),
			Attack = (int)(long)GetAttack(),
			Spirit = (int)(long)GetSpirit(),
			CriticalRate = (int)(long)_0024rgC()
		};
		charSimpleInfo.WeaponInstanceInfo = InstanceTransformer._0024ttb(_0024JNd(), m_compWeaponCommon._0024njC());
		foreach (CharacterEquipInfo item in _0024gMd())
		{
			CharacterEquipType equipType = item.EquipType;
			if (!charSimpleInfo.EquipInfos.ContainsKey(equipType))
			{
				charSimpleInfo.EquipInfos.Add(equipType, item);
			}
		}
		charSimpleInfo.CharInstanceStarCrystalInfo = _0024UOB();
		charSimpleInfo.DivineWeaponSimpleInfo = _0024uOB();
		charSimpleInfo.HaveInnerForceArcaneSkill = _0024OiC();
		charSimpleInfo.GodDemonInfo = _0024vOB();
		return charSimpleInfo;
	}

	public CharSimplestInfo _0024PMD()
	{
		return new CharSimplestInfo
		{
			CharId = _0024IJC(),
			BattlePower = _0024AKC(),
			WeaponGrade = _0024NjC(),
			SkinId = _0024JJC(),
			Star = _0024xgC()
		};
	}

	public IStaticActor _0024rMD()
	{
		CharacterInfo p = m_compBasic._0024Rmd()._0024QGb();
		SoulItemInfo[] array = _0024jjb._0024Xod()._0024zSC();
		SoulItemInfo[] array2 = new SoulItemInfo[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array2[i] = array[i]._0024fid() as SoulItemInfo;
			}
		}
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024jjb._0024xod()._0024GSC())
		{
			dictionary.set_Item(item.Key, (item.Value == null) ? null : (item.Value._0024fid() as InstanceBagItem));
		}
		StaticActorCharacterDCProvider p2 = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(p, array2, dictionary));
		IPropertiesCalculaterPool p3 = PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true);
		return Builder._0024VOB(p, _0024Ijb, p2, p3, _0024kjb);
	}

	public StaticActorSourceFromType _0024qMD()
	{
		return _0024kjb;
	}

	public void _0024yOd(string p1, params object[] p2)
	{
		string text = string.Format(p1, p2);
		_0024Ijb._0024pOd("{0} {1}", _0024TOB(), text);
	}

	public void _0024YOd(string p1, params object[] p2)
	{
		string text = string.Format(p1, p2);
		_0024Ijb._0024POd("{0} {1}", _0024TOB(), text);
	}

	public void _0024zOd(string p1, params object[] p2)
	{
		string text = string.Format(p1, p2);
		_0024Ijb._0024qOd("{0} {1}", _0024TOB(), text);
	}

	public void _0024nnd(ConfigDataShenlinjindanInfo p1)
	{
		m_compItemUse._0024nnd(p1);
	}

	public bool _0024Nnd(ConfigDataShenlinjindanInfo p1, out int p2)
	{
		return m_compItemUse._0024Nnd(p1, out p2);
	}

	public bool _0024ond(ConfigDataShenlinjindanInfo p1)
	{
		return m_compItemUse._0024ond(p1);
	}

	private bool _0024rOB()
	{
		return _0024kjb == StaticActorSourceFromType.FengShen;
	}

	private bool _0024ROB()
	{
		return BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview;
	}

	private IActorCompPropertiesCalc _0024jnD()
	{
		return _0024Hjb;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024SHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jnD
		return this._0024jnD();
	}

	private IActorCompPropertiesCalc _0024JnD()
	{
		return _0024ijb;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024CgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JnD
		return this._0024JnD();
	}

	private ICommonActorCompBufContainer _0024knD()
	{
		return m_compBufContainerCommon;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024tHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $knD
		return this._0024knD();
	}

	private ICommonActorCompEquip _0024KnD()
	{
		return m_compEquipCommon;
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024THd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KnD
		return this._0024KnD();
	}

	private ICommonActorCompWeapon _0024lnD()
	{
		return m_compWeaponCommon;
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024uHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lnD
		return this._0024lnD();
	}

	private ICommonActorCompBasic _0024LnD()
	{
		return m_compBasicCommon;
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024UHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LnD
		return this._0024LnD();
	}

	private ICommonActorCompPropertiesEntry _0024mnD()
	{
		return _0024gjb;
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024vHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mnD
		return this._0024mnD();
	}

	public ICommonActorTalent _0024XFC()
	{
		return m_compTalentCommon;
	}

	private ICommonActorCompBasePropertiesEntry _0024MnD()
	{
		return _0024Gjb;
	}

	ICommonActorCompBasePropertiesEntry IStaticActorCompOwner._0024QOd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MnD
		return this._0024MnD();
	}

	private ICommonActorCompSkill _0024nnD()
	{
		return m_compSkillCommon;
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024VHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nnD
		return this._0024nnD();
	}

	private ICommonActorCompPassiveSkill _0024NnD()
	{
		return m_compPassiveSkillCommon;
	}

	ICommonActorCompPassiveSkill ICommonActorCompOwner._0024YFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NnD
		return this._0024NnD();
	}

	private ICommonActorCompStargazing _0024onD()
	{
		return m_compStargazingCommon;
	}

	ICommonActorCompStargazing ICommonActorCompOwner._0024zFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $onD
		return this._0024onD();
	}

	public ICommonActorCompBattlePower _0024ZFC()
	{
		return m_compBattlePowerCommon;
	}

	public ICommonActorCompInnerPower _0024agC()
	{
		return m_compInnerPowerCommon;
	}

	public ICommonActorCompFetterGroup _0024AgC()
	{
		return m_compFetterGroupCommon;
	}

	public ICommonActorCompStarCrystal _0024JgC()
	{
		return m_compStarCrystalCommon;
	}

	public ICommonActorCompShield _0024kgC()
	{
		return m_compShieldCommon;
	}

	public ICommonActorCompFaBao _0024KgC()
	{
		return m_compFaBaoCommon;
	}

	public ICommonActorCompExtraProperties _0024lgC()
	{
		return m_compExtraProperties;
	}

	public IPropertiesCalculaterPool _0024bgC()
	{
		if (_0024Jjb != null)
		{
			return _0024Jjb;
		}
		return new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal();
	}

	public ICommonActorCompDivineWeapon _0024BgC()
	{
		return m_compDivineWeaponCommon;
	}

	public IStaticActorCompAchievement _0024rOd()
	{
		return m_compAchievement;
	}

	public IStaticActorCompStargazing _0024ROd()
	{
		return m_compStargazing;
	}

	public IStaticActorCompStarCrystal _0024sOd()
	{
		return m_compStarCrystal;
	}

	private IStaticActorCompEventDispatcher _0024OnD()
	{
		return m_compEventDispatcher;
	}

	IStaticActorCompEventDispatcher IStaticActorCompOwner._0024SOd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OnD
		return this._0024OnD();
	}

	private IStaticActorCompBasic _0024pnD()
	{
		return m_compBasic;
	}

	IStaticActorCompBasic IStaticActorCompOwner._0024tOd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pnD
		return this._0024pnD();
	}

	private IStaticActorCompSkill _0024PnD()
	{
		return m_compSkill;
	}

	IStaticActorCompSkill IStaticActorCompOwner._0024TOd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PnD
		return this._0024PnD();
	}

	public IStaticActorCompFetterGroup _0024uOd()
	{
		return m_compFetterGroup;
	}

	public IStaticActorCompWeapon _0024UOd()
	{
		return m_compWeapon;
	}

	public IStaticActorCompDivineWeapon _0024vOd()
	{
		return m_compDivineWeapon;
	}

	public IStaticActorCompInnerPower _0024VOd()
	{
		return m_compInnerPower;
	}

	public IStaticActorCompEquip _0024wOd()
	{
		return m_compEquip;
	}

	public IStaticActorCompCondition _0024WOd()
	{
		return m_compCondition;
	}

	public ICommonActorCompGodDemon _0024LgC()
	{
		return m_compGodDemonCommon;
	}

	public IGamePlayerActorEnv _0024xOd()
	{
		return _0024Ijb;
	}

	public IStaticActorEnv _0024XOd()
	{
		return this;
	}

	public Fix64 _0024vpC()
	{
		return _0024gjb._0024vpC();
	}

	public Fix64 GetAttack()
	{
		return _0024gjb.GetAttack();
	}

	public Fix64 GetSpirit()
	{
		return _0024gjb.GetSpirit();
	}

	public Fix64 _0024ngC()
	{
		return _0024gjb._0024ngC();
	}

	public Fix64 _0024NgC()
	{
		return _0024gjb._0024NgC();
	}

	public Fix64 _0024ogC()
	{
		return _0024gjb._0024ogC();
	}

	public Fix64 _0024OgC()
	{
		return _0024gjb._0024OgC();
	}

	public Fix64 _0024pgC()
	{
		return _0024gjb._0024pgC();
	}

	public Fix64 _0024PgC()
	{
		return _0024gjb._0024PgC();
	}

	public Fix64 _0024qgC()
	{
		return _0024gjb._0024qgC();
	}

	public Fix64 _0024QgC()
	{
		return _0024gjb._0024QgC();
	}

	public Fix64 _0024rgC()
	{
		return _0024gjb._0024rgC();
	}

	public Fix64 _0024RgC()
	{
		return _0024gjb._0024RgC();
	}

	public Fix64 _0024sgC()
	{
		return _0024gjb._0024sgC();
	}

	public Fix64 _0024SgC()
	{
		return _0024gjb._0024SgC();
	}

	public int _0024tgC()
	{
		return _0024gjb._0024tgC();
	}

	public int _0024TgC()
	{
		return _0024gjb._0024TgC();
	}

	public int _0024ugC()
	{
		return _0024gjb._0024ugC();
	}

	public Fix64 _0024EPC()
	{
		return _0024hjb._0024EPC();
	}

	public Fix64 _0024fPC()
	{
		return _0024hjb._0024fPC();
	}

	public Fix64 _0024FPC()
	{
		return _0024hjb._0024FPC();
	}

	public Fix64 _0024gPC()
	{
		return _0024hjb._0024gPC();
	}

	public Fix64 _0024GPC()
	{
		return _0024hjb._0024GPC();
	}

	public Fix64 _0024hPC()
	{
		return _0024hjb._0024hPC();
	}

	public int _0024NjC()
	{
		return m_compWeapon._0024lNd();
	}

	public bool _0024CNd(int p1, out int p2)
	{
		return m_compWeapon._0024CNd(p1, out p2);
	}

	public bool _0024dNd(int p1, ref int p2, out int p3)
	{
		return m_compWeapon._0024dNd(p1, ref p2, out p3);
	}

	public bool _0024DNd(WeaponOutSideEnhanceInfo p1)
	{
		return m_compWeapon._0024DNd(p1);
	}

	public WeaponOutSideEnhanceInfo _0024eNd()
	{
		return m_compWeapon._0024eNd();
	}

	public bool _0024ENd(out int p1)
	{
		return m_compWeapon._0024ENd(out p1);
	}

	public void _0024fNd()
	{
		m_compWeapon._0024fNd();
	}

	public bool _0024FNd(SoulItemInfo p1, int p2, out int p3)
	{
		return m_compWeapon._0024FNd(p1, p2, out p3);
	}

	public bool _0024gNd(SoulItemInfo p1, int p2, out int p3)
	{
		return m_compWeapon._0024gNd(p1, p2, out p3);
	}

	public bool _0024GNd(SoulItemInfo p1, int p2, out int p3)
	{
		return m_compWeapon._0024GNd(p1, p2, out p3);
	}

	public bool _0024hNd(long p1, out int p2)
	{
		return m_compWeapon._0024hNd(p1, out p2);
	}

	public bool _0024HNd(long p1, out int p2)
	{
		return m_compWeapon._0024HNd(p1, out p2);
	}

	public void _0024LjC(SoulItemInfo p1)
	{
		m_compWeaponCommon._0024LjC(p1);
	}

	public void _0024mjC()
	{
		m_compWeaponCommon._0024mjC();
	}

	public int _0024MjC()
	{
		return m_compWeaponCommon._0024MjC();
	}

	public SoulItemInfo[] _0024njC()
	{
		return m_compWeaponCommon._0024njC();
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024iNd()
	{
		return m_compWeapon._0024iNd();
	}

	public long _0024INd(int p1)
	{
		return m_compWeapon._0024INd(p1);
	}

	public WeaponSlotStatus _0024jNd(int p1)
	{
		return m_compWeapon._0024jNd(p1);
	}

	public WeaponInfo _0024JNd()
	{
		return m_compWeapon._0024JNd();
	}

	public int _0024kNd(long p1)
	{
		return m_compWeapon._0024kNd(p1);
	}

	public ConfigDataWeaponGradeInfo _0024ojC()
	{
		return m_compWeaponCommon._0024ojC();
	}

	public ConfigDataWeaponGradeInfo _0024OjC(int p1)
	{
		return m_compWeaponCommon._0024OjC(p1);
	}

	public bool _0024pjC()
	{
		return m_compWeaponCommon._0024pjC();
	}

	public List<ItemInfo> _0024KNd(int p1)
	{
		return m_compWeapon._0024KNd(p1);
	}

	public Rarity _0024aGC()
	{
		return m_compBasicCommon._0024aGC();
	}

	public Rarity _0024jJC()
	{
		return m_compBasicCommon._0024jJC();
	}

	public int _0024JJC()
	{
		return m_compBasicCommon._0024JJC();
	}

	public int _0024kJC()
	{
		return m_compBasicCommon._0024kJC();
	}

	public int _0024KJC()
	{
		return m_compBasicCommon._0024KJC();
	}

	public int _0024lJC()
	{
		return m_compBasicCommon._0024lJC();
	}

	public void _0024omd(int p1)
	{
		m_compBasic._0024omd(p1);
	}

	public ConfigDataCharacterInfo _0024Qmd()
	{
		return m_compBasicCommon._0024yNC();
	}

	public void _0024rmd()
	{
		m_compBasic._0024rmd();
	}

	public bool _0024kmd(int p1)
	{
		return m_compBasic._0024kmd(p1);
	}

	public bool _0024Kmd(List<BagItem> p1)
	{
		return m_compBasic._0024Kmd(p1);
	}

	public bool _0024lmd(ItemType p1, int p2, int p3)
	{
		return m_compBasic._0024lmd(p1, p2, p3);
	}

	public int _0024Lmd()
	{
		return m_compBasic._0024Lmd();
	}

	public bool _0024mmd(out int p1)
	{
		return m_compBasic._0024mmd(out p1);
	}

	public void _0024sOB()
	{
		int p = m_compBasicCommon._0024IJC();
		m_compBasic._0024smd();
		m_compAchievement._0024QLd();
		_0024Ijb._0024MOd(p);
	}

	public bool _0024Mmd(int p1, out int p2)
	{
		return m_compBasic._0024Mmd(p1, out p2);
	}

	public bool _0024nmd(int p1, out int p2)
	{
		return m_compBasic._0024nmd(p1, out p2);
	}

	public HashSet<int> _0024Nmd()
	{
		return m_compBasic._0024Nmd();
	}

	public void _0024Omd(int p1)
	{
		m_compBasic._0024Omd(p1);
	}

	public HashSet<int> _0024pmd()
	{
		return m_compBasic._0024pmd();
	}

	public bool _0024Pmd(int p1, out int p2)
	{
		return m_compBasic._0024Pmd(p1, out p2);
	}

	public bool _0024qmd(int p1, out int p2)
	{
		return m_compBasic._0024qmd(p1, out p2);
	}

	public bool _0024DMd(CharacterEquipType p1, out int p2)
	{
		return m_compEquip._0024DMd(p1, out p2);
	}

	public bool _0024eMd(CharacterEquipType p1, out int p2)
	{
		return m_compEquip._0024eMd(p1, out p2);
	}

	public bool _0024EMd(InstanceBagItem p1, out int p2)
	{
		return m_compEquip._0024EMd(p1, out p2);
	}

	public void _0024fMd(InstanceBagItem p1)
	{
		m_compEquip._0024fMd(p1);
	}

	public CharacterEquipInfo _0024FMd(CharacterEquipType p1)
	{
		return m_compEquip._0024FMd(p1);
	}

	public IEnumerable<CharacterEquipInfo> _0024gMd()
	{
		return m_compEquip._0024gMd();
	}

	public InstanceBagItem _0024GMd(CharacterEquipType p1)
	{
		return m_compEquip._0024GMd(p1);
	}

	public bool _0024lMd(int p1, out bool p2)
	{
		return m_compEquip._0024lMd(p1, out p2);
	}

	public bool _0024LMd(int p1, out bool p2, out ConfigDataJewelrySuitInfo p3, out List<int> p4, out bool p5)
	{
		return m_compEquip._0024LMd(p1, out p2, out p3, out p4, out p5);
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024hMd()
	{
		return m_compEquip._0024hMd();
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024HMd(CharacterEquipType p1)
	{
		return m_compEquip._0024HMd(p1);
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024iMd(int p1, CharacterEquipType p2)
	{
		return m_compEquip._0024iMd(p1, p2);
	}

	public bool _0024IMd(CharacterEquipType p1)
	{
		return m_compEquip._0024IMd(p1);
	}

	public int _0024jMd(CharacterEquipType p1)
	{
		return m_compEquip._0024jMd(p1);
	}

	public int _0024JMd(CharacterEquipType p1, int p2)
	{
		return m_compEquip._0024JMd(p1, p2);
	}

	public bool _0024kMd(CharacterEquipType p1, out int p2)
	{
		return m_compEquip._0024kMd(p1, out p2);
	}

	public void _0024KMd(CharacterEquipType p1)
	{
		m_compEquip._0024KMd(p1);
	}

	public int _0024NoC(CharacterEquipType p1)
	{
		return m_compEquipCommon._0024NoC(p1);
	}

	public bool _0024Qnd(bool p1, int p2, out int p3)
	{
		return m_compSkill._0024Qnd(p1, p2, out p3);
	}

	public bool _0024rnd(bool p1, int p2, out int p3)
	{
		return m_compSkill._0024rnd(p1, p2, out p3);
	}

	public void _0024Rnd()
	{
		m_compSkill._0024Rnd();
	}

	public bool _0024Ond(bool p1, int p2, out int p3)
	{
		return m_compSkill._0024Ond(p1, p2, out p3);
	}

	public bool _0024pnd(bool p1, int p2, out int p3)
	{
		return m_compSkill._0024pnd(p1, p2, out p3);
	}

	public bool _0024Pnd(bool p1, int p2, out int p3)
	{
		return m_compSkill._0024Pnd(p1, p2, out p3);
	}

	public bool _0024qnd(bool p1, int p2, out int p3)
	{
		return m_compSkill._0024qnd(p1, p2, out p3);
	}

	public bool _0024snd(int p1)
	{
		return m_compSkill._0024snd(p1);
	}

	public bool _0024Snd(bool p1, int p2, bool p3 = false)
	{
		return m_compSkill._0024Snd(p1, p2, p3);
	}

	public bool _0024tnd(int p1)
	{
		return m_compSkill._0024tnd(p1);
	}

	public bool _0024YHC()
	{
		return m_compSkillCommon._0024YHC();
	}

	public bool _0024zHC(int p1, out int p2)
	{
		if (!m_compSkillCommon._0024zHC(p1, out p2))
		{
			return false;
		}
		if (_0024jnd() < 1.0)
		{
			p2 = 3243;
			return false;
		}
		return true;
	}

	public void _0024ZHC(int p1)
	{
		m_compSkillCommon._0024ZHC(p1);
	}

	public IEnumerable<int> _0024aiC()
	{
		return m_compSkillCommon._0024aiC();
	}

	public Dictionary<int, int> _0024AiC()
	{
		return m_compSkillCommon._0024AiC();
	}

	public Fix64 _0024XOC()
	{
		return _0024Gjb._0024XOC();
	}

	public Fix64 _0024yOC()
	{
		return _0024Gjb._0024yOC();
	}

	public Fix64 _0024YOC()
	{
		return _0024Gjb._0024YOC();
	}

	public Fix64 _0024zOC()
	{
		return _0024Gjb._0024zOC();
	}

	public Fix64 _0024ZOC()
	{
		return _0024Gjb._0024ZOC();
	}

	public Fix64 _0024apC()
	{
		return _0024Gjb._0024apC();
	}

	public SkillFormType _0024Tnd(int p1)
	{
		return m_compSkill._0024Tnd(p1);
	}

	public SkillFormType _0024und(int p1)
	{
		return m_compSkill._0024und(p1);
	}

	public ConfigDataSkillRangeInfo _0024Und()
	{
		return m_compSkill._0024Und();
	}

	public void _0024fmd(int p1, GameFunctionType p2)
	{
		m_compBasic._0024fmd(p1, p2);
	}

	public int _0024Fmd()
	{
		return m_compBasic._0024Fmd();
	}

	public void _0024gmd(int p1)
	{
		m_compBasic._0024gmd(p1);
	}

	public void _0024Gmd(GameFunctionType p1)
	{
		m_compBasic._0024Gmd(p1);
	}

	public void _0024hmd(int p1, GameFunctionType p2)
	{
		m_compBasic._0024hmd(p1, p2);
	}

	public bool _0024Hmd()
	{
		return m_compBasic._0024Hmd();
	}

	public bool _0024imd(out int p1)
	{
		return m_compBasic._0024imd(out p1);
	}

	public bool _0024Imd(out int p1)
	{
		return m_compBasic._0024Imd(out p1);
	}

	public ItemInfo _0024jmd()
	{
		return m_compBasic._0024jmd();
	}

	public ItemInfo _0024Jmd()
	{
		return m_compBasic._0024Jmd();
	}

	public bool _0024TLd(int p1, out int p2)
	{
		return m_compStargazing._0024TLd(p1, out p2);
	}

	public bool _0024uLd(int p1, bool p2 = false)
	{
		return m_compStargazing._0024uLd(p1, p2);
	}

	public bool _0024ULd(int p1)
	{
		return m_compStargazing._0024ULd(p1);
	}

	public bool _0024vLd(int p1, int p2, out int p3)
	{
		return m_compStargazing._0024vLd(p1, p2, out p3);
	}

	public ConfigDataCharacterStargazingLevelInfo _0024VLd(int p1, int p2)
	{
		return m_compStargazing._0024VLd(p1, p2);
	}

	public int _0024wLd(int p1)
	{
		return m_compStargazing._0024wLd(p1);
	}

	public bool _0024WLd(out int p1)
	{
		return m_compStargazing._0024WLd(out p1);
	}

	public void _0024xLd()
	{
		m_compStargazing._0024xLd();
	}

	public int _0024XLd()
	{
		return m_compStargazing._0024XLd();
	}

	public int _0024yLd()
	{
		return m_compStargazing._0024yLd();
	}

	public bool _0024YLd(int p1, out int p2)
	{
		return m_compStargazing._0024YLd(p1, out p2);
	}

	public bool _0024zLd(int p1)
	{
		return m_compStargazing._0024zLd(p1);
	}

	public void _0024ZLd(int p1)
	{
		m_compStargazing._0024ZLd(p1);
	}

	public bool _0024amd(out int p1)
	{
		return m_compStargazing._0024amd(out p1);
	}

	public bool _0024Amd(int p1, out int p2)
	{
		return m_compStargazing._0024Amd(p1, out p2);
	}

	public bool _0024bmd(int p1, bool p2 = false)
	{
		return m_compStargazing._0024bmd(p1, p2);
	}

	public void _0024Bmd(int p1)
	{
		m_compStargazing._0024Bmd(p1);
	}

	public bool _0024cmd(int p1, int p2, out int p3)
	{
		return m_compStargazing._0024cmd(p1, p2, out p3);
	}

	public int _0024Cmd(int p1)
	{
		return m_compStargazing._0024Cmd(p1);
	}

	public bool _0024dmd(int p1)
	{
		return m_compStargazing._0024dmd(p1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024cOC()
	{
		return m_compStargazingCommon._0024cOC();
	}

	public CharacterStargazingStepInfo _0024COC(int p1)
	{
		return m_compStargazingCommon._0024COC(p1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024dOC()
	{
		return m_compStargazingCommon._0024dOC();
	}

	public CharacterStargazingStepInfo _0024DOC(int p1)
	{
		return m_compStargazingCommon._0024DOC(p1);
	}

	public CharacterStargazingStepInfo _0024eOC()
	{
		return m_compStargazingCommon._0024eOC();
	}

	public int _0024EOC()
	{
		return m_compStargazingCommon._0024EOC();
	}

	public int _0024fOC()
	{
		return m_compStargazingCommon._0024fOC();
	}

	public void _0024KLd(int p1)
	{
		m_compAchievement._0024KLd(p1);
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024lLd()
	{
		return m_compAchievement._0024lLd();
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024LLd(CharacterAchievementType p1)
	{
		return m_compAchievement._0024LLd(p1);
	}

	public ILBStaticActorProcessingAchievement _0024mLd(int p1)
	{
		return m_compAchievement._0024mLd(p1);
	}

	public void _0024MLd()
	{
		m_compAchievement._0024MLd();
	}

	public bool _0024nLd(int p1)
	{
		return m_compAchievement._0024nLd(p1);
	}

	public int _0024NLd()
	{
		return m_compAchievement._0024NLd();
	}

	public void _0024oLd(int p1, GameFunctionType p2, string p3)
	{
		m_compAchievement._0024oLd(p1, p2, p3);
	}

	public bool _0024OLd(int p1, int p2 = 0)
	{
		return m_compAchievement._0024OLd(p1, p2);
	}

	public bool _0024pLd(int p1)
	{
		return m_compAchievement._0024pLd(p1);
	}

	public bool _0024PLd()
	{
		return m_compAchievement._0024PLd();
	}

	public bool _0024qLd(int p1)
	{
		return m_compAchievement._0024qLd(p1);
	}

	public bool _0024VpC()
	{
		return m_compShieldCommon._0024VpC();
	}

	public int _0024wpC()
	{
		return m_compShieldCommon._0024wpC();
	}

	public string _0024SOB(PropertiesId p1)
	{
		return ((CommonActorCompPropertiesCalc)_0024Hjb)._0024aV(p1);
	}

	public int _0024fiC()
	{
		return m_compSkillCommon._0024fiC();
	}

	public int _0024xpC()
	{
		return m_compSkillCommon._0024xpC();
	}

	public IEnumerable<int> _0024giC()
	{
		return m_compSkillCommon._0024giC();
	}

	public void _0024GiC(int p1)
	{
		m_compSkillCommon._0024GiC(p1);
	}

	public void _0024hiC(List<int> p1)
	{
		m_compSkillCommon._0024hiC(p1);
	}

	public void _0024HiC(int p1)
	{
		m_compSkillCommon._0024HiC(p1);
	}

	public void _0024iiC(List<int> p1)
	{
		m_compSkillCommon._0024iiC(p1);
	}

	public IEnumerable<int> _0024IiC(bool p1 = false)
	{
		return m_compSkillCommon._0024IiC(p1);
	}

	public void _0024jiC(int p1, int p2)
	{
		m_compSkillCommon._0024jiC(p1, p2);
	}

	public IEnumerable<int> _0024JiC()
	{
		return m_compSkillCommon._0024JiC();
	}

	public void _0024kiC(int p1)
	{
		m_compSkillCommon._0024kiC(p1);
	}

	public void _0024KiC(List<int> p1)
	{
		m_compSkillCommon._0024KiC(p1);
	}

	public void _0024liC(int p1)
	{
		m_compSkillCommon._0024liC(p1);
	}

	public void _0024LiC(List<int> p1)
	{
		m_compSkillCommon._0024LiC(p1);
	}

	public void _0024miC(int p1, int p2)
	{
		m_compSkillCommon._0024miC(p1, p2);
	}

	public IEnumerable<int> _0024MiC(bool p1 = false)
	{
		return m_compSkillCommon._0024MiC(p1);
	}

	public bool _0024niC(bool p1, int p2, out int p3)
	{
		return m_compSkillCommon._0024niC(p1, p2, out p3);
	}

	public int _0024NiC()
	{
		return m_compSkillCommon._0024NiC();
	}

	public bool _0024oiC(bool p1, int p2, out int p3)
	{
		return m_compSkillCommon._0024oiC(p1, p2, out p3);
	}

	public bool _0024OiC()
	{
		return m_compSkillCommon._0024OiC();
	}

	public int _0024tOB()
	{
		return 6;
	}

	public void _0024MMd(Action p1)
	{
		m_compEventDispatcher._0024MMd(p1);
	}

	public void _0024nMd(Action p1)
	{
		m_compEventDispatcher._0024nMd(p1);
	}

	public void _0024NMd(Action<int, int, int> p1)
	{
		m_compEventDispatcher._0024NMd(p1);
	}

	public void _0024oMd(Action<int, int, int> p1)
	{
		m_compEventDispatcher._0024oMd(p1);
	}

	public void _0024OMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024OMd(p1);
	}

	public void _0024pMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024pMd(p1);
	}

	public void _0024PMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024PMd(p1);
	}

	public void _0024qMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024qMd(p1);
	}

	public void _0024QMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024QMd(p1);
	}

	public void _0024rMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024rMd(p1);
	}

	public void _0024RMd(Action<int> p1)
	{
		m_compEventDispatcher._0024RMd(p1);
	}

	public void _0024sMd(Action<int> p1)
	{
		m_compEventDispatcher._0024sMd(p1);
	}

	public void _0024SMd(Action<int> p1)
	{
		m_compEventDispatcher._0024SMd(p1);
	}

	public void _0024tMd(Action<int> p1)
	{
		m_compEventDispatcher._0024tMd(p1);
	}

	public void _0024TMd(Action<int, int, int> p1)
	{
		m_compEventDispatcher._0024TMd(p1);
	}

	public void _0024uMd(Action<int, int, int> p1)
	{
		m_compEventDispatcher._0024uMd(p1);
	}

	public void _0024UMd(Action<int, int, int> p1)
	{
		m_compEventDispatcher._0024UMd(p1);
	}

	public void _0024vMd(Action<int, int, int> p1)
	{
		m_compEventDispatcher._0024vMd(p1);
	}

	public void _0024VMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024VMd(p1);
	}

	public void _0024wMd(Action<int, int> p1)
	{
		m_compEventDispatcher._0024wMd(p1);
	}

	public string _0024TOB()
	{
		if (_0024Fjb == null)
		{
			_0024Fjb = $"CharId:{((_0024fjb != null) ? _0024fjb.ID : 0)}";
		}
		return _0024Fjb;
	}

	public int _0024IJC()
	{
		return m_compBasicCommon._0024IJC();
	}

	public int _0024WgC()
	{
		return m_compBasicCommon._0024WgC();
	}

	public int _0024xgC()
	{
		return m_compBasicCommon._0024xgC();
	}

	public int _0024ZOd()
	{
		return m_compWeaponCommon._0024MjC();
	}

	public bool _0024apd(int p1)
	{
		foreach (CharacterEquipInstanceInfo item in m_compEquipCommon._0024ooC())
		{
			if (item.m_section < p1)
			{
				return false;
			}
		}
		return true;
	}

	public long _0024bpd(StatisticalDataType p1, int p2)
	{
		return _0024Ijb._0024kOd(p1, p2);
	}

	public void _0024Bpd(StatisticalDataType p1, long p2)
	{
		_0024Ijb._0024KOd(p1, p2);
	}

	public void _0024cpd(StatisticalDataType p1, int p2, long p3)
	{
		_0024Ijb._0024lOd(p1, p2, p3);
	}

	public long _0024Cpd(CharStatisticalDataType p1)
	{
		return _0024Ijb._0024IOd(_0024IJC(), p1);
	}

	public long _0024dpd(CharStatisticalDataType p1, int p2)
	{
		return _0024Ijb._0024jOd(_0024IJC(), p1, p2);
	}

	public void _0024Dpd(int p1, CharStatisticalDataType p2, long p3)
	{
		_0024Ijb._0024LOd(p1, p2, p3);
	}

	public void _0024epd(int p1, CharStatisticalDataType p2, int p3, long p4)
	{
		_0024Ijb._0024mOd(p1, p2, p3, p4);
	}

	public int _0024tKC()
	{
		return m_compInnerPowerCommon._0024tKC();
	}

	public List<int> _0024TKC()
	{
		return m_compInnerPowerCommon._0024TKC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024UKC()
	{
		return m_compInnerPowerCommon._0024UKC();
	}

	public bool _0024vKC()
	{
		return m_compInnerPowerCommon._0024vKC();
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024VKC(int p1)
	{
		return m_compInnerPowerCommon._0024VKC(p1);
	}

	public bool _0024wKC()
	{
		return m_compInnerPowerCommon._0024wKC();
	}

	public bool _0024uKC()
	{
		return m_compInnerPowerCommon._0024uKC();
	}

	public ActorSign _0024XgC()
	{
		return m_compBasicCommon._0024XgC();
	}

	public EthnicType _0024ygC()
	{
		return m_compBasicCommon._0024ygC();
	}

	public List<CliqueType> _0024YgC()
	{
		return m_compBasicCommon._0024YgC();
	}

	public ActorGender _0024zgC()
	{
		return m_compBasicCommon._0024zgC();
	}

	public CareerType _0024ZgC()
	{
		return m_compBasicCommon._0024ZgC();
	}

	public int _0024AKC()
	{
		return m_compBattlePowerCommon._0024AKC();
	}

	public void _0024bKC()
	{
		m_compBattlePowerCommon._0024bKC();
	}

	public bool _0024Tmd()
	{
		return m_compDivineWeapon._0024Tmd();
	}

	public ConfigDataDivineWeaponInfo _0024wmd()
	{
		return m_compDivineWeapon._0024wmd();
	}

	public bool _0024umd(DivineWeaponEnhanceGroupType p1, int p2, out int p3, bool p4 = true)
	{
		return m_compDivineWeapon._0024umd(p1, p2, out p3, p4);
	}

	public bool _0024Umd(DivineWeaponEnhanceGroupType p1, int p2, out int p3)
	{
		return m_compDivineWeapon._0024Umd(p1, p2, out p3);
	}

	public void _0024vmd(int p1, int p2)
	{
		m_compDivineWeapon._0024vmd(p1, p2);
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024Vmd(int p1)
	{
		return m_compDivineWeapon._0024Vmd(p1);
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024Wmd(DivineWeaponEnhanceGroupType p1, int p2)
	{
		return m_compDivineWeapon._0024Wmd(p1, p2);
	}

	public bool _0024xmd(int p1, out int p2)
	{
		return m_compDivineWeapon._0024xmd(p1, out p2);
	}

	public bool _0024Xmd(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
		return m_compDivineWeapon._0024Xmd(p1);
	}

	public bool _0024ymd()
	{
		return m_compDivineWeapon._0024ymd();
	}

	public bool _0024Ymd(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
		return m_compDivineWeapon._0024Ymd(p1);
	}

	public bool _0024zmd()
	{
		return m_compDivineWeapon._0024zmd();
	}

	public bool _0024Zmd(int p1)
	{
		return m_compDivineWeapon._0024Zmd(p1);
	}

	public CharacterDivineWeaponInfo _0024aMd()
	{
		return m_compDivineWeapon._0024aMd();
	}

	public bool _0024AMd(DivineWeaponEnhanceGroupType p1, int p2)
	{
		return m_compDivineWeapon._0024AMd(p1, p2);
	}

	public bool _0024bMd()
	{
		return m_compDivineWeapon._0024bMd();
	}

	public CharDivineWeaponSimpleInfo _0024uOB()
	{
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = new CharDivineWeaponSimpleInfo();
		if (m_compDivineWeapon._0024ymd())
		{
			charDivineWeaponSimpleInfo.SkillUnitId = m_compDivineWeapon._0024wmd().SkillUnitId;
			charDivineWeaponSimpleInfo.SkillUnitLevel = m_compDivineWeaponCommon._0024ApC();
			foreach (KeyValuePair<int, bool> item in m_compDivineWeapon._0024dMd())
			{
				if (item.Value)
				{
					charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Add(item.Key);
				}
			}
		}
		return charDivineWeaponSimpleInfo;
	}

	public CharInstanceStarCrystalInfo _0024UOB()
	{
		return InstanceTransformer._0024utb(_0024Xnd());
	}

	public CharInstanceGodDemonRefInfo _0024vOB()
	{
		return m_compGodDemonCommon._0024fpC();
	}

	public void _0024BMd(DivineWeaponEnhanceGroupType p1, int p2, int p3)
	{
		m_compDivineWeapon._0024BMd(p1, p2, p3);
	}

	public void _0024cMd()
	{
		m_compDivineWeapon._0024cMd();
	}

	public void _0024CMd(int p1)
	{
		m_compDivineWeapon._0024CMd(p1);
	}

	public int _0024ApC()
	{
		return m_compDivineWeaponCommon._0024ApC();
	}

	public CharacterInnerForceInfo _0024Cnd()
	{
		return m_compInnerPower._0024Cnd();
	}

	public InnerForceRefinedInfo _0024dnd()
	{
		return m_compInnerPower._0024dnd();
	}

	public bool _0024Dnd(out int p1)
	{
		return m_compInnerPower._0024Dnd(out p1);
	}

	public void _0024end(InnerForceRefinedInfo p1)
	{
		m_compInnerPower._0024end(p1);
	}

	public bool _0024End(int p1, out int p2)
	{
		return m_compInnerPower._0024End(p1, out p2);
	}

	public void _0024fnd(int p1, bool p2)
	{
		m_compInnerPower._0024fnd(p1, p2);
	}

	public int _0024Fnd()
	{
		return m_compInnerPower._0024Fnd();
	}

	public bool _0024gnd(int p1, out int p2)
	{
		return m_compInnerPower._0024gnd(p1, out p2);
	}

	public List<ItemInfo> _0024Gnd(int p1)
	{
		return m_compInnerPower._0024Gnd(p1);
	}

	public void _0024hnd(int p1)
	{
		m_compInnerPower._0024hnd(p1);
	}

	public void _0024Hnd(int p1, out int p2, out int p3)
	{
		m_compInnerPower._0024Hnd(p1, out p2, out p3);
	}

	public bool _0024ind(int p1, out int p2)
	{
		return m_compInnerPower._0024ind(p1, out p2);
	}

	public void _0024Ind(int p1)
	{
		m_compInnerPower._0024Ind(p1);
	}

	public double _0024jnd()
	{
		return m_compInnerPower._0024jnd();
	}

	public ConfigDataInnerForceRefinedTemplateStageInfo _0024Jnd()
	{
		return m_compInnerPower._0024Jnd();
	}

	public bool _0024knd(int p1, out bool p2)
	{
		return m_compInnerPower._0024knd(p1, out p2);
	}

	public bool _0024Knd(int p1, out int p2)
	{
		return m_compInnerPower._0024Knd(p1, out p2);
	}

	public void _0024lnd(bool p1)
	{
		m_compInnerPower._0024lnd(p1);
	}

	public void _0024Lnd(int p1, int p2, int p3)
	{
		m_compInnerPower._0024Lnd(p1, p2, p3);
	}

	public void _0024mnd(bool p1, int p2)
	{
		m_compInnerPower._0024mnd(p1, p2);
	}

	public int _0024xMd(InnerPowerBranch p1)
	{
		return m_compInnerPower._0024xMd(p1);
	}

	public int _0024XMd(InnerPowerBranch p1)
	{
		return m_compInnerPower._0024XMd(p1);
	}

	public long _0024Apd(StatisticalDataType p1)
	{
		return _0024Ijb._0024JOd(p1);
	}

	public ConfigDataInnerPowerUnitInfo _0024yMd(InnerPowerBranch p1)
	{
		return m_compInnerPower._0024yMd(p1);
	}

	public bool _0024YMd(InnerPowerBranch p1, out int p2, int p3 = -1)
	{
		return m_compInnerPower._0024YMd(p1, out p2);
	}

	public bool _0024zMd(InnerPowerBranch p1, out int p2)
	{
		return m_compInnerPower._0024zMd(p1, out p2);
	}

	public IEnumerable<ItemInfo> _0024ZMd(InnerPowerBranch p1, int p2 = -1)
	{
		return m_compInnerPower._0024ZMd(p1, p2);
	}

	public int _0024and(InnerPowerBranch p1)
	{
		return m_compInnerPower._0024and(p1);
	}

	public int _0024And()
	{
		return m_compInnerPower._0024And();
	}

	public bool _0024bnd()
	{
		return m_compInnerPower._0024bnd();
	}

	public int _0024Bnd(int p1)
	{
		return m_compInnerPower._0024Bnd(p1);
	}

	public List<int> _0024cnd(InnerPowerBranch p1, int p2)
	{
		return m_compInnerPower._0024cnd(p1, p2);
	}

	public void _0024WMd(int p1, FettersConditionType p2, int p3)
	{
		m_compFetterGroup._0024WMd(p1, p2, p3);
	}

	public Dictionary<int, int> _0024cPC()
	{
		return m_compStarCrystalCommon._0024cPC();
	}

	public int _0024CPC(int p1)
	{
		return m_compStarCrystalCommon._0024CPC(p1);
	}

	public int _0024dPC()
	{
		return m_compStarCrystalCommon._0024dPC();
	}

	public bool _0024Vnd(int p1, out int p2, out int p3)
	{
		return m_compStarCrystal._0024Vnd(p1, out p2, out p3);
	}

	public bool _0024xnd(int p1, out int p2, out int p3)
	{
		return m_compStarCrystal._0024xnd(p1, out p2, out p3);
	}

	public CharacterStarCrystalInfo _0024Xnd()
	{
		return m_compStarCrystal._0024Xnd();
	}

	public bool _0024vnd(int p1, out int p2)
	{
		return m_compStarCrystal._0024vnd(p1, out p2);
	}

	public bool _0024wnd(int p1, int p2, out int p3)
	{
		return m_compStarCrystal._0024wnd(p1, p2, out p3);
	}

	public bool _0024Wnd(int p1, out int p2)
	{
		return m_compStarCrystal._0024Wnd(p1, out p2);
	}

	public bool _0024ynd(int p1, int p2, out int p3)
	{
		return m_compStarCrystal._0024ynd(p1, p2, out p3);
	}

	public int _0024Ynd(int p1)
	{
		return m_compStarCrystal._0024Ynd(p1);
	}

	public bool _0024BNd(int p1, CharacterStarCrystalCondenseLog p2, out int p3)
	{
		return m_compStarCrystal._0024BNd(p1, p2, out p3);
	}

	public CharacterStarCrystalCondenseLog _0024cNd(int p1)
	{
		return m_compStarCrystal._0024cNd(p1);
	}

	public bool _0024znd(int p1, int p2, out int p3)
	{
		return m_compStarCrystal._0024znd(p1, p2, out p3);
	}

	public int _0024Znd(int p1)
	{
		return m_compStarCrystal._0024Znd(p1);
	}

	public Dictionary<PropertiesId, int> _0024aNd()
	{
		return m_compStarCrystal._0024aNd();
	}

	public bool _0024ANd(int p1, int p2, out int p3)
	{
		return m_compStarCrystal._0024ANd(p1, p2, out p3);
	}

	public void _0024bNd(int p1)
	{
		m_compStarCrystal._0024bNd(p1);
	}

	public int GetCharacterId()
	{
		return _0024IJC();
	}

	public Dictionary<InnerPowerBranch, int> GetBranch2Level()
	{
		return m_compInnerPowerCommon.GetBranch2Level();
	}

	public int GetWeaponId()
	{
		return m_compWeapon._0024JNd().WeaponId;
	}

	public int GetWeaponCurGrade()
	{
		return _0024NjC();
	}

	public IEnumerable<int> GetInnerForceArcaneSkills(bool p1)
	{
		return m_compInnerPowerCommon.GetInnerForceArcaneSkills(p1);
	}

	public bool IsInnerForcePointReachMax()
	{
		return _0024vKC();
	}

	public bool _0024tmd(List<CharConditionInfo> p1, out int p2)
	{
		return m_compCondition._0024tmd(p1, out p2);
	}

	public bool _0024QjC()
	{
		return m_compGodDemonCommon._0024QjC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024rjC()
	{
		return m_compGodDemonCommon._0024rjC();
	}

	public bool _0024RjC(bool p1, int p2, out int p3)
	{
		return m_compGodDemonCommon._0024RjC(p1, p2, out p3);
	}

	public int _0024sjC(bool p1, int p2)
	{
		return m_compGodDemonCommon._0024sjC(p1, p2);
	}

	public int _0024SjC(bool p1, int p2)
	{
		return m_compGodDemonCommon._0024SjC(p1, p2);
	}

	public bool _0024tjC(bool p1, out ActorSign p2)
	{
		return m_compGodDemonCommon._0024tjC(p1, out p2);
	}

	public int _0024TjC(bool p1, List<int> p2 = null)
	{
		return m_compGodDemonCommon._0024TjC(p1, p2);
	}

	public int _0024ujC(bool p1, List<int> p2, ActorSign p3)
	{
		return m_compGodDemonCommon._0024ujC(p1, p2, p3);
	}

	public List<int> _0024UjC(bool p1)
	{
		return m_compGodDemonCommon._0024UjC(p1);
	}

	public List<int> _0024vjC(bool p1)
	{
		return m_compGodDemonCommon._0024vjC(p1);
	}

	public void _0024CIe(bool p1, ActorSign? p2, int? p3, Dictionary<ActorSign, int> p4 = null, int? p5 = null)
	{
		m_compGodDemonCommon._0024CIe(p1, p2, p3, p4, p5);
	}

	public bool _0024wjC(bool p1, int p2, int p3, int p4, out int p5)
	{
		return m_compGodDemonCommon._0024wjC(p1, p2, p3, p4, out p5);
	}

	public int _0024WjC(bool p1, int p2, int p3, int p4)
	{
		return m_compGodDemonCommon._0024WjC(p1, p2, p3, p4);
	}

	public void _0024xjC(int p1)
	{
		m_compGodDemonCommon._0024xjC(p1);
	}

	public IEnumerable<int> _0024XjC()
	{
		return m_compGodDemonCommon._0024XjC();
	}

	public int _0024yjC(int p1, int p2, out int p3)
	{
		return m_compGodDemonCommon._0024yjC(p1, p2, out p3);
	}
}
