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

		public IStaticActor _0024noB(CharacterInfo _1, IGamePlayerActorEnv _1, IStaticActorCharacterDCProvider _1, IPropertiesCalculaterPool _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			StaticActor staticActor = new StaticActor(_1, _1, _1, _1, _1);
			if (staticActor._0024HoB())
			{
				return staticActor;
			}
			_1._0024oNd("StaticActorBuilder::Build fail");
			return null;
		}

		public IStaticActor _0024NoB(int _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024Lgb(_1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024noB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024ooB(int _1, int _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024mgb(_1, _1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024noB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024OoB(int _1, int _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024Mgb(_1, _1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024noB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024poB(int _1, int _1, bool _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			CharacterInfo characterInfo = CharacterInfo._0024Mgb(_1, _1, _1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024noB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024PoB(CharInstanceInfo _1, Action<CharacterInfo> _1 = null, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			IStaticActor result = null;
			CharacterInfo characterInfo = CharacterInfo._0024ngb(_1);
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
					staticActorCharacterDataContainer._0024Prb(_1);
				}
				StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
				PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
				result = _0024noB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
			}
			return result;
		}

		public IStaticActor _0024qoB(SoulItemInfo[] _1, Dictionary<CharacterEquipType, InstanceBagItem> _1, CharacterInfo _1, Action<CharacterInfo> _1 = null, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
		{
			StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(_1, _1, _1);
			if (_1 != null)
			{
				staticActorCharacterDataContainer._0024Prb(_1);
			}
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			return _0024noB(_1, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), _1);
		}

		public IStaticActor _0024QoB(int _1, int _1, int _1)
		{
			CharacterInfo characterInfo = CharacterInfo._0024Mgb(_1, _1);
			int skillEffectByCharId = ConfigDataLoader.Instance.GetSkillEffectByCharId(_1);
			characterInfo.CurrentSkillEffectId = skillEffectByCharId;
			characterInfo.InnerPowerInfo = CharacterInnerPowerInfo._0024xgb(_1);
			PresetGamePlayerActorEnv presetGamePlayerActorEnv = new PresetGamePlayerActorEnv();
			StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, new SoulItemInfo[3], new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer)));
			return _0024noB(characterInfo, presetGamePlayerActorEnv, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true), StaticActorSourceFromType.Mercenary);
		}
	}

	private readonly ConfigDataCharacterInfo _0024HIb;

	private string _0024iIb;

	protected CharacterInfo m_charInfo;

	private ICommonActorCompPropertiesEntry _0024IIb;

	private ICommonActorCompBasePropertiesEntry _0024jIb;

	private ICommonActorCompWeaponPropertiesEntry _0024JIb;

	private IActorCompPropertiesCalc _0024kIb;

	private IActorCompPropertiesCalc _0024KIb;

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

	private IGamePlayerActorEnv _0024lIb;

	private IStaticActorCharacterDCProvider _0024LIb;

	protected List<ICommonActorComp> m_comps = new List<ICommonActorComp>();

	private IPropertiesCalculaterPool _0024mIb;

	private StaticActorSourceFromType _0024MIb;

	private static readonly StaticActorBuilder _0024nIb = new StaticActorBuilder();

	public static StaticActorBuilder Builder => _0024nIb;

	protected StaticActor(CharacterInfo _1, IGamePlayerActorEnv _1, IStaticActorCharacterDCProvider _1, IPropertiesCalculaterPool _1, StaticActorSourceFromType _1)
	{
		m_charInfo = _1;
		_0024HIb = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		_0024lIb = _1;
		_0024LIb = _1;
		_0024mIb = _1;
		_0024MIb = _1;
	}

	private void _0024hoB()
	{
		_0024IIb = new CommonActorCompPropertiesEntry(this);
		_0024jIb = new CommonActorCompBasePropertiesEntry(this);
		_0024JIb = new CommonActorCompWeaponPropertiesEntry(this);
		_0024kIb = new CommonActorCompPropertiesCalc(this);
		_0024KIb = _0024kIb;
		m_compBufContainerCommon = new CommonActorCompBufContainer(this);
		m_compBasicCommon = new CommonActorCompBasic(this, _0024LIb._0024Und());
		m_compEquipCommon = _0024DmD();
		m_compWeaponCommon = _0024dmD();
		m_compTalentCommon = new CommonActorCompTalent(this);
		m_compSkillCommon = new CommonActorCompSkill(this, _0024HIb.InitNormalSkillId, _0024LIb._0024aNd());
		m_compPassiveSkillCommon = new CommonActorCompPassiveSkill(this);
		m_compStargazingCommon = _0024FmD();
		m_compBattlePowerCommon = new CommonActorCompBattlePower(this, _0024LIb._0024Wnd());
		m_compInnerPowerCommon = _0024CmD();
		m_compFetterGroupCommon = _0024emD();
		m_compStarCrystalCommon = _0024gmD();
		m_compDivineWeaponCommon = _0024EmD();
		m_compShieldCommon = new CommonActorCompShield(this, _0024LIb._0024Und());
		m_compFaBaoCommon = new CommonActorCompFaBaoFake();
		m_compExtraProperties = new CommonActorCompExtraProperties(this);
		m_compGodDemonCommon = _0024fmD();
		m_compBasic = new StaticActorCompBasic(this, _0024LIb._0024ANd());
		m_compSkill = new StaticActorCompSkill(this, _0024LIb._0024aNd());
		m_compWeapon = new StaticActorCompWeapon(this, _0024LIb._0024BNd());
		m_compEquip = new StaticActorCompEquip(this, _0024LIb._0024bNd());
		m_compStargazing = new StaticActorCompStargazing(this, _0024LIb._0024znd());
		m_compAchievement = new StaticActorCompAchievement(this, _0024LIb._0024Znd(), _0024MIb);
		m_compEventDispatcher = new StaticActorCompEventDispatcher(this);
		m_compInnerPower = new StaticActorCompInnerPower(this, _0024LIb._0024cNd());
		m_compFetterGroup = new StaticActorCompFetterGroup(this, _0024LIb._0024CNd());
		m_compStarCrystal = new StaticActorCompStarCrystal(this, _0024LIb._0024DNd());
		m_compDivineWeapon = new StaticActorCompDivineWeapon(this, _0024LIb._0024dNd());
		m_compItemUse = new StaticActorCompItemUse(this);
		m_compCondition = new StaticActorCompCondition(this);
		m_comps.Add(_0024IIb);
		m_comps.Add(_0024jIb);
		m_comps.Add(_0024JIb);
		m_comps.Add(_0024kIb);
		m_comps.Add(_0024KIb);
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

	public void _0024OLD()
	{
		foreach (ICommonActorComp comp in m_comps)
		{
			if (comp is CommonActorCompBase commonActorCompBase)
			{
				commonActorCompBase._0024LnC();
			}
			else
			{
				_0024lIb._0024NNd(comp.GetType().FullName + " is not CommonActorCompBase");
			}
		}
	}

	public bool _0024HoB()
	{
		_0024hoB();
		foreach (ICommonActorComp comp in m_comps)
		{
			if (!comp._0024dnC())
			{
				_0024lIb._0024oNd("Comp:{0} Init Error", comp.GetType());
				return false;
			}
		}
		foreach (ICommonActorComp comp2 in m_comps)
		{
			if (!comp2._0024DnC())
			{
				_0024lIb._0024oNd("Comp:{0} Init Error", comp2.GetType());
				return false;
			}
		}
		m_compBattlePowerCommon._0024bnE();
		if (m_compSouShenCostPropsFix != null)
		{
			m_compSouShenCostPropsFix._0024ov(m_charInfo.SouShenCostPropsFixRT);
		}
		return true;
	}

	protected bool _0024ioB()
	{
		int num = _0024MIC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num) != null;
	}

	protected ICommonActorCompInnerPower _0024CmD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompInnerPower(this, _0024LIb._0024xnd());
		}
		if (_0024IoB())
		{
			return new CommonActorCompInnerPowerFakeForSixSkillPoint(this, _0024LIb._0024xnd());
		}
		if (_0024joB())
		{
			return new CommonActorCompInnerPower4SkillEffectPreview(this, _0024LIb._0024xnd(), _0024MIC());
		}
		return new CommonActorCompInnerPowerFake(this);
	}

	protected ICommonActorCompWeapon _0024dmD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompWeapon(this, _0024LIb._0024Vnd());
		}
		return new CommonActorCompWeaponFake(this);
	}

	protected ICommonActorCompEquip _0024DmD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompEquip(this, _0024LIb._0024vnd());
		}
		return new CommonActorCompEquipFake(this);
	}

	protected ICommonActorCompFetterGroup _0024emD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompFetterGroup(this, _0024LIb._0024Xnd());
		}
		return new CommonActorCompFetterGroupFake(this);
	}

	protected ICommonActorCompDivineWeapon _0024EmD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompDivineWeapon(this, _0024LIb._0024Ynd());
		}
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected ICommonActorCompGodDemon _0024fmD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompGodDemon(this, _0024LIb._0024eNd());
		}
		if (_0024HIb.GodDemonSlotInfoID != 0 && ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(_0024HIb.GodDemonSlotInfoID) != null)
		{
			return new CommonActorCompGodDemonNpc(this);
		}
		return new CommonActorCompGodDemonFake();
	}

	protected ICommonActorCompStargazing _0024FmD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompStargazing(this, _0024LIb._0024wnd());
		}
		return new CommonActorCompStargazingFake(this);
	}

	protected ICommonActorCompStarCrystal _0024gmD()
	{
		if (_0024ioB())
		{
			return new CommonActorCompStarCrystal(this, _0024LIb._0024ynd());
		}
		return new CommonActorCompStarCrystalFake(this);
	}

	public CharInstanceInfo _0024MLD()
	{
		return InstanceTransformer._0024lSb(m_compBasic._0024Pld(), m_compWeaponCommon._0024riC(), m_compEquipCommon._0024unC(), _0024MIb);
	}

	public CharSimpleInfo _0024nLD()
	{
		CharSimpleInfo charSimpleInfo = new CharSimpleInfo
		{
			CharId = m_compBasicCommon._0024MIC(),
			SkinId = _0024NIC(),
			CharLevel = m_compBasicCommon._0024bFC(),
			Star = m_compBasicCommon._0024BFC(),
			BattlePower = _0024dJC(),
			TalentSkillId = _0024YoC()
		};
		charSimpleInfo.SelectedActiveSkillIds.AddRange(_0024khC());
		charSimpleInfo.SelectedPassiveSkillIds.AddRange(_0024NhC());
		charSimpleInfo.Property = new Property
		{
			HpMaxBase = (int)(long)_0024zNC(),
			PhysicDefendBase = (int)(long)_0024aoC(),
			MagicDefendBase = (int)(long)_0024boC(),
			AttackBase = (int)(long)_0024ZNC(),
			SpiritBase = (int)(long)_0024AoC(),
			CriticalRateBase = (int)(long)_0024BoC(),
			HpMax = (int)(long)_0024WoC(),
			PhysicDefend = (int)(long)_0024SfC(),
			MagicDefend = (int)(long)_0024TfC(),
			Attack = (int)(long)GetAttack(),
			Spirit = (int)(long)GetSpirit(),
			CriticalRate = (int)(long)_0024VfC()
		};
		charSimpleInfo.WeaponInstanceInfo = InstanceTransformer._0024LSb(_0024HMd(), m_compWeaponCommon._0024riC());
		foreach (CharacterEquipInfo item in _0024eLd())
		{
			CharacterEquipType equipType = item.EquipType;
			if (!charSimpleInfo.EquipInfos.ContainsKey(equipType))
			{
				charSimpleInfo.EquipInfos.Add(equipType, item);
			}
		}
		charSimpleInfo.CharInstanceStarCrystalInfo = _0024moB();
		charSimpleInfo.DivineWeaponSimpleInfo = _0024LoB();
		charSimpleInfo.HaveInnerForceArcaneSkill = _0024ShC();
		charSimpleInfo.GodDemonInfo = _0024MoB();
		return charSimpleInfo;
	}

	public CharSimplestInfo _0024NLD()
	{
		return new CharSimplestInfo
		{
			CharId = _0024MIC(),
			BattlePower = _0024dJC(),
			WeaponGrade = _0024RiC(),
			SkinId = _0024NIC(),
			Star = _0024BFC()
		};
	}

	public IStaticActor _0024pLD()
	{
		CharacterInfo characterInfo = m_compBasic._0024Pld()._0024Kgb();
		SoulItemInfo[] array = _0024LIb._0024Vnd()._0024AsC();
		SoulItemInfo[] array2 = new SoulItemInfo[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array2[i] = array[i]._0024dhd() as SoulItemInfo;
			}
		}
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024LIb._0024vnd()._0024iRC())
		{
			dictionary.set_Item(item.Key, (item.Value == null) ? null : (item.Value._0024dhd() as InstanceBagItem));
		}
		StaticActorCharacterDCProvider staticActorCharacterDCProvider = new StaticActorCharacterDCProvider(new StaticActorCharacterDataContainer(characterInfo, array2, dictionary));
		IPropertiesCalculaterPool propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		return Builder._0024noB(characterInfo, _0024lIb, staticActorCharacterDCProvider, propertiesCalculaterPool, _0024MIb);
	}

	public StaticActorSourceFromType _0024oLD()
	{
		return _0024MIb;
	}

	public void _0024wNd(string _1, params object[] _1)
	{
		string text = string.Format(_1, _1);
		_0024lIb._0024nNd("{0} {1}", _0024loB(), text);
	}

	public void _0024WNd(string _1, params object[] _1)
	{
		string text = string.Format(_1, _1);
		_0024lIb._0024NNd("{0} {1}", _0024loB(), text);
	}

	public void _0024xNd(string _1, params object[] _1)
	{
		string text = string.Format(_1, _1);
		_0024lIb._0024oNd("{0} {1}", _0024loB(), text);
	}

	public void _0024lmd(ConfigDataShenlinjindanInfo _1)
	{
		m_compItemUse._0024lmd(_1);
	}

	public bool _0024Lmd(ConfigDataShenlinjindanInfo _1, out int _1)
	{
		return m_compItemUse._0024Lmd(_1, out _1);
	}

	public bool _0024mmd(ConfigDataShenlinjindanInfo _1)
	{
		return m_compItemUse._0024mmd(_1);
	}

	private bool _0024IoB()
	{
		return _0024MIb == StaticActorSourceFromType.FengShen;
	}

	private bool _0024joB()
	{
		return BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview;
	}

	private IActorCompPropertiesCalc _0024hmD()
	{
		return _0024kIb;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024QGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hmD
		return this._0024hmD();
	}

	private IActorCompPropertiesCalc _0024HmD()
	{
		return _0024KIb;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024hfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HmD
		return this._0024HmD();
	}

	private ICommonActorCompBufContainer _0024imD()
	{
		return m_compBufContainerCommon;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024rGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $imD
		return this._0024imD();
	}

	private ICommonActorCompEquip _0024ImD()
	{
		return m_compEquipCommon;
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024RGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ImD
		return this._0024ImD();
	}

	private ICommonActorCompWeapon _0024jmD()
	{
		return m_compWeaponCommon;
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024sGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jmD
		return this._0024jmD();
	}

	private ICommonActorCompBasic _0024JmD()
	{
		return m_compBasicCommon;
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024SGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JmD
		return this._0024JmD();
	}

	private ICommonActorCompPropertiesEntry _0024kmD()
	{
		return _0024IIb;
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024tGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kmD
		return this._0024kmD();
	}

	public ICommonActorTalent _0024cfC()
	{
		return m_compTalentCommon;
	}

	private ICommonActorCompBasePropertiesEntry _0024KmD()
	{
		return _0024jIb;
	}

	ICommonActorCompBasePropertiesEntry IStaticActorCompOwner._0024ONd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KmD
		return this._0024KmD();
	}

	private ICommonActorCompSkill _0024lmD()
	{
		return m_compSkillCommon;
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024TGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lmD
		return this._0024lmD();
	}

	private ICommonActorCompPassiveSkill _0024LmD()
	{
		return m_compPassiveSkillCommon;
	}

	ICommonActorCompPassiveSkill ICommonActorCompOwner._0024dfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LmD
		return this._0024LmD();
	}

	private ICommonActorCompStargazing _0024mmD()
	{
		return m_compStargazingCommon;
	}

	ICommonActorCompStargazing ICommonActorCompOwner._0024DfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mmD
		return this._0024mmD();
	}

	public ICommonActorCompBattlePower _0024efC()
	{
		return m_compBattlePowerCommon;
	}

	public ICommonActorCompInnerPower _0024EfC()
	{
		return m_compInnerPowerCommon;
	}

	public ICommonActorCompFetterGroup _0024ffC()
	{
		return m_compFetterGroupCommon;
	}

	public ICommonActorCompStarCrystal _0024ofC()
	{
		return m_compStarCrystalCommon;
	}

	public ICommonActorCompShield _0024OfC()
	{
		return m_compShieldCommon;
	}

	public ICommonActorCompFaBao _0024pfC()
	{
		return m_compFaBaoCommon;
	}

	public ICommonActorCompExtraProperties _0024PfC()
	{
		return m_compExtraProperties;
	}

	public IPropertiesCalculaterPool _0024FfC()
	{
		if (_0024mIb != null)
		{
			return _0024mIb;
		}
		return new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal();
	}

	public ICommonActorCompDivineWeapon _0024gfC()
	{
		return m_compDivineWeaponCommon;
	}

	public IStaticActorCompAchievement _0024pNd()
	{
		return m_compAchievement;
	}

	public IStaticActorCompStargazing _0024PNd()
	{
		return m_compStargazing;
	}

	public IStaticActorCompStarCrystal _0024qNd()
	{
		return m_compStarCrystal;
	}

	private IStaticActorCompEventDispatcher _0024MmD()
	{
		return m_compEventDispatcher;
	}

	IStaticActorCompEventDispatcher IStaticActorCompOwner._0024QNd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MmD
		return this._0024MmD();
	}

	private IStaticActorCompBasic _0024nmD()
	{
		return m_compBasic;
	}

	IStaticActorCompBasic IStaticActorCompOwner._0024rNd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nmD
		return this._0024nmD();
	}

	private IStaticActorCompSkill _0024NmD()
	{
		return m_compSkill;
	}

	IStaticActorCompSkill IStaticActorCompOwner._0024RNd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NmD
		return this._0024NmD();
	}

	public IStaticActorCompFetterGroup _0024sNd()
	{
		return m_compFetterGroup;
	}

	public IStaticActorCompWeapon _0024SNd()
	{
		return m_compWeapon;
	}

	public IStaticActorCompDivineWeapon _0024tNd()
	{
		return m_compDivineWeapon;
	}

	public IStaticActorCompInnerPower _0024TNd()
	{
		return m_compInnerPower;
	}

	public IStaticActorCompEquip _0024uNd()
	{
		return m_compEquip;
	}

	public IStaticActorCompCondition _0024UNd()
	{
		return m_compCondition;
	}

	public ICommonActorCompGodDemon _0024qfC()
	{
		return m_compGodDemonCommon;
	}

	public IGamePlayerActorEnv _0024vNd()
	{
		return _0024lIb;
	}

	public IStaticActorEnv _0024VNd()
	{
		return this;
	}

	public Fix64 _0024WoC()
	{
		return _0024IIb._0024WoC();
	}

	public Fix64 GetAttack()
	{
		return _0024IIb.GetAttack();
	}

	public Fix64 GetSpirit()
	{
		return _0024IIb.GetSpirit();
	}

	public Fix64 _0024RfC()
	{
		return _0024IIb._0024RfC();
	}

	public Fix64 _0024sfC()
	{
		return _0024IIb._0024sfC();
	}

	public Fix64 _0024SfC()
	{
		return _0024IIb._0024SfC();
	}

	public Fix64 _0024tfC()
	{
		return _0024IIb._0024tfC();
	}

	public Fix64 _0024TfC()
	{
		return _0024IIb._0024TfC();
	}

	public Fix64 _0024ufC()
	{
		return _0024IIb._0024ufC();
	}

	public Fix64 _0024UfC()
	{
		return _0024IIb._0024UfC();
	}

	public Fix64 _0024vfC()
	{
		return _0024IIb._0024vfC();
	}

	public Fix64 _0024VfC()
	{
		return _0024IIb._0024VfC();
	}

	public Fix64 _0024wfC()
	{
		return _0024IIb._0024wfC();
	}

	public Fix64 _0024WfC()
	{
		return _0024IIb._0024WfC();
	}

	public Fix64 _0024xfC()
	{
		return _0024IIb._0024xfC();
	}

	public int _0024XfC()
	{
		return _0024IIb._0024XfC();
	}

	public int _0024yfC()
	{
		return _0024IIb._0024yfC();
	}

	public int _0024YfC()
	{
		return _0024IIb._0024YfC();
	}

	public Fix64 _0024gOC()
	{
		return _0024JIb._0024gOC();
	}

	public Fix64 _0024GOC()
	{
		return _0024JIb._0024GOC();
	}

	public Fix64 _0024hOC()
	{
		return _0024JIb._0024hOC();
	}

	public Fix64 _0024HOC()
	{
		return _0024JIb._0024HOC();
	}

	public Fix64 _0024iOC()
	{
		return _0024JIb._0024iOC();
	}

	public Fix64 _0024IOC()
	{
		return _0024JIb._0024IOC();
	}

	public int _0024RiC()
	{
		return m_compWeapon._0024jMd();
	}

	public bool _0024AMd(int _1, out int _1)
	{
		return m_compWeapon._0024AMd(_1, out _1);
	}

	public bool _0024bMd(int _1, ref int _1, out int _1)
	{
		return m_compWeapon._0024bMd(_1, ref _1, out _1);
	}

	public bool _0024BMd(WeaponOutSideEnhanceInfo _1)
	{
		return m_compWeapon._0024BMd(_1);
	}

	public WeaponOutSideEnhanceInfo _0024cMd()
	{
		return m_compWeapon._0024cMd();
	}

	public bool _0024CMd(out int _1)
	{
		return m_compWeapon._0024CMd(out _1);
	}

	public void _0024dMd()
	{
		m_compWeapon._0024dMd();
	}

	public bool _0024DMd(SoulItemInfo _1, int _1, out int _1)
	{
		return m_compWeapon._0024DMd(_1, _1, out _1);
	}

	public bool _0024eMd(SoulItemInfo _1, int _1, out int _1)
	{
		return m_compWeapon._0024eMd(_1, _1, out _1);
	}

	public bool _0024EMd(SoulItemInfo _1, int _1, out int _1)
	{
		return m_compWeapon._0024EMd(_1, _1, out _1);
	}

	public bool _0024fMd(long _1, out int _1)
	{
		return m_compWeapon._0024fMd(_1, out _1);
	}

	public bool _0024FMd(long _1, out int _1)
	{
		return m_compWeapon._0024FMd(_1, out _1);
	}

	public void _0024PiC(SoulItemInfo _1)
	{
		m_compWeaponCommon._0024PiC(_1);
	}

	public void _0024qiC()
	{
		m_compWeaponCommon._0024qiC();
	}

	public int _0024QiC()
	{
		return m_compWeaponCommon._0024QiC();
	}

	public SoulItemInfo[] _0024riC()
	{
		return m_compWeaponCommon._0024riC();
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024gMd()
	{
		return m_compWeapon._0024gMd();
	}

	public long _0024GMd(int _1)
	{
		return m_compWeapon._0024GMd(_1);
	}

	public WeaponSlotStatus _0024hMd(int _1)
	{
		return m_compWeapon._0024hMd(_1);
	}

	public WeaponInfo _0024HMd()
	{
		return m_compWeapon._0024HMd();
	}

	public int _0024iMd(long _1)
	{
		return m_compWeapon._0024iMd(_1);
	}

	public ConfigDataWeaponGradeInfo _0024siC()
	{
		return m_compWeaponCommon._0024siC();
	}

	public ConfigDataWeaponGradeInfo _0024SiC(int _1)
	{
		return m_compWeaponCommon._0024SiC(_1);
	}

	public bool _0024tiC()
	{
		return m_compWeaponCommon._0024tiC();
	}

	public List<ItemInfo> _0024IMd(int _1)
	{
		return m_compWeapon._0024IMd(_1);
	}

	public Rarity _0024EFC()
	{
		return m_compBasicCommon._0024EFC();
	}

	public Rarity _0024nIC()
	{
		return m_compBasicCommon._0024nIC();
	}

	public int _0024NIC()
	{
		return m_compBasicCommon._0024NIC();
	}

	public int _0024oIC()
	{
		return m_compBasicCommon._0024oIC();
	}

	public int _0024OIC()
	{
		return m_compBasicCommon._0024OIC();
	}

	public int _0024pIC()
	{
		return m_compBasicCommon._0024pIC();
	}

	public void _0024mld(int _1)
	{
		m_compBasic._0024mld(_1);
	}

	public ConfigDataCharacterInfo _0024Old()
	{
		return m_compBasicCommon._0024ZMC();
	}

	public void _0024pld()
	{
		m_compBasic._0024pld();
	}

	public bool _0024ild(int _1)
	{
		return m_compBasic._0024ild(_1);
	}

	public bool _0024Ild(List<BagItem> _1)
	{
		return m_compBasic._0024Ild(_1);
	}

	public bool _0024jld(ItemType _1, int _1, int _1)
	{
		return m_compBasic._0024jld(_1, _1, _1);
	}

	public int _0024Jld()
	{
		return m_compBasic._0024Jld();
	}

	public bool _0024kld(out int _1)
	{
		return m_compBasic._0024kld(out _1);
	}

	public void _0024JoB()
	{
		int num = m_compBasicCommon._0024MIC();
		m_compBasic._0024qld();
		m_compAchievement._0024OKd();
		_0024lIb._0024KNd(num);
	}

	public bool _0024Kld(int _1, out int _1)
	{
		return m_compBasic._0024Kld(_1, out _1);
	}

	public bool _0024lld(int _1, out int _1)
	{
		return m_compBasic._0024lld(_1, out _1);
	}

	public HashSet<int> _0024Lld()
	{
		return m_compBasic._0024Lld();
	}

	public void _0024Mld(int _1)
	{
		m_compBasic._0024Mld(_1);
	}

	public HashSet<int> _0024nld()
	{
		return m_compBasic._0024nld();
	}

	public bool _0024Nld(int _1, out int _1)
	{
		return m_compBasic._0024Nld(_1, out _1);
	}

	public bool _0024old(int _1, out int _1)
	{
		return m_compBasic._0024old(_1, out _1);
	}

	public bool _0024BLd(CharacterEquipType _1, out int _1)
	{
		return m_compEquip._0024BLd(_1, out _1);
	}

	public bool _0024cLd(CharacterEquipType _1, out int _1)
	{
		return m_compEquip._0024cLd(_1, out _1);
	}

	public bool _0024CLd(InstanceBagItem _1, out int _1)
	{
		return m_compEquip._0024CLd(_1, out _1);
	}

	public void _0024dLd(InstanceBagItem _1)
	{
		m_compEquip._0024dLd(_1);
	}

	public CharacterEquipInfo _0024DLd(CharacterEquipType _1)
	{
		return m_compEquip._0024DLd(_1);
	}

	public IEnumerable<CharacterEquipInfo> _0024eLd()
	{
		return m_compEquip._0024eLd();
	}

	public InstanceBagItem _0024ELd(CharacterEquipType _1)
	{
		return m_compEquip._0024ELd(_1);
	}

	public bool _0024jLd(int _1, out bool _1)
	{
		return m_compEquip._0024jLd(_1, out _1);
	}

	public bool _0024JLd(int _1, out bool _1, out ConfigDataJewelrySuitInfo _1, out List<int> _1, out bool _1)
	{
		return m_compEquip._0024JLd(_1, out _1, out _1, out _1, out _1);
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024fLd()
	{
		return m_compEquip._0024fLd();
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024FLd(CharacterEquipType _1)
	{
		return m_compEquip._0024FLd(_1);
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024gLd(int _1, CharacterEquipType _1)
	{
		return m_compEquip._0024gLd(_1, _1);
	}

	public bool _0024GLd(CharacterEquipType _1)
	{
		return m_compEquip._0024GLd(_1);
	}

	public int _0024hLd(CharacterEquipType _1)
	{
		return m_compEquip._0024hLd(_1);
	}

	public int _0024HLd(CharacterEquipType _1, int _1)
	{
		return m_compEquip._0024HLd(_1, _1);
	}

	public bool _0024iLd(CharacterEquipType _1, out int _1)
	{
		return m_compEquip._0024iLd(_1, out _1);
	}

	public void _0024ILd(CharacterEquipType _1)
	{
		m_compEquip._0024ILd(_1);
	}

	public int _0024pnC(CharacterEquipType _1)
	{
		return m_compEquipCommon._0024pnC(_1);
	}

	public bool _0024Omd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024Omd(_1, _1, out _1);
	}

	public bool _0024pmd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024pmd(_1, _1, out _1);
	}

	public void _0024Pmd()
	{
		m_compSkill._0024Pmd();
	}

	public bool _0024Mmd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024Mmd(_1, _1, out _1);
	}

	public bool _0024nmd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024nmd(_1, _1, out _1);
	}

	public bool _0024Nmd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024Nmd(_1, _1, out _1);
	}

	public bool _0024omd(bool _1, int _1, out int _1)
	{
		return m_compSkill._0024omd(_1, _1, out _1);
	}

	public bool _0024qmd(int _1)
	{
		return m_compSkill._0024qmd(_1);
	}

	public bool _0024Qmd(bool _1, int _1, bool _1 = false)
	{
		return m_compSkill._0024Qmd(_1, _1, _1);
	}

	public bool _0024rmd(int _1)
	{
		return m_compSkill._0024rmd(_1);
	}

	public bool _0024ChC()
	{
		return m_compSkillCommon._0024ChC();
	}

	public bool _0024dhC(int _1, out int _1)
	{
		if (!m_compSkillCommon._0024dhC(_1, out _1))
		{
			return false;
		}
		if (_0024hmd() < 1.0)
		{
			_1 = 3243;
			return false;
		}
		return true;
	}

	public void _0024DhC(int _1)
	{
		m_compSkillCommon._0024DhC(_1);
	}

	public IEnumerable<int> _0024ehC()
	{
		return m_compSkillCommon._0024ehC();
	}

	public Dictionary<int, int> _0024EhC()
	{
		return m_compSkillCommon._0024EhC();
	}

	public Fix64 _0024zNC()
	{
		return _0024jIb._0024zNC();
	}

	public Fix64 _0024ZNC()
	{
		return _0024jIb._0024ZNC();
	}

	public Fix64 _0024aoC()
	{
		return _0024jIb._0024aoC();
	}

	public Fix64 _0024AoC()
	{
		return _0024jIb._0024AoC();
	}

	public Fix64 _0024boC()
	{
		return _0024jIb._0024boC();
	}

	public Fix64 _0024BoC()
	{
		return _0024jIb._0024BoC();
	}

	public SkillFormType _0024Rmd(int _1)
	{
		return m_compSkill._0024Rmd(_1);
	}

	public SkillFormType _0024smd(int _1)
	{
		return m_compSkill._0024smd(_1);
	}

	public ConfigDataSkillRangeInfo _0024Smd()
	{
		return m_compSkill._0024Smd();
	}

	public void _0024dld(int _1, GameFunctionType _1)
	{
		m_compBasic._0024dld(_1, _1);
	}

	public int _0024Dld()
	{
		return m_compBasic._0024Dld();
	}

	public void _0024eld(int _1)
	{
		m_compBasic._0024eld(_1);
	}

	public void _0024Eld(GameFunctionType _1)
	{
		m_compBasic._0024Eld(_1);
	}

	public void _0024fld(int _1, GameFunctionType _1)
	{
		m_compBasic._0024fld(_1, _1);
	}

	public bool _0024Fld()
	{
		return m_compBasic._0024Fld();
	}

	public bool _0024gld(out int _1)
	{
		return m_compBasic._0024gld(out _1);
	}

	public bool _0024Gld(out int _1)
	{
		return m_compBasic._0024Gld(out _1);
	}

	public ItemInfo _0024hld()
	{
		return m_compBasic._0024hld();
	}

	public ItemInfo _0024Hld()
	{
		return m_compBasic._0024Hld();
	}

	public bool _0024RKd(int _1, out int _1)
	{
		return m_compStargazing._0024RKd(_1, out _1);
	}

	public bool _0024sKd(int _1, bool _1 = false)
	{
		return m_compStargazing._0024sKd(_1, _1);
	}

	public bool _0024SKd(int _1)
	{
		return m_compStargazing._0024SKd(_1);
	}

	public bool _0024tKd(int _1, int _1, out int _1)
	{
		return m_compStargazing._0024tKd(_1, _1, out _1);
	}

	public ConfigDataCharacterStargazingLevelInfo _0024TKd(int _1, int _1)
	{
		return m_compStargazing._0024TKd(_1, _1);
	}

	public int _0024uKd(int _1)
	{
		return m_compStargazing._0024uKd(_1);
	}

	public bool _0024UKd(out int _1)
	{
		return m_compStargazing._0024UKd(out _1);
	}

	public void _0024vKd()
	{
		m_compStargazing._0024vKd();
	}

	public int _0024VKd()
	{
		return m_compStargazing._0024VKd();
	}

	public int _0024wKd()
	{
		return m_compStargazing._0024wKd();
	}

	public bool _0024WKd(int _1, out int _1)
	{
		return m_compStargazing._0024WKd(_1, out _1);
	}

	public bool _0024xKd(int _1)
	{
		return m_compStargazing._0024xKd(_1);
	}

	public void _0024XKd(int _1)
	{
		m_compStargazing._0024XKd(_1);
	}

	public bool _0024yKd(out int _1)
	{
		return m_compStargazing._0024yKd(out _1);
	}

	public bool _0024YKd(int _1, out int _1)
	{
		return m_compStargazing._0024YKd(_1, out _1);
	}

	public bool _0024zKd(int _1, bool _1 = false)
	{
		return m_compStargazing._0024zKd(_1, _1);
	}

	public void _0024ZKd(int _1)
	{
		m_compStargazing._0024ZKd(_1);
	}

	public bool _0024ald(int _1, int _1, out int _1)
	{
		return m_compStargazing._0024ald(_1, _1, out _1);
	}

	public int _0024Ald(int _1)
	{
		return m_compStargazing._0024Ald(_1);
	}

	public bool _0024bld(int _1)
	{
		return m_compStargazing._0024bld(_1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024DNC()
	{
		return m_compStargazingCommon._0024DNC();
	}

	public CharacterStargazingStepInfo _0024eNC(int _1)
	{
		return m_compStargazingCommon._0024eNC(_1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024ENC()
	{
		return m_compStargazingCommon._0024ENC();
	}

	public CharacterStargazingStepInfo _0024fNC(int _1)
	{
		return m_compStargazingCommon._0024fNC(_1);
	}

	public CharacterStargazingStepInfo _0024FNC()
	{
		return m_compStargazingCommon._0024FNC();
	}

	public int _0024gNC()
	{
		return m_compStargazingCommon._0024gNC();
	}

	public int _0024GNC()
	{
		return m_compStargazingCommon._0024GNC();
	}

	public void _0024IKd(int _1)
	{
		m_compAchievement._0024IKd(_1);
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024jKd()
	{
		return m_compAchievement._0024jKd();
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024JKd(CharacterAchievementType _1)
	{
		return m_compAchievement._0024JKd(_1);
	}

	public ILBStaticActorProcessingAchievement _0024kKd(int _1)
	{
		return m_compAchievement._0024kKd(_1);
	}

	public void _0024KKd()
	{
		m_compAchievement._0024KKd();
	}

	public bool _0024lKd(int _1)
	{
		return m_compAchievement._0024lKd(_1);
	}

	public int _0024LKd()
	{
		return m_compAchievement._0024LKd();
	}

	public void _0024mKd(int _1, GameFunctionType _1, string _1)
	{
		m_compAchievement._0024mKd(_1, _1, _1);
	}

	public bool _0024MKd(int _1, int _1 = 0)
	{
		return m_compAchievement._0024MKd(_1, _1);
	}

	public bool _0024nKd(int _1)
	{
		return m_compAchievement._0024nKd(_1);
	}

	public bool _0024NKd()
	{
		return m_compAchievement._0024NKd();
	}

	public bool _0024oKd(int _1)
	{
		return m_compAchievement._0024oKd(_1);
	}

	public bool _0024xoC()
	{
		return m_compShieldCommon._0024xoC();
	}

	public int _0024XoC()
	{
		return m_compShieldCommon._0024XoC();
	}

	public string _0024koB(PropertiesId _1)
	{
		return ((CommonActorCompPropertiesCalc)_0024kIb)._0024Yv(_1);
	}

	public int _0024jhC()
	{
		return m_compSkillCommon._0024jhC();
	}

	public int _0024YoC()
	{
		return m_compSkillCommon._0024YoC();
	}

	public IEnumerable<int> _0024khC()
	{
		return m_compSkillCommon._0024khC();
	}

	public void _0024KhC(int _1)
	{
		m_compSkillCommon._0024KhC(_1);
	}

	public void _0024lhC(List<int> _1)
	{
		m_compSkillCommon._0024lhC(_1);
	}

	public void _0024LhC(int _1)
	{
		m_compSkillCommon._0024LhC(_1);
	}

	public void _0024mhC(List<int> _1)
	{
		m_compSkillCommon._0024mhC(_1);
	}

	public IEnumerable<int> _0024MhC(bool _1 = false)
	{
		return m_compSkillCommon._0024MhC(_1);
	}

	public void _0024nhC(int _1, int _1)
	{
		m_compSkillCommon._0024nhC(_1, _1);
	}

	public IEnumerable<int> _0024NhC()
	{
		return m_compSkillCommon._0024NhC();
	}

	public void _0024ohC(int _1)
	{
		m_compSkillCommon._0024ohC(_1);
	}

	public void _0024OhC(List<int> _1)
	{
		m_compSkillCommon._0024OhC(_1);
	}

	public void _0024phC(int _1)
	{
		m_compSkillCommon._0024phC(_1);
	}

	public void _0024PhC(List<int> _1)
	{
		m_compSkillCommon._0024PhC(_1);
	}

	public void _0024qhC(int _1, int _1)
	{
		m_compSkillCommon._0024qhC(_1, _1);
	}

	public IEnumerable<int> _0024QhC(bool _1 = false)
	{
		return m_compSkillCommon._0024QhC(_1);
	}

	public bool _0024rhC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024rhC(_1, _1, out _1);
	}

	public int _0024RhC()
	{
		return m_compSkillCommon._0024RhC();
	}

	public bool _0024shC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024shC(_1, _1, out _1);
	}

	public bool _0024ShC()
	{
		return m_compSkillCommon._0024ShC();
	}

	public int _0024KoB()
	{
		return 6;
	}

	public void _0024KLd(Action _1)
	{
		m_compEventDispatcher._0024KLd(_1);
	}

	public void _0024lLd(Action _1)
	{
		m_compEventDispatcher._0024lLd(_1);
	}

	public void _0024LLd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024LLd(_1);
	}

	public void _0024mLd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024mLd(_1);
	}

	public void _0024MLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024MLd(_1);
	}

	public void _0024nLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024nLd(_1);
	}

	public void _0024NLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024NLd(_1);
	}

	public void _0024oLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024oLd(_1);
	}

	public void _0024OLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024OLd(_1);
	}

	public void _0024pLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024pLd(_1);
	}

	public void _0024PLd(Action<int> _1)
	{
		m_compEventDispatcher._0024PLd(_1);
	}

	public void _0024qLd(Action<int> _1)
	{
		m_compEventDispatcher._0024qLd(_1);
	}

	public void _0024QLd(Action<int> _1)
	{
		m_compEventDispatcher._0024QLd(_1);
	}

	public void _0024rLd(Action<int> _1)
	{
		m_compEventDispatcher._0024rLd(_1);
	}

	public void _0024RLd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024RLd(_1);
	}

	public void _0024sLd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024sLd(_1);
	}

	public void _0024SLd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024SLd(_1);
	}

	public void _0024tLd(Action<int, int, int> _1)
	{
		m_compEventDispatcher._0024tLd(_1);
	}

	public void _0024TLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024TLd(_1);
	}

	public void _0024uLd(Action<int, int> _1)
	{
		m_compEventDispatcher._0024uLd(_1);
	}

	public string _0024loB()
	{
		if (_0024iIb == null)
		{
			_0024iIb = $"CharId:{((_0024HIb != null) ? _0024HIb.ID : 0)}";
		}
		return _0024iIb;
	}

	public int _0024MIC()
	{
		return m_compBasicCommon._0024MIC();
	}

	public int _0024bFC()
	{
		return m_compBasicCommon._0024bFC();
	}

	public int _0024BFC()
	{
		return m_compBasicCommon._0024BFC();
	}

	public int _0024XNd()
	{
		return m_compWeaponCommon._0024QiC();
	}

	public bool _0024yNd(int _1)
	{
		foreach (CharacterEquipInstanceInfo item in m_compEquipCommon._0024PnC())
		{
			if (item.m_section < _1)
			{
				return false;
			}
		}
		return true;
	}

	public long _0024zNd(StatisticalDataType _1, int _1)
	{
		return _0024lIb._0024iNd(_1, _1);
	}

	public void _0024ZNd(StatisticalDataType _1, long _1)
	{
		_0024lIb._0024INd(_1, _1);
	}

	public void _0024aod(StatisticalDataType _1, int _1, long _1)
	{
		_0024lIb._0024jNd(_1, _1, _1);
	}

	public long _0024Aod(CharStatisticalDataType _1)
	{
		return _0024lIb._0024GNd(_0024MIC(), _1);
	}

	public long _0024bod(CharStatisticalDataType _1, int _1)
	{
		return _0024lIb._0024hNd(_0024MIC(), _1, _1);
	}

	public void _0024Bod(int _1, CharStatisticalDataType _1, long _1)
	{
		_0024lIb._0024JNd(_1, _1, _1);
	}

	public void _0024cod(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		_0024lIb._0024kNd(_1, _1, _1, _1);
	}

	public int _0024VJC()
	{
		return m_compInnerPowerCommon._0024VJC();
	}

	public List<int> _0024wJC()
	{
		return m_compInnerPowerCommon._0024wJC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024xJC()
	{
		return m_compInnerPowerCommon._0024xJC();
	}

	public bool _0024XJC()
	{
		return m_compInnerPowerCommon._0024XJC();
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024yJC(int _1)
	{
		return m_compInnerPowerCommon._0024yJC(_1);
	}

	public bool _0024YJC()
	{
		return m_compInnerPowerCommon._0024YJC();
	}

	public bool _0024WJC()
	{
		return m_compInnerPowerCommon._0024WJC();
	}

	public ActorSign _0024cFC()
	{
		return m_compBasicCommon._0024cFC();
	}

	public EthnicType _0024CFC()
	{
		return m_compBasicCommon._0024CFC();
	}

	public List<CliqueType> _0024dFC()
	{
		return m_compBasicCommon._0024dFC();
	}

	public ActorGender _0024DFC()
	{
		return m_compBasicCommon._0024DFC();
	}

	public CareerType _0024eFC()
	{
		return m_compBasicCommon._0024eFC();
	}

	public int _0024dJC()
	{
		return m_compBattlePowerCommon._0024dJC();
	}

	public void _0024DJC()
	{
		m_compBattlePowerCommon._0024DJC();
	}

	public bool _0024Rld()
	{
		return m_compDivineWeapon._0024Rld();
	}

	public ConfigDataDivineWeaponInfo _0024uld()
	{
		return m_compDivineWeapon._0024uld();
	}

	public bool _0024sld(DivineWeaponEnhanceGroupType _1, int _1, out int _1, bool _1 = true)
	{
		return m_compDivineWeapon._0024sld(_1, _1, out _1, _1);
	}

	public bool _0024Sld(DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		return m_compDivineWeapon._0024Sld(_1, _1, out _1);
	}

	public void _0024tld(int _1, int _1)
	{
		m_compDivineWeapon._0024tld(_1, _1);
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024Tld(int _1)
	{
		return m_compDivineWeapon._0024Tld(_1);
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024Uld(DivineWeaponEnhanceGroupType _1, int _1)
	{
		return m_compDivineWeapon._0024Uld(_1, _1);
	}

	public bool _0024vld(int _1, out int _1)
	{
		return m_compDivineWeapon._0024vld(_1, out _1);
	}

	public bool _0024Vld(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		return m_compDivineWeapon._0024Vld(_1);
	}

	public bool _0024wld()
	{
		return m_compDivineWeapon._0024wld();
	}

	public bool _0024Wld(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		return m_compDivineWeapon._0024Wld(_1);
	}

	public bool _0024xld()
	{
		return m_compDivineWeapon._0024xld();
	}

	public bool _0024Xld(int _1)
	{
		return m_compDivineWeapon._0024Xld(_1);
	}

	public CharacterDivineWeaponInfo _0024yld()
	{
		return m_compDivineWeapon._0024yld();
	}

	public bool _0024Yld(DivineWeaponEnhanceGroupType _1, int _1)
	{
		return m_compDivineWeapon._0024Yld(_1, _1);
	}

	public bool _0024zld()
	{
		return m_compDivineWeapon._0024zld();
	}

	public CharDivineWeaponSimpleInfo _0024LoB()
	{
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = new CharDivineWeaponSimpleInfo();
		if (m_compDivineWeapon._0024wld())
		{
			charDivineWeaponSimpleInfo.SkillUnitId = m_compDivineWeapon._0024uld().SkillUnitId;
			charDivineWeaponSimpleInfo.SkillUnitLevel = m_compDivineWeaponCommon._0024coC();
			foreach (KeyValuePair<int, bool> item in m_compDivineWeapon._0024bLd())
			{
				if (item.Value)
				{
					charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Add(item.Key);
				}
			}
		}
		return charDivineWeaponSimpleInfo;
	}

	public CharInstanceStarCrystalInfo _0024moB()
	{
		return InstanceTransformer._0024MSb(_0024Vmd());
	}

	public CharInstanceGodDemonRefInfo _0024MoB()
	{
		return m_compGodDemonCommon._0024GoC();
	}

	public void _0024Zld(DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		m_compDivineWeapon._0024Zld(_1, _1, _1);
	}

	public void _0024aLd()
	{
		m_compDivineWeapon._0024aLd();
	}

	public void _0024ALd(int _1)
	{
		m_compDivineWeapon._0024ALd(_1);
	}

	public int _0024coC()
	{
		return m_compDivineWeaponCommon._0024coC();
	}

	public CharacterInnerForceInfo _0024Amd()
	{
		return m_compInnerPower._0024Amd();
	}

	public InnerForceRefinedInfo _0024bmd()
	{
		return m_compInnerPower._0024bmd();
	}

	public bool _0024Bmd(out int _1)
	{
		return m_compInnerPower._0024Bmd(out _1);
	}

	public void _0024cmd(InnerForceRefinedInfo _1)
	{
		m_compInnerPower._0024cmd(_1);
	}

	public bool _0024Cmd(int _1, out int _1)
	{
		return m_compInnerPower._0024Cmd(_1, out _1);
	}

	public void _0024dmd(int _1, bool _1)
	{
		m_compInnerPower._0024dmd(_1, _1);
	}

	public int _0024Dmd()
	{
		return m_compInnerPower._0024Dmd();
	}

	public bool _0024emd(int _1, out int _1)
	{
		return m_compInnerPower._0024emd(_1, out _1);
	}

	public List<ItemInfo> _0024Emd(int _1)
	{
		return m_compInnerPower._0024Emd(_1);
	}

	public void _0024fmd(int _1)
	{
		m_compInnerPower._0024fmd(_1);
	}

	public void _0024Fmd(int _1, out int _1, out int _1)
	{
		m_compInnerPower._0024Fmd(_1, out _1, out _1);
	}

	public bool _0024gmd(int _1, out int _1)
	{
		return m_compInnerPower._0024gmd(_1, out _1);
	}

	public void _0024Gmd(int _1)
	{
		m_compInnerPower._0024Gmd(_1);
	}

	public double _0024hmd()
	{
		return m_compInnerPower._0024hmd();
	}

	public ConfigDataInnerForceRefinedTemplateStageInfo _0024Hmd()
	{
		return m_compInnerPower._0024Hmd();
	}

	public bool _0024imd(int _1, out bool _1)
	{
		return m_compInnerPower._0024imd(_1, out _1);
	}

	public bool _0024Imd(int _1, out int _1)
	{
		return m_compInnerPower._0024Imd(_1, out _1);
	}

	public void _0024jmd(bool _1)
	{
		m_compInnerPower._0024jmd(_1);
	}

	public void _0024Jmd(int _1, int _1, int _1)
	{
		m_compInnerPower._0024Jmd(_1, _1, _1);
	}

	public void _0024kmd(bool _1, int _1)
	{
		m_compInnerPower._0024kmd(_1, _1);
	}

	public int _0024vLd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024vLd(_1);
	}

	public int _0024VLd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024VLd(_1);
	}

	public long _0024YNd(StatisticalDataType _1)
	{
		return _0024lIb._0024HNd(_1);
	}

	public ConfigDataInnerPowerUnitInfo _0024wLd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024wLd(_1);
	}

	public bool _0024WLd(InnerPowerBranch _1, out int _1, int _1 = -1)
	{
		return m_compInnerPower._0024WLd(_1, out _1);
	}

	public bool _0024xLd(InnerPowerBranch _1, out int _1)
	{
		return m_compInnerPower._0024xLd(_1, out _1);
	}

	public IEnumerable<ItemInfo> _0024XLd(InnerPowerBranch _1, int _1 = -1)
	{
		return m_compInnerPower._0024XLd(_1, _1);
	}

	public int _0024yLd(InnerPowerBranch _1)
	{
		return m_compInnerPower._0024yLd(_1);
	}

	public int _0024YLd()
	{
		return m_compInnerPower._0024YLd();
	}

	public bool _0024zLd()
	{
		return m_compInnerPower._0024zLd();
	}

	public int _0024ZLd(int _1)
	{
		return m_compInnerPower._0024ZLd(_1);
	}

	public List<int> _0024amd(InnerPowerBranch _1, int _1)
	{
		return m_compInnerPower._0024amd(_1, _1);
	}

	public void _0024ULd(int _1, FettersConditionType _1, int _1)
	{
		m_compFetterGroup._0024ULd(_1, _1, _1);
	}

	public Dictionary<int, int> _0024DOC()
	{
		return m_compStarCrystalCommon._0024DOC();
	}

	public int _0024eOC(int _1)
	{
		return m_compStarCrystalCommon._0024eOC(_1);
	}

	public int _0024EOC()
	{
		return m_compStarCrystalCommon._0024EOC();
	}

	public bool _0024Tmd(int _1, out int _1, out int _1)
	{
		return m_compStarCrystal._0024Tmd(_1, out _1, out _1);
	}

	public bool _0024vmd(int _1, out int _1, out int _1)
	{
		return m_compStarCrystal._0024vmd(_1, out _1, out _1);
	}

	public CharacterStarCrystalInfo _0024Vmd()
	{
		return m_compStarCrystal._0024Vmd();
	}

	public bool _0024tmd(int _1, out int _1)
	{
		return m_compStarCrystal._0024tmd(_1, out _1);
	}

	public bool _0024umd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024umd(_1, _1, out _1);
	}

	public bool _0024Umd(int _1, out int _1)
	{
		return m_compStarCrystal._0024Umd(_1, out _1);
	}

	public bool _0024wmd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024wmd(_1, _1, out _1);
	}

	public int _0024Wmd(int _1)
	{
		return m_compStarCrystal._0024Wmd(_1);
	}

	public bool _0024Zmd(int _1, CharacterStarCrystalCondenseLog _1, out int _1)
	{
		return m_compStarCrystal._0024Zmd(_1, _1, out _1);
	}

	public CharacterStarCrystalCondenseLog _0024aMd(int _1)
	{
		return m_compStarCrystal._0024aMd(_1);
	}

	public bool _0024xmd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024xmd(_1, _1, out _1);
	}

	public int _0024Xmd(int _1)
	{
		return m_compStarCrystal._0024Xmd(_1);
	}

	public Dictionary<PropertiesId, int> _0024ymd()
	{
		return m_compStarCrystal._0024ymd();
	}

	public bool _0024Ymd(int _1, int _1, out int _1)
	{
		return m_compStarCrystal._0024Ymd(_1, _1, out _1);
	}

	public void _0024zmd(int _1)
	{
		m_compStarCrystal._0024zmd(_1);
	}

	public int GetCharacterId()
	{
		return _0024MIC();
	}

	public Dictionary<InnerPowerBranch, int> GetBranch2Level()
	{
		return m_compInnerPowerCommon._0024uoC();
	}

	public int GetWeaponId()
	{
		return m_compWeapon._0024HMd().WeaponId;
	}

	public int GetWeaponCurGrade()
	{
		return _0024RiC();
	}

	public IEnumerable<int> GetInnerForceArcaneSkills(bool _1)
	{
		return m_compInnerPowerCommon._0024ToC(_1);
	}

	public bool IsInnerForcePointReachMax()
	{
		return _0024XJC();
	}

	public bool _0024rld(List<CharConditionInfo> _1, out int _1)
	{
		return m_compCondition._0024rld(_1, out _1);
	}

	public bool _0024UiC()
	{
		return m_compGodDemonCommon._0024UiC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024viC()
	{
		return m_compGodDemonCommon._0024viC();
	}

	public bool _0024ViC(bool _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024ViC(_1, _1, out _1);
	}

	public int _0024wiC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024wiC(_1, _1);
	}

	public int _0024WiC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024WiC(_1, _1);
	}

	public bool _0024xiC(bool _1, out ActorSign _1)
	{
		return m_compGodDemonCommon._0024xiC(_1, out _1);
	}

	public int _0024XiC(bool _1, List<int> _1 = null)
	{
		return m_compGodDemonCommon._0024XiC(_1, _1);
	}

	public int _0024yiC(bool _1, List<int> _1, ActorSign _1)
	{
		return m_compGodDemonCommon._0024yiC(_1, _1, _1);
	}

	public List<int> _0024YiC(bool _1)
	{
		return m_compGodDemonCommon._0024YiC(_1);
	}

	public List<int> _0024ziC(bool _1)
	{
		return m_compGodDemonCommon._0024ziC(_1);
	}

	public void _0024ZiC(bool _1, ActorSign? _1, int? _1)
	{
		m_compGodDemonCommon._0024ZiC(_1, _1, _1);
	}

	public bool _0024aIC(bool _1, int _1, int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024aIC(_1, _1, _1, _1, out _1);
	}

	public int _0024AIC(bool _1, int _1, int _1, int _1)
	{
		return m_compGodDemonCommon._0024AIC(_1, _1, _1, _1);
	}

	public void _0024bIC(int _1)
	{
		m_compGodDemonCommon._0024bIC(_1);
	}

	public IEnumerable<int> _0024BIC()
	{
		return m_compGodDemonCommon._0024BIC();
	}

	public int _0024cIC(int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024cIC(_1, _1, out _1);
	}
}
