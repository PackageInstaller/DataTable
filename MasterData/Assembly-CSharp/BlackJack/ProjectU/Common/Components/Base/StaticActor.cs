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

		public IStaticActor _0024snB(CharacterInfo _1, IGamePlayerActorEnv _1, IStaticActorCharacterDCProvider _1, IPropertiesCalculaterPool _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			StaticActor staticActor = new StaticActor(_1, _1, _1, _1, _1);
			if (staticActor._0024InB())
			{
				return staticActor;
			}
			_1._0024ljd("StaticActorBuilder::Build fail");
			return null;
		}

		public IStaticActor _0024SnB(int _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024jgb(_1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024snB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024tnB(int _1, int _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024Jgb(_1, _1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024snB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024TnB(int _1, int _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024kgb(_1, _1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024snB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024unB(int _1, int _1, bool _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024kgb(_1, _1, _1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024snB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024UnB(CharInstanceInfo _1, Action<CharacterInfo> _1 = null, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			IStaticActor result = null;
			CharacterInfo characterInfo = CharacterInfo._0024Kgb(_1);
			if (characterInfo != null)
			{
				SoulItemInfo[] soulItemInfos = _1.m_weapon.SoulItemInfos;
				Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
				foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
				{
					dictionary.set_Item(equip.m_equipType, equip.m_scrollInfo);
				}
				StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(characterInfo, soulItemInfos, dictionary);
				if (_1 != null)
				{
					staticActorCharacterDataContainer._0024Mrb(_1);
				}
				StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
				PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
				result = _0024snB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
			}
			return result;
		}

		public IStaticActor _0024vnB(SoulItemInfo[] _1, Dictionary<CharacterEquipType, InstanceBagItem> _1, CharacterInfo _1, Action<CharacterInfo> _1 = null, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(_1, _1, _1);
			if (_1 != null)
			{
				staticActorCharacterDataContainer._0024Mrb(_1);
			}
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			return _0024snB(_1, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024VnB(int _1, int _1, int _1)
		{
			CharacterInfo characterInfo = CharacterInfo._0024kgb(_1, _1);
			int skillEffectByCharId = ConfigDataLoader.Instance.GetSkillEffectByCharId(_1);
			characterInfo.CurrentSkillEffectId = skillEffectByCharId;
			characterInfo.InnerPowerInfo = CharacterInnerPowerInfo._0024Ugb(_1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024snB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), StaticActorSourceFromType.Mercenary);
		}
	}

	private readonly ConfigDataCharacterInfo _0024iGb;

	private string _0024IGb;

	protected CharacterInfo m_charInfo;

	private ICommonActorCompPropertiesEntry _0024jGb;

	private ICommonActorCompBasePropertiesEntry _0024JGb;

	private ICommonActorCompWeaponPropertiesEntry _0024kGb;

	private IActorCompPropertiesCalc _0024KGb;

	private IActorCompPropertiesCalc _0024lGb;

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

	private IGamePlayerActorEnv _0024LGb;

	private IStaticActorCharacterDCProvider _0024mGb;

	protected List<ICommonActorComp> m_comps = new List<ICommonActorComp>();

	private IPropertiesCalculaterPool _0024MGb;

	private StaticActorSourceFromType _0024nGb;

	private static readonly StaticActorBuilder _0024NGb = new StaticActorBuilder();

	public static StaticActorBuilder Builder => _0024NGb;

	protected StaticActor(CharacterInfo _1, IGamePlayerActorEnv _1, IStaticActorCharacterDCProvider _1, IPropertiesCalculaterPool _1, StaticActorSourceFromType _1)
	{
		m_charInfo = _1;
		_0024iGb = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		_0024LGb = _1;
		_0024mGb = _1;
		_0024MGb = _1;
		_0024nGb = _1;
	}

	private void _0024inB()
	{
		_0024jGb = new CommonActorCompPropertiesEntry(this);
		_0024JGb = new CommonActorCompBasePropertiesEntry(this);
		_0024kGb = new CommonActorCompWeaponPropertiesEntry(this);
		_0024KGb = new CommonActorCompPropertiesCalc(this);
		_0024lGb = _0024KGb;
		m_compBufContainerCommon = new CommonActorCompBufContainer(this);
		m_compBasicCommon = new CommonActorCompBasic(this, _0024mGb._0024RId());
		m_compEquipCommon = _0024KnB();
		m_compWeaponCommon = _0024knB();
		m_compTalentCommon = new CommonActorCompTalent(this);
		m_compSkillCommon = new CommonActorCompSkill(this, _0024iGb.InitNormalSkillId, _0024mGb._0024xId());
		m_compPassiveSkillCommon = new CommonActorCompPassiveSkill(this);
		m_compStargazingCommon = _0024MnB();
		m_compBattlePowerCommon = new CommonActorCompBattlePower(this, _0024mGb._0024TId());
		m_compInnerPowerCommon = _0024JnB();
		m_compFetterGroupCommon = _0024lnB();
		m_compStarCrystalCommon = _0024nnB();
		m_compDivineWeaponCommon = _0024LnB();
		m_compShieldCommon = new CommonActorCompShield(this, _0024mGb._0024RId());
		m_compFaBaoCommon = new CommonActorCompFaBaoFake();
		m_compExtraProperties = new CommonActorCompExtraProperties(this);
		m_compGodDemonCommon = _0024mnB();
		m_compBasic = new StaticActorCompBasic(this, _0024mGb._0024XId());
		m_compSkill = new StaticActorCompSkill(this, _0024mGb._0024xId());
		m_compWeapon = new StaticActorCompWeapon(this, _0024mGb._0024YId());
		m_compEquip = new StaticActorCompEquip(this, _0024mGb._0024yId());
		m_compStargazing = new StaticActorCompStargazing(this, _0024mGb._0024wId());
		m_compAchievement = new StaticActorCompAchievement(this, _0024mGb._0024WId(), _0024nGb);
		m_compEventDispatcher = new StaticActorCompEventDispatcher(this);
		m_compInnerPower = new StaticActorCompInnerPower(this, _0024mGb._0024zId());
		m_compFetterGroup = new StaticActorCompFetterGroup(this, _0024mGb._0024ZId());
		m_compStarCrystal = new StaticActorCompStarCrystal(this, _0024mGb._0024Ajd());
		m_compDivineWeapon = new StaticActorCompDivineWeapon(this, _0024mGb._0024ajd());
		m_compItemUse = new StaticActorCompItemUse(this);
		m_compCondition = new StaticActorCompCondition(this);
		m_comps.Add(_0024jGb);
		m_comps.Add(_0024JGb);
		m_comps.Add(_0024kGb);
		m_comps.Add(_0024KGb);
		m_comps.Add(_0024lGb);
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

	public void _0024qGD()
	{
		foreach (ICommonActorComp comp in m_comps)
		{
			if (comp is CommonActorCompBase commonActorCompBase)
			{
				commonActorCompBase._0024pIC();
			}
			else
			{
				_0024LGb._0024Kjd(comp.GetType().FullName + " is not CommonActorCompBase");
			}
		}
	}

	public bool _0024InB()
	{
		_0024inB();
		foreach (ICommonActorComp comp in m_comps)
		{
			if (!comp._0024GIC())
			{
				_0024LGb._0024ljd("Comp:{0} Init Error", comp.GetType());
				return false;
			}
		}
		foreach (ICommonActorComp comp2 in m_comps)
		{
			if (!comp2._0024hIC())
			{
				_0024LGb._0024ljd("Comp:{0} Init Error", comp2.GetType());
				return false;
			}
		}
		m_compBattlePowerCommon._0024KFE();
		if (m_compSouShenCostPropsFix != null)
		{
			m_compSouShenCostPropsFix._0024Ov(m_charInfo.SouShenCostPropsFixRT);
		}
		return true;
	}

	protected bool _0024jnB()
	{
		int num = _0024QeC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num) != null;
	}

	protected ICommonActorCompInnerPower _0024JnB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompInnerPower(this, _0024mGb._0024uId());
		}
		if (_0024NnB())
		{
			return new CommonActorCompInnerPowerFakeForSixSkillPoint(this, _0024mGb._0024uId());
		}
		if (_0024onB())
		{
			return new CommonActorCompInnerPower4SkillEffectPreview(this, _0024mGb._0024uId(), _0024QeC());
		}
		return new CommonActorCompInnerPowerFake(this);
	}

	protected ICommonActorCompWeapon _0024knB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompWeapon(this, _0024mGb._0024SId());
		}
		return new CommonActorCompWeaponFake(this);
	}

	protected ICommonActorCompEquip _0024KnB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompEquip(this, _0024mGb._0024sId());
		}
		return new CommonActorCompEquipFake(this);
	}

	protected ICommonActorCompFetterGroup _0024lnB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompFetterGroup(this, _0024mGb._0024UId());
		}
		return new CommonActorCompFetterGroupFake(this);
	}

	protected ICommonActorCompDivineWeapon _0024LnB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompDivineWeapon(this, _0024mGb._0024VId());
		}
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected ICommonActorCompGodDemon _0024mnB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompGodDemon(this, _0024mGb._0024bjd());
		}
		if (_0024iGb.GodDemonSlotInfoID != 0 && ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(_0024iGb.GodDemonSlotInfoID) != null)
		{
			return new CommonActorCompGodDemonNpc(this);
		}
		return new CommonActorCompGodDemonFake();
	}

	protected ICommonActorCompStargazing _0024MnB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompStargazing(this, _0024mGb._0024tId());
		}
		return new CommonActorCompStargazingFake(this);
	}

	protected ICommonActorCompStarCrystal _0024nnB()
	{
		if (_0024jnB())
		{
			return new CommonActorCompStarCrystal(this, _0024mGb._0024vId());
		}
		return new CommonActorCompStarCrystalFake(this);
	}

	public CharInstanceInfo _0024oGD()
	{
		return InstanceTransformer._0024GSb(m_compBasic._0024nGd(), m_compWeaponCommon._0024VDC(), m_compEquipCommon._0024XIC(), _0024nGb);
	}

	public CharSimpleInfo _0024OGD()
	{
		CharSimpleInfo charSimpleInfo = new CharSimpleInfo
		{
			CharId = m_compBasicCommon._0024QeC(),
			SkinId = _0024ReC(),
			CharLevel = m_compBasicCommon._0024fbC(),
			Star = m_compBasicCommon._0024FbC(),
			BattlePower = _0024GfC(),
			TalentSkillId = _0024ckC()
		};
		charSimpleInfo.SelectedActiveSkillIds.AddRange(_0024OCC());
		charSimpleInfo.SelectedPassiveSkillIds.AddRange(_0024sCC());
		charSimpleInfo.Property = new Property
		{
			HpMaxBase = (int)(long)_0024CJC(),
			PhysicDefendBase = (int)(long)_0024DJC(),
			MagicDefendBase = (int)(long)_0024EJC(),
			AttackBase = (int)(long)_0024dJC(),
			SpiritBase = (int)(long)_0024eJC(),
			CriticalRateBase = (int)(long)_0024fJC(),
			HpMax = (int)(long)_0024akC(),
			PhysicDefend = (int)(long)_0024WAC(),
			MagicDefend = (int)(long)_0024XAC(),
			Attack = (int)(long)GetAttack(),
			Spirit = (int)(long)GetSpirit(),
			CriticalRate = (int)(long)_0024ZAC()
		};
		charSimpleInfo.WeaponInstanceInfo = InstanceTransformer._0024hSb(_0024fid(), m_compWeaponCommon._0024VDC());
		foreach (CharacterEquipInfo item in _0024Bhd())
		{
			CharacterEquipType equipType = item.EquipType;
			if (!charSimpleInfo.EquipInfos.ContainsKey(equipType))
			{
				charSimpleInfo.EquipInfos.Add(equipType, item);
			}
		}
		charSimpleInfo.CharInstanceStarCrystalInfo = _0024rnB();
		charSimpleInfo.DivineWeaponSimpleInfo = _0024QnB();
		charSimpleInfo.HaveInnerForceArcaneSkill = _0024xCC();
		charSimpleInfo.GodDemonInfo = _0024RnB();
		return charSimpleInfo;
	}

	public CharSimplestInfo _0024pGD()
	{
		return new CharSimplestInfo
		{
			CharId = _0024QeC(),
			BattlePower = _0024GfC(),
			WeaponGrade = _0024wDC(),
			SkinId = _0024ReC(),
			Star = _0024FbC()
		};
	}

	public IStaticActor _0024QGD()
	{
		CharacterInfo characterInfo = m_compBasic._0024nGd()._0024igb();
		SoulItemInfo[] array = _0024mGb._0024SId()._0024DNC();
		SoulItemInfo[] array2 = new SoulItemInfo[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array2[i] = array[i]._0024bCd() as SoulItemInfo;
			}
		}
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024mGb._0024sId()._0024lnC())
		{
			dictionary.set_Item(item.Key, (item.Value == null) ? null : (item.Value._0024bCd() as InstanceBagItem));
		}
		StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, array2, dictionary));
		IPropertiesCalculaterPool propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		return Builder._0024snB(characterInfo, _0024LGb, staticActorCharacterDCProvider, propertiesCalculaterPool, _0024nGb);
	}

	public StaticActorSourceFromType _0024PGD()
	{
		return _0024nGb;
	}

	public void _0024tjd(string _1, params object[] _1)
	{
		string text = string.Format(_1, _1);
		_0024LGb._0024kjd("{0} {1}", _0024qnB(), text);
	}

	public void _0024Tjd(string _1, params object[] _1)
	{
		string text = string.Format(_1, _1);
		_0024LGb._0024Kjd("{0} {1}", _0024qnB(), text);
	}

	public void _0024ujd(string _1, params object[] _1)
	{
		string text = string.Format(_1, _1);
		_0024LGb._0024ljd("{0} {1}", _0024qnB(), text);
	}

	public void _0024IHd(ConfigDataShenlinjindanInfo _1)
	{
		m_compItemUse._0024IHd(_1);
	}

	public bool _0024jHd(ConfigDataShenlinjindanInfo _1, out int _1)
	{
		return m_compItemUse._0024jHd(_1, out _1);
	}

	public bool _0024JHd(ConfigDataShenlinjindanInfo _1)
	{
		return m_compItemUse._0024JHd(_1);
	}

	private bool _0024NnB()
	{
		return _0024nGb == StaticActorSourceFromType.FengShen;
	}

	private bool _0024onB()
	{
		return BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview;
	}

	private IActorCompPropertiesCalc _0024rGD()
	{
		return _0024KGb;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024Ocd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rGD
		return this._0024rGD();
	}

	private IActorCompPropertiesCalc _0024RGD()
	{
		return _0024lGb;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024lAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RGD
		return this._0024RGD();
	}

	private ICommonActorCompBufContainer _0024sGD()
	{
		return m_compBufContainerCommon;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024pcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sGD
		return this._0024sGD();
	}

	private ICommonActorCompEquip _0024SGD()
	{
		return m_compEquipCommon;
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024Pcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SGD
		return this._0024SGD();
	}

	private ICommonActorCompWeapon _0024tGD()
	{
		return m_compWeaponCommon;
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024qcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tGD
		return this._0024tGD();
	}

	private ICommonActorCompBasic _0024TGD()
	{
		return m_compBasicCommon;
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024Qcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TGD
		return this._0024TGD();
	}

	private ICommonActorCompPropertiesEntry _0024uGD()
	{
		return _0024jGb;
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024rcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uGD
		return this._0024uGD();
	}

	public ICommonActorTalent _0024gAC()
	{
		return m_compTalentCommon;
	}

	private ICommonActorCompBasePropertiesEntry _0024UGD()
	{
		return _0024JGb;
	}

	ICommonActorCompBasePropertiesEntry IStaticActorCompOwner._0024Ljd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UGD
		return this._0024UGD();
	}

	private ICommonActorCompSkill _0024vGD()
	{
		return m_compSkillCommon;
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024Rcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vGD
		return this._0024vGD();
	}

	private ICommonActorCompPassiveSkill _0024VGD()
	{
		return m_compPassiveSkillCommon;
	}

	ICommonActorCompPassiveSkill ICommonActorCompOwner._0024hAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VGD
		return this._0024VGD();
	}

	private ICommonActorCompStargazing _0024wGD()
	{
		return m_compStargazingCommon;
	}

	ICommonActorCompStargazing ICommonActorCompOwner._0024HAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wGD
		return this._0024wGD();
	}

	public ICommonActorCompBattlePower _0024iAC()
	{
		return m_compBattlePowerCommon;
	}

	public ICommonActorCompInnerPower _0024IAC()
	{
		return m_compInnerPowerCommon;
	}

	public ICommonActorCompFetterGroup _0024jAC()
	{
		return m_compFetterGroupCommon;
	}

	public ICommonActorCompStarCrystal _0024sAC()
	{
		return m_compStarCrystalCommon;
	}

	public ICommonActorCompShield _0024SAC()
	{
		return m_compShieldCommon;
	}

	public ICommonActorCompFaBao _0024tAC()
	{
		return m_compFaBaoCommon;
	}

	public ICommonActorCompExtraProperties _0024TAC()
	{
		return m_compExtraProperties;
	}

	public IPropertiesCalculaterPool _0024JAC()
	{
		if (_0024MGb != null)
		{
			return _0024MGb;
		}
		return new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal();
	}

	public ICommonActorCompDivineWeapon _0024kAC()
	{
		return m_compDivineWeaponCommon;
	}

	public IStaticActorCompAchievement _0024mjd()
	{
		return m_compAchievement;
	}

	public IStaticActorCompStargazing _0024Mjd()
	{
		return m_compStargazing;
	}

	public IStaticActorCompStarCrystal _0024njd()
	{
		return m_compStarCrystal;
	}

	private IStaticActorCompEventDispatcher _0024WGD()
	{
		return m_compEventDispatcher;
	}

	IStaticActorCompEventDispatcher IStaticActorCompOwner._0024Njd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WGD
		return this._0024WGD();
	}

	private IStaticActorCompBasic _0024xGD()
	{
		return m_compBasic;
	}

	IStaticActorCompBasic IStaticActorCompOwner._0024ojd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xGD
		return this._0024xGD();
	}

	private IStaticActorCompSkill _0024XGD()
	{
		return m_compSkill;
	}

	IStaticActorCompSkill IStaticActorCompOwner._0024Ojd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XGD
		return this._0024XGD();
	}

	public IStaticActorCompFetterGroup _0024pjd()
	{
		return m_compFetterGroup;
	}

	public IStaticActorCompWeapon _0024Pjd()
	{
		return m_compWeapon;
	}

	public IStaticActorCompDivineWeapon _0024qjd()
	{
		return m_compDivineWeapon;
	}

	public IStaticActorCompInnerPower _0024Qjd()
	{
		return m_compInnerPower;
	}

	public IStaticActorCompEquip _0024rjd()
	{
		return m_compEquip;
	}

	public IStaticActorCompCondition _0024Rjd()
	{
		return m_compCondition;
	}

	public ICommonActorCompGodDemon _0024uAC()
	{
		return m_compGodDemonCommon;
	}

	public IGamePlayerActorEnv _0024sjd()
	{
		return _0024LGb;
	}

	public IStaticActorEnv _0024Sjd()
	{
		return this;
	}

	public Fix64 _0024akC()
	{
		return _0024jGb._0024akC();
	}

	public Fix64 GetAttack()
	{
		return _0024jGb.GetAttack();
	}

	public Fix64 GetSpirit()
	{
		return _0024jGb.GetSpirit();
	}

	public Fix64 _0024VAC()
	{
		return _0024jGb._0024VAC();
	}

	public Fix64 _0024wAC()
	{
		return _0024jGb._0024wAC();
	}

	public Fix64 _0024WAC()
	{
		return _0024jGb._0024WAC();
	}

	public Fix64 _0024xAC()
	{
		return _0024jGb._0024xAC();
	}

	public Fix64 _0024XAC()
	{
		return _0024jGb._0024XAC();
	}

	public Fix64 _0024yAC()
	{
		return _0024jGb._0024yAC();
	}

	public Fix64 _0024YAC()
	{
		return _0024jGb._0024YAC();
	}

	public Fix64 _0024zAC()
	{
		return _0024jGb._0024zAC();
	}

	public Fix64 _0024ZAC()
	{
		return _0024jGb._0024ZAC();
	}

	public Fix64 _0024abC()
	{
		return _0024jGb._0024abC();
	}

	public Fix64 _0024AbC()
	{
		return _0024jGb._0024AbC();
	}

	public Fix64 _0024bbC()
	{
		return _0024jGb._0024bbC();
	}

	public int _0024BbC()
	{
		return _0024jGb._0024BbC();
	}

	public int _0024cbC()
	{
		return _0024jGb._0024cbC();
	}

	public int _0024CbC()
	{
		return _0024jGb._0024CbC();
	}

	public Fix64 _0024JkC()
	{
		return _0024kGb._0024JkC();
	}

	public Fix64 _0024kkC()
	{
		return _0024kGb._0024kkC();
	}

	public Fix64 _0024KkC()
	{
		return _0024kGb._0024KkC();
	}

	public Fix64 _0024lkC()
	{
		return _0024kGb._0024lkC();
	}

	public Fix64 _0024LkC()
	{
		return _0024kGb._0024LkC();
	}

	public Fix64 _0024mkC()
	{
		return _0024kGb._0024mkC();
	}

	public int _0024wDC()
	{
		return m_compWeapon._0024Krb();
	}

	public bool _0024yHd(int _1, out int _1)
	{
		return m_compWeapon._0024yHd(_1, out _1);
	}

	public bool _0024YHd(int _1, ref int _1, out int _1)
	{
		return m_compWeapon._0024YHd(_1, ref _1, out _1);
	}

	public bool _0024zHd(WeaponOutSideEnhanceInfo _1)
	{
		return m_compWeapon._0024zHd(_1);
	}

	public WeaponOutSideEnhanceInfo _0024ZHd()
	{
		return m_compWeapon._0024ZHd();
	}

	public bool _0024aid(out int _1)
	{
		return m_compWeapon._0024aid(out _1);
	}

	public void _0024Aid()
	{
		m_compWeapon._0024Aid();
	}

	public bool _0024bid(SoulItemInfo _1, int _1, out int _1)
	{
		return m_compWeapon._0024bid(_1, _1, out _1);
	}

	public bool _0024Bid(SoulItemInfo _1, int _1, out int _1)
	{
		return m_compWeapon._0024Bid(_1, _1, out _1);
	}

	public bool _0024cid(SoulItemInfo _1, int _1, out int _1)
	{
		return m_compWeapon._0024cid(_1, _1, out _1);
	}

	public bool _0024Cid(long _1, out int _1)
	{
		return m_compWeapon._0024Cid(_1, out _1);
	}

	public bool _0024did(long _1, out int _1)
	{
		return m_compWeapon._0024did(_1, out _1);
	}

	public void _0024uDC(SoulItemInfo _1)
	{
		m_compWeaponCommon._0024uDC(_1);
	}

	public void _0024UDC()
	{
		m_compWeaponCommon._0024UDC();
	}

	public int _0024vDC()
	{
		return m_compWeaponCommon._0024vDC();
	}

	public SoulItemInfo[] _0024VDC()
	{
		return m_compWeaponCommon._0024VDC();
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024Did()
	{
		return m_compWeapon._0024Did();
	}

	public long _0024eid(int _1)
	{
		return m_compWeapon._0024eid(_1);
	}

	public WeaponSlotStatus _0024Eid(int _1)
	{
		return m_compWeapon._0024Eid(_1);
	}

	public WeaponInfo _0024fid()
	{
		return m_compWeapon._0024fid();
	}

	public int _0024Fid(long _1)
	{
		return m_compWeapon._0024Fid(_1);
	}

	public ConfigDataWeaponGradeInfo _0024WDC()
	{
		return m_compWeaponCommon._0024WDC();
	}

	public ConfigDataWeaponGradeInfo _0024xDC(int _1)
	{
		return m_compWeaponCommon._0024xDC(_1);
	}

	public bool _0024XDC()
	{
		return m_compWeaponCommon._0024XDC();
	}

	public List<ItemInfo> _0024gid(int _1)
	{
		return m_compWeapon._0024gid(_1);
	}

	public Rarity _0024IbC()
	{
		return m_compBasicCommon._0024IbC();
	}

	public Rarity _0024reC()
	{
		return m_compBasicCommon._0024reC();
	}

	public int _0024ReC()
	{
		return m_compBasicCommon._0024ReC();
	}

	public int _0024seC()
	{
		return m_compBasicCommon._0024seC();
	}

	public int _0024SeC()
	{
		return m_compBasicCommon._0024SeC();
	}

	public int _0024teC()
	{
		return m_compBasicCommon._0024teC();
	}

	public void _0024JGd(int _1)
	{
		m_compBasic._0024JGd(_1);
	}

	public ConfigDataCharacterInfo _0024mGd()
	{
		return m_compBasicCommon._0024dIC();
	}

	public void _0024MGd()
	{
		m_compBasic._0024MGd();
	}

	public bool _0024FGd(int _1)
	{
		return m_compBasic._0024FGd(_1);
	}

	public bool _0024gGd(List<BagItem> _1)
	{
		return m_compBasic._0024gGd(_1);
	}

	public bool _0024GGd(ItemType _1, int _1, int _1)
	{
		return m_compBasic._0024GGd(_1, _1, _1);
	}

	public int _0024hGd()
	{
		return m_compBasic._0024hGd();
	}

	public bool _0024HGd(out int _1)
	{
		return m_compBasic._0024HGd(out _1);
	}

	public void _0024OnB()
	{
		int num = m_compBasicCommon._0024QeC();
		m_compBasic._0024NGd();
		m_compAchievement._0024mgd();
		_0024LGb._0024Hjd(num);
	}

	public bool _0024iGd(int _1, out int _1)
	{
		return m_compBasic._0024iGd(_1, out _1);
	}

	public bool _0024IGd(int _1, out int _1)
	{
		return m_compBasic._0024IGd(_1, out _1);
	}

	public HashSet<int> _0024jGd()
	{
		return m_compBasic._0024jGd();
	}

	public void _0024kGd(int _1)
	{
		m_compBasic._0024kGd(_1);
	}

	public HashSet<int> _0024KGd()
	{
		return m_compBasic._0024KGd();
	}

	public bool _0024lGd(int _1, out int _1)
	{
		return m_compBasic._0024lGd(_1, out _1);
	}

	public bool _0024LGd(int _1, out int _1)
	{
		return m_compBasic._0024LGd(_1, out _1);
	}

	public bool _0024zGd(CharacterEquipType _1, out int _1)
	{
		return m_compEquip._0024zGd(_1, out _1);
	}

	public bool _0024ZGd(CharacterEquipType _1, out int _1)
	{
		return m_compEquip._0024ZGd(_1, out _1);
	}

	public bool _0024ahd(InstanceBagItem _1, out int _1)
	{
		return m_compEquip._0024ahd(_1, out _1);
	}

	public void _0024Ahd(InstanceBagItem _1)
	{
		m_compEquip._0024Ahd(_1);
	}

	public CharacterEquipInfo _0024bhd(CharacterEquipType _1)
	{
		return m_compEquip._0024bhd(_1);
	}

	public IEnumerable<CharacterEquipInfo> _0024Bhd()
	{
		return m_compEquip._0024Bhd();
	}

	public InstanceBagItem _0024chd(CharacterEquipType _1)
	{
		return m_compEquip._0024chd(_1);
	}

	public bool _0024Ghd(int _1, out bool _1)
	{
		return m_compEquip._0024Ghd(_1, out _1);
	}

	public bool _0024hhd(int _1, out bool _1, out ConfigDataJewelrySuitInfo _1, out List<int> _1, out bool _1)
	{
		return m_compEquip._0024hhd(_1, out _1, out _1, out _1, out _1);
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024Chd()
	{
		return m_compEquip._0024Chd();
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024dhd(CharacterEquipType _1)
	{
		return m_compEquip._0024dhd(_1);
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024Dhd(int _1, CharacterEquipType _1)
	{
		return m_compEquip._0024Dhd(_1, _1);
	}

	public bool _0024ehd(CharacterEquipType _1)
	{
		return m_compEquip._0024ehd(_1);
	}

	public int _0024Ehd(CharacterEquipType _1)
	{
		return m_compEquip._0024Ehd(_1);
	}

	public int _0024fhd(CharacterEquipType _1, int _1)
	{
		return m_compEquip._0024fhd(_1, _1);
	}

	public bool _0024Fhd(CharacterEquipType _1, out int _1)
	{
		return m_compEquip._0024Fhd(_1, out _1);
	}

	public void _0024ghd(CharacterEquipType _1)
	{
		m_compEquip._0024ghd(_1);
	}

	public int _0024SIC(CharacterEquipType _1)
	{
		return m_compEquipCommon._0024SIC(_1);
	}

	public bool _0024mHd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024mHd(_1, _1, out _1);
	}

	public bool _0024MHd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024MHd(_1, _1, out _1);
	}

	public void _0024nHd()
	{
		m_compSkill._0024nHd();
	}

	public bool _0024kHd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024kHd(_1, _1, out _1);
	}

	public bool _0024KHd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024KHd(_1, _1, out _1);
	}

	public bool _0024lHd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024lHd(_1, _1, out _1);
	}

	public bool _0024LHd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024LHd(_1, _1, out _1);
	}

	public bool _0024NHd(int _1)
	{
		return m_compSkill._0024NHd(_1);
	}

	public bool _0024oHd(bool _1, int _1, bool _1 = false)
	{
		return m_compSkill._0024oHd(_1, _1, _1);
	}

	public bool _0024OHd(int _1)
	{
		return m_compSkill._0024OHd(_1);
	}

	public bool _0024hCC()
	{
		return m_compSkillCommon._0024hCC();
	}

	public bool _0024HCC(int _1, out int _1)
	{
		if (!m_compSkillCommon._0024HCC(_1, out _1))
		{
			return false;
		}
		if (_0024EHd() < 1.0)
		{
			_1 = 3243;
			return false;
		}
		return true;
	}

	public void _0024iCC(int _1)
	{
		m_compSkillCommon._0024iCC(_1);
	}

	public IEnumerable<int> _0024ICC()
	{
		return m_compSkillCommon._0024ICC();
	}

	public Dictionary<int, int> _0024jCC()
	{
		return m_compSkillCommon._0024jCC();
	}

	public Fix64 _0024CJC()
	{
		return _0024JGb._0024CJC();
	}

	public Fix64 _0024dJC()
	{
		return _0024JGb._0024dJC();
	}

	public Fix64 _0024DJC()
	{
		return _0024JGb._0024DJC();
	}

	public Fix64 _0024eJC()
	{
		return _0024JGb._0024eJC();
	}

	public Fix64 _0024EJC()
	{
		return _0024JGb._0024EJC();
	}

	public Fix64 _0024fJC()
	{
		return _0024JGb._0024fJC();
	}

	public SkillFormType _0024pHd(int _1)
	{
		return m_compSkill._0024pHd(_1);
	}

	public SkillFormType _0024PHd(int _1)
	{
		return m_compSkill._0024PHd(_1);
	}

	public ConfigDataSkillRangeInfo _0024qHd()
	{
		return m_compSkill._0024qHd();
	}

	public void _0024AGd(int _1, GameFunctionType _1)
	{
		m_compBasic._0024AGd(_1, _1);
	}

	public int _0024bGd()
	{
		return m_compBasic._0024bGd();
	}

	public void _0024BGd(int _1)
	{
		m_compBasic._0024BGd(_1);
	}

	public void _0024cGd(GameFunctionType _1)
	{
		m_compBasic._0024cGd(_1);
	}

	public void _0024CGd(int _1, GameFunctionType _1)
	{
		m_compBasic._0024CGd(_1, _1);
	}

	public bool _0024dGd()
	{
		return m_compBasic._0024dGd();
	}

	public bool _0024DGd(out int _1)
	{
		return m_compBasic._0024DGd(out _1);
	}

	public bool _0024eGd(out int _1)
	{
		return m_compBasic._0024eGd(out _1);
	}

	public ItemInfo _0024EGd()
	{
		return m_compBasic._0024EGd();
	}

	public ItemInfo _0024fGd()
	{
		return m_compBasic._0024fGd();
	}

	public bool _0024pgd(int _1, out int _1)
	{
		return m_compStargazing._0024pgd(_1, out _1);
	}

	public bool _0024Pgd(int _1, bool _1 = false)
	{
		return m_compStargazing._0024Pgd(_1, _1);
	}

	public bool _0024qgd(int _1)
	{
		return m_compStargazing._0024qgd(_1);
	}

	public bool _0024Qgd(int _1, int _1, out int _1)
	{
		return m_compStargazing._0024Qgd(_1, _1, out _1);
	}

	public ConfigDataCharacterStargazingLevelInfo _0024rgd(int _1, int _1)
	{
		return m_compStargazing._0024rgd(_1, _1);
	}

	public int _0024Rgd(int _1)
	{
		return m_compStargazing._0024Rgd(_1);
	}

	public bool _0024sgd(out int _1)
	{
		return m_compStargazing._0024sgd(out _1);
	}

	public void _0024Sgd()
	{
		m_compStargazing._0024Sgd();
	}

	public int _0024tgd()
	{
		return m_compStargazing._0024tgd();
	}

	public int _0024Tgd()
	{
		return m_compStargazing._0024Tgd();
	}

	public bool _0024ugd(int _1, out int _1)
	{
		return m_compStargazing._0024ugd(_1, out _1);
	}

	public bool _0024Ugd(int _1)
	{
		return m_compStargazing._0024Ugd(_1);
	}

	public void _0024vgd(int _1)
	{
		m_compStargazing._0024vgd(_1);
	}

	public bool _0024Vgd(out int _1)
	{
		return m_compStargazing._0024Vgd(out _1);
	}

	public bool _0024wgd(int _1, out int _1)
	{
		return m_compStargazing._0024wgd(_1, out _1);
	}

	public bool _0024Wgd(int _1, bool _1 = false)
	{
		return m_compStargazing._0024Wgd(_1, _1);
	}

	public void _0024xgd(int _1)
	{
		m_compStargazing._0024xgd(_1);
	}

	public bool _0024Xgd(int _1, int _1, out int _1)
	{
		return m_compStargazing._0024Xgd(_1, _1, out _1);
	}

	public int _0024ygd(int _1)
	{
		return m_compStargazing._0024ygd(_1);
	}

	public bool _0024Ygd(int _1)
	{
		return m_compStargazing._0024Ygd(_1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024hjC()
	{
		return m_compStargazingCommon._0024hjC();
	}

	public CharacterStargazingStepInfo _0024HjC(int _1)
	{
		return m_compStargazingCommon._0024HjC(_1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024ijC()
	{
		return m_compStargazingCommon._0024ijC();
	}

	public CharacterStargazingStepInfo _0024IjC(int _1)
	{
		return m_compStargazingCommon._0024IjC(_1);
	}

	public CharacterStargazingStepInfo _0024jjC()
	{
		return m_compStargazingCommon._0024jjC();
	}

	public int _0024JjC()
	{
		return m_compStargazingCommon._0024JjC();
	}

	public int _0024kjC()
	{
		return m_compStargazingCommon._0024kjC();
	}

	public void _0024ggd(int _1)
	{
		m_compAchievement._0024ggd(_1);
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024Ggd()
	{
		return m_compAchievement._0024Ggd();
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024hgd(CharacterAchievementType _1)
	{
		return m_compAchievement._0024hgd(_1);
	}

	public ILBStaticActorProcessingAchievement _0024Hgd(int _1)
	{
		return m_compAchievement._0024Hgd(_1);
	}

	public void _0024igd()
	{
		m_compAchievement._0024igd();
	}

	public bool _0024Igd(int _1)
	{
		return m_compAchievement._0024Igd(_1);
	}

	public int _0024jgd()
	{
		return m_compAchievement._0024jgd();
	}

	public void _0024Jgd(int _1, GameFunctionType _1, string _1)
	{
		m_compAchievement._0024Jgd(_1, _1, _1);
	}

	public bool _0024kgd(int _1, int _1 = 0)
	{
		return m_compAchievement._0024kgd(_1, _1);
	}

	public bool _0024Kgd(int _1)
	{
		return m_compAchievement._0024Kgd(_1);
	}

	public bool _0024lgd()
	{
		return m_compAchievement._0024lgd();
	}

	public bool _0024Lgd(int _1)
	{
		return m_compAchievement._0024Lgd(_1);
	}

	public bool _0024AkC()
	{
		return m_compShieldCommon._0024AkC();
	}

	public int _0024bkC()
	{
		return m_compShieldCommon._0024bkC();
	}

	public string _0024pnB(PropertiesId _1)
	{
		return ((CommonActorCompPropertiesCalc)_0024KGb)._0024zv(_1);
	}

	public int _0024NCC()
	{
		return m_compSkillCommon._0024NCC();
	}

	public int _0024ckC()
	{
		return m_compSkillCommon._0024ckC();
	}

	public IEnumerable<int> _0024OCC()
	{
		return m_compSkillCommon._0024OCC();
	}

	public void _0024pCC(int _1)
	{
		m_compSkillCommon._0024pCC(_1);
	}

	public void _0024PCC(List<int> _1)
	{
		m_compSkillCommon._0024PCC(_1);
	}

	public void _0024qCC(int _1)
	{
		m_compSkillCommon._0024qCC(_1);
	}

	public void _0024QCC(List<int> _1)
	{
		m_compSkillCommon._0024QCC(_1);
	}

	public IEnumerable<int> _0024rCC(bool _1 = false)
	{
		return m_compSkillCommon._0024rCC(_1);
	}

	public void _0024RCC(int _1, int _1)
	{
		m_compSkillCommon._0024RCC(_1, _1);
	}

	public IEnumerable<int> _0024sCC()
	{
		return m_compSkillCommon._0024sCC();
	}

	public void _0024SCC(int _1)
	{
		m_compSkillCommon._0024SCC(_1);
	}

	public void _0024tCC(List<int> _1)
	{
		m_compSkillCommon._0024tCC(_1);
	}

	public void _0024TCC(int _1)
	{
		m_compSkillCommon._0024TCC(_1);
	}

	public void _0024uCC(List<int> _1)
	{
		m_compSkillCommon._0024uCC(_1);
	}

	public void _0024UCC(int _1, int _1)
	{
		m_compSkillCommon._0024UCC(_1, _1);
	}

	public IEnumerable<int> _0024vCC(bool _1 = false)
	{
		return m_compSkillCommon._0024vCC(_1);
	}

	public bool _0024VCC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024VCC(_1, _1, out _1);
	}

	public int _0024wCC()
	{
		return m_compSkillCommon._0024wCC();
	}

	public bool _0024WCC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024WCC(_1, _1, out _1);
	}

	public bool _0024xCC()
	{
		return m_compSkillCommon._0024xCC();
	}

	public int _0024PnB()
	{
		return 6;
	}

	public void _0024ihd(Action _1)
	{
		m_compEventDispatcher._0024ihd(_1);
	}

	public void _0024Ihd(Action _1)
	{
		m_compEventDispatcher._0024Ihd(_1);
	}

	public void _0024jhd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024jhd(_1);
	}

	public void _0024Jhd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024Jhd(_1);
	}

	public void _0024khd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024khd(_1);
	}

	public void _0024Khd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024Khd(_1);
	}

	public void _0024lhd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024lhd(_1);
	}

	public void _0024Lhd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024Lhd(_1);
	}

	public void _0024mhd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024mhd(_1);
	}

	public void _0024Mhd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024Mhd(_1);
	}

	public void _0024nhd(Action<int> _1)
	{
		m_compEventDispatcher._0024nhd(_1);
	}

	public void _0024Nhd(Action<int> _1)
	{
		m_compEventDispatcher._0024Nhd(_1);
	}

	public void _0024ohd(Action<int> _1)
	{
		m_compEventDispatcher._0024ohd(_1);
	}

	public void _0024Ohd(Action<int> _1)
	{
		m_compEventDispatcher._0024Ohd(_1);
	}

	public void _0024phd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024phd(_1);
	}

	public void _0024Phd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024Phd(_1);
	}

	public void _0024qhd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024qhd(_1);
	}

	public void _0024Qhd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024Qhd(_1);
	}

	public void _0024rhd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024rhd(_1);
	}

	public void _0024Rhd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024Rhd(_1);
	}

	public string _0024qnB()
	{
		if (_0024IGb == null)
		{
			_0024IGb = $"CharId:{((_0024iGb != null) ? _0024iGb.ID : 0)}";
		}
		return _0024IGb;
	}

	public int _0024QeC()
	{
		return m_compBasicCommon._0024QeC();
	}

	public int _0024fbC()
	{
		return m_compBasicCommon._0024fbC();
	}

	public int _0024FbC()
	{
		return m_compBasicCommon._0024FbC();
	}

	public int _0024Ujd()
	{
		return m_compWeaponCommon._0024vDC();
	}

	public bool _0024vjd(int _1)
	{
		foreach (CharacterEquipInstanceInfo item in m_compEquipCommon._0024tIC())
		{
			if (item.m_section < _1)
			{
				return false;
			}
		}
		return true;
	}

	public long _0024wjd(StatisticalDataType _1, int _1)
	{
		return _0024LGb._0024fjd(_1, _1);
	}

	public void _0024Wjd(StatisticalDataType _1, long _1)
	{
		_0024LGb._0024Fjd(_1, _1);
	}

	public void _0024xjd(StatisticalDataType _1, int _1, long _1)
	{
		_0024LGb._0024gjd(_1, _1, _1);
	}

	public long _0024Xjd(CharStatisticalDataType _1)
	{
		return _0024LGb._0024Djd(_0024QeC(), _1);
	}

	public long _0024yjd(CharStatisticalDataType _1, int _1)
	{
		return _0024LGb._0024ejd(_0024QeC(), _1, _1);
	}

	public void _0024Yjd(int _1, CharStatisticalDataType _1, long _1)
	{
		_0024LGb._0024Gjd(_1, _1, _1);
	}

	public void _0024zjd(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		_0024LGb._0024hjd(_1, _1, _1, _1);
	}

	public int _0024zfC()
	{
		return m_compInnerPowerCommon._0024zfC();
	}

	public List<int> _0024ZfC()
	{
		return m_compInnerPowerCommon._0024ZfC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024AFC()
	{
		return m_compInnerPowerCommon._0024AFC();
	}

	public bool _0024bFC()
	{
		return m_compInnerPowerCommon._0024bFC();
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024BFC(int _1)
	{
		return m_compInnerPowerCommon._0024BFC(_1);
	}

	public bool _0024cFC()
	{
		return m_compInnerPowerCommon._0024cFC();
	}

	public bool _0024aFC()
	{
		return m_compInnerPowerCommon._0024aFC();
	}

	public ActorSign _0024gbC()
	{
		return m_compBasicCommon._0024gbC();
	}

	public EthnicType _0024GbC()
	{
		return m_compBasicCommon._0024GbC();
	}

	public List<CliqueType> _0024hbC()
	{
		return m_compBasicCommon._0024hbC();
	}

	public ActorGender _0024HbC()
	{
		return m_compBasicCommon._0024HbC();
	}

	public CareerType _0024ibC()
	{
		return m_compBasicCommon._0024ibC();
	}

	public int _0024GfC()
	{
		return m_compBattlePowerCommon._0024GfC();
	}

	public void _0024hfC()
	{
		m_compBattlePowerCommon._0024hfC();
	}

	public bool _0024pGd()
	{
		return m_compDivineWeapon._0024pGd();
	}

	public ConfigDataDivineWeaponInfo _0024RGd()
	{
		return m_compDivineWeapon._0024RGd();
	}

	public bool _0024PGd(DivineWeaponEnhanceGroupType _1, int _1, out int _1, bool _1 = true)
	{
		return m_compDivineWeapon._0024PGd(_1, _1, out _1, _1);
	}

	public bool _0024qGd(DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		return m_compDivineWeapon._0024qGd(_1, _1, out _1);
	}

	public void _0024QGd(int _1, int _1)
	{
		m_compDivineWeapon._0024QGd(_1, _1);
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024rGd(int _1)
	{
		return m_compDivineWeapon._0024rGd(_1);
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024sGd(DivineWeaponEnhanceGroupType _1, int _1)
	{
		return m_compDivineWeapon._0024sGd(_1, _1);
	}

	public bool _0024SGd(int _1, out int _1)
	{
		return m_compDivineWeapon._0024SGd(_1, out _1);
	}

	public bool _0024tGd(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		return m_compDivineWeapon._0024tGd(_1);
	}

	public bool _0024TGd()
	{
		return m_compDivineWeapon._0024TGd();
	}

	public bool _0024uGd(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		return m_compDivineWeapon._0024uGd(_1);
	}

	public bool _0024UGd()
	{
		return m_compDivineWeapon._0024UGd();
	}

	public bool _0024vGd(int _1)
	{
		return m_compDivineWeapon._0024vGd(_1);
	}

	public CharacterDivineWeaponInfo _0024VGd()
	{
		return m_compDivineWeapon._0024VGd();
	}

	public bool _0024wGd(DivineWeaponEnhanceGroupType _1, int _1)
	{
		return m_compDivineWeapon._0024wGd(_1, _1);
	}

	public bool _0024WGd()
	{
		return m_compDivineWeapon._0024WGd();
	}

	public CharDivineWeaponSimpleInfo _0024QnB()
	{
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = new CharDivineWeaponSimpleInfo();
		if (m_compDivineWeapon._0024TGd())
		{
			charDivineWeaponSimpleInfo.SkillUnitId = m_compDivineWeapon._0024RGd().SkillUnitId;
			charDivineWeaponSimpleInfo.SkillUnitLevel = m_compDivineWeaponCommon._0024FJC();
			foreach (KeyValuePair<int, bool> item in m_compDivineWeapon._0024YGd())
			{
				if (item.Value)
				{
					charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Add(item.Key);
				}
			}
		}
		return charDivineWeaponSimpleInfo;
	}

	public CharInstanceStarCrystalInfo _0024rnB()
	{
		return InstanceTransformer._0024iSb(_0024tHd());
	}

	public CharInstanceGodDemonRefInfo _0024RnB()
	{
		return m_compGodDemonCommon._0024kJC();
	}

	public void _0024xGd(DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		m_compDivineWeapon._0024xGd(_1, _1, _1);
	}

	public void _0024XGd()
	{
		m_compDivineWeapon._0024XGd();
	}

	public void _0024yGd(int _1)
	{
		m_compDivineWeapon._0024yGd(_1);
	}

	public int _0024FJC()
	{
		return m_compDivineWeaponCommon._0024FJC();
	}

	public CharacterInnerForceInfo _0024yhd()
	{
		return m_compInnerPower._0024yhd();
	}

	public InnerForceRefinedInfo _0024Yhd()
	{
		return m_compInnerPower._0024Yhd();
	}

	public bool _0024zhd(out int _1)
	{
		return m_compInnerPower._0024zhd(out _1);
	}

	public void _0024Zhd(InnerForceRefinedInfo _1)
	{
		m_compInnerPower._0024Zhd(_1);
	}

	public bool _0024aHd(int _1, out int _1)
	{
		return m_compInnerPower._0024aHd(_1, out _1);
	}

	public void _0024AHd(int _1, bool _1)
	{
		m_compInnerPower._0024AHd(_1, _1);
	}

	public int _0024bHd()
	{
		return m_compInnerPower._0024bHd();
	}

	public bool _0024BHd(int _1, out int _1)
	{
		return m_compInnerPower._0024BHd(_1, out _1);
	}

	public List<ItemInfo> _0024cHd(int _1)
	{
		return m_compInnerPower._0024cHd(_1);
	}

	public void _0024CHd(int _1)
	{
		m_compInnerPower._0024CHd(_1);
	}

	public void _0024dHd(int _1, out int _1, out int _1)
	{
		m_compInnerPower._0024dHd(_1, out _1, out _1);
	}

	public bool _0024DHd(int _1, out int _1)
	{
		return m_compInnerPower._0024DHd(_1, out _1);
	}

	public void _0024eHd(int _1)
	{
		m_compInnerPower._0024eHd(_1);
	}

	public double _0024EHd()
	{
		return m_compInnerPower._0024EHd();
	}

	public ConfigDataInnerForceRefinedTemplateStageInfo _0024fHd()
	{
		return m_compInnerPower._0024fHd();
	}

	public bool _0024FHd(int _1, out bool _1)
	{
		return m_compInnerPower._0024FHd(_1, out _1);
	}

	public bool _0024gHd(int _1, out int _1)
	{
		return m_compInnerPower._0024gHd(_1, out _1);
	}

	public void _0024GHd(bool _1)
	{
		m_compInnerPower._0024GHd(_1);
	}

	public void _0024hHd(int _1, int _1, int _1)
	{
		m_compInnerPower._0024hHd(_1, _1, _1);
	}

	public void _0024HHd(bool _1, int _1)
	{
		m_compInnerPower._0024HHd(_1, _1);
	}

	public int _0024Shd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024Shd(_1);
	}

	public int _0024thd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024thd(_1);
	}

	public long _0024Vjd(StatisticalDataType _1)
	{
		return _0024LGb._0024Ejd(_1);
	}

	public ConfigDataInnerPowerUnitInfo _0024Thd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024Thd(_1);
	}

	public bool _0024uhd(InnerPowerBranch _1, out int _1, int _1 = -1)
	{
		return m_compInnerPower._0024uhd(_1, out _1);
	}

	public bool _0024Uhd(InnerPowerBranch _1, out int _1)
	{
		return m_compInnerPower._0024Uhd(_1, out _1);
	}

	public IEnumerable<ItemInfo> _0024vhd(InnerPowerBranch _1, int _1 = -1)
	{
		return m_compInnerPower._0024vhd(_1, _1);
	}

	public int _0024Vhd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024Vhd(_1);
	}

	public int _0024whd()
	{
		return m_compInnerPower._0024whd();
	}

	public bool _0024Whd()
	{
		return m_compInnerPower._0024Whd();
	}

	public int _0024xhd(int _1)
	{
		return m_compInnerPower._0024xhd(_1);
	}

	public List<int> _0024Xhd(InnerPowerBranch _1, int _1)
	{
		return m_compInnerPower._0024Xhd(_1, _1);
	}

	public void _0024shd(int _1, FettersConditionType _1, int _1)
	{
		m_compFetterGroup._0024shd(_1, _1, _1);
	}

	public Dictionary<int, int> _0024hkC()
	{
		return m_compStarCrystalCommon._0024hkC();
	}

	public int _0024HkC(int _1)
	{
		return m_compStarCrystalCommon._0024HkC(_1);
	}

	public int _0024ikC()
	{
		return m_compStarCrystalCommon._0024ikC();
	}

	public bool _0024rHd(int _1, out int _1, out int _1)
	{
		return m_compStarCrystal._0024rHd(_1, out _1, out _1);
	}

	public bool _0024SHd(int _1, out int _1, out int _1)
	{
		return m_compStarCrystal._0024SHd(_1, out _1, out _1);
	}

	public CharacterStarCrystalInfo _0024tHd()
	{
		return m_compStarCrystal._0024tHd();
	}

	public bool _0024QHd(int _1, out int _1)
	{
		return m_compStarCrystal._0024QHd(_1, out _1);
	}

	public bool _0024RHd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024RHd(_1, _1, out _1);
	}

	public bool _0024sHd(int _1, out int _1)
	{
		return m_compStarCrystal._0024sHd(_1, out _1);
	}

	public bool _0024THd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024THd(_1, _1, out _1);
	}

	public int _0024uHd(int _1)
	{
		return m_compStarCrystal._0024uHd(_1);
	}

	public bool _0024xHd(int _1, CharacterStarCrystalCondenseLog _1, out int _1)
	{
		return m_compStarCrystal._0024xHd(_1, _1, out _1);
	}

	public CharacterStarCrystalCondenseLog _0024XHd(int _1)
	{
		return m_compStarCrystal._0024XHd(_1);
	}

	public bool _0024UHd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024UHd(_1, _1, out _1);
	}

	public int _0024vHd(int _1)
	{
		return m_compStarCrystal._0024vHd(_1);
	}

	public Dictionary<PropertiesId, int> _0024VHd()
	{
		return m_compStarCrystal._0024VHd();
	}

	public bool _0024wHd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024wHd(_1, _1, out _1);
	}

	public void _0024WHd(int _1)
	{
		m_compStarCrystal._0024WHd(_1);
	}

	public int GetCharacterId()
	{
		return _0024QeC();
	}

	public Dictionary<InnerPowerBranch, int> GetBranch2Level()
	{
		return m_compInnerPowerCommon._0024XJC();
	}

	public int GetWeaponId()
	{
		return m_compWeapon._0024fid().WeaponId;
	}

	public int GetWeaponCurGrade()
	{
		return _0024wDC();
	}

	public IEnumerable<int> GetInnerForceArcaneSkills(bool _1)
	{
		return m_compInnerPowerCommon._0024xJC(_1);
	}

	public bool IsInnerForcePointReachMax()
	{
		return _0024bFC();
	}

	public bool _0024OGd(List<CharConditionInfo> _1, out int _1)
	{
		return m_compCondition._0024OGd(_1, out _1);
	}

	public bool _0024zDC()
	{
		return m_compGodDemonCommon._0024zDC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024ZDC()
	{
		return m_compGodDemonCommon._0024ZDC();
	}

	public bool _0024aeC(bool _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024aeC(_1, _1, out _1);
	}

	public int _0024AeC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024AeC(_1, _1);
	}

	public int _0024beC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024beC(_1, _1);
	}

	public bool _0024BeC(bool _1, out ActorSign _1)
	{
		return m_compGodDemonCommon._0024BeC(_1, out _1);
	}

	public int _0024ceC(bool _1, List<int> _1 = null)
	{
		return m_compGodDemonCommon._0024ceC(_1, _1);
	}

	public int _0024CeC(bool _1, List<int> _1, ActorSign _1)
	{
		return m_compGodDemonCommon._0024CeC(_1, _1, _1);
	}

	public List<int> _0024deC(bool _1)
	{
		return m_compGodDemonCommon._0024deC(_1);
	}

	public List<int> _0024DeC(bool _1)
	{
		return m_compGodDemonCommon._0024DeC(_1);
	}

	public void _0024eeC(bool _1, ActorSign? _1, int? _1)
	{
		m_compGodDemonCommon._0024eeC(_1, _1, _1);
	}

	public bool _0024EeC(bool _1, int _1, int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024EeC(_1, _1, _1, _1, out _1);
	}

	public int _0024feC(bool _1, int _1, int _1, int _1)
	{
		return m_compGodDemonCommon._0024feC(_1, _1, _1, _1);
	}

	public void _0024FeC(int _1)
	{
		m_compGodDemonCommon._0024FeC(_1);
	}

	public IEnumerable<int> _0024geC()
	{
		return m_compGodDemonCommon._0024geC();
	}

	public int _0024GeC(int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024GeC(_1, _1, out _1);
	}
}
