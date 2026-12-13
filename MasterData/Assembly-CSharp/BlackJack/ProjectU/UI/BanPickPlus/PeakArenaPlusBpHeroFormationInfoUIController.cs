using System;
using System.Collections.Generic;
using System.Globalization;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpHeroFormationInfoUIController : UIControllerBase
{
	private StaticActor m_staticActor;

	private BattleActorInfo m_battleActor;

	private ConfigDataCharacterInfo m_charConf;

	private bool m_isFriendAidActor;

	private CharacterDetailDataType m_charDataType;

	private bool m_isCharShow;

	private bool m_isEquipShow;

	private bool m_positionIsLeft = true;

	private SkillDescUIController m_descUIController;

	private readonly List<SkillUIItem> m_skillItems = new List<SkillUIItem>();

	private const int SoulCount = 3;

	private readonly List<SoulItemInfo> m_soulItems = new List<SoulItemInfo>();

	private CommonItemIconUIController[] m_soulStoneCtrls;

	private EquipItemUIController m_equipOfHead;

	private EquipItemUIController m_equipOfBody;

	private EquipItemUIController m_equipOfBelt;

	private EquipItemUIController m_equipOfHand;

	private BanPickPlusGodDemonPanelUIController m_godDemonPanelCtrl;

	private bool m_isGodDemonPanelShow = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_mainRootUIController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_transform;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bgBtn;

	[AutoBind("./Main (1)", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_formationInfoState;

	[AutoBind("./Main (1)/HunLianButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_godDemonLinkBtn;

	[AutoBind("./Main (1)/HunLianGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_godDemonLinkPanelState;

	[AutoBind("./Main (1)/Base/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_typeGroup;

	[AutoBind("./Main (1)/Base/HeadGroup/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_actorHeadIcon;

	[AutoBind("./Main (1)/Base/BloodGroup/BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodBar;

	[AutoBind("./Main (1)/Base/BloodGroup/BloodBar/Blood/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodText;

	[AutoBind("./Main (1)/Base/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_propertyDummy;

	[AutoBind("./Main (1)/Base/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Main (1)/Base/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./Main (1)/Detail/AttackRange/Text1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_attackRangeValue;

	[AutoBind("./Main (1)/Detail/PropertyGroup/PhysicalAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalAttackValue;

	[AutoBind("./Main (1)/Detail/PropertyGroup/PhysicalArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalArmorValue;

	[AutoBind("./Main (1)/Detail/PropertyGroup/Critical/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_craftValue;

	[AutoBind("./Main (1)/Detail/Movement/Text1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_movementValue;

	[AutoBind("./Main (1)/Detail/PropertyGroup/MagicAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicAttackValue;

	[AutoBind("./Main (1)/Detail/PropertyGroup/MagicArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicArmorValue;

	[AutoBind("./Main (1)/Detail/SkillGroup/SkillContent/TalentPassiveSkill", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_talentSkill;

	[AutoBind("./Main (1)/Detail/SkillGroup/SkillContent/TalentPassiveSkill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_talentSkillImage;

	[AutoBind("./Main (1)/Detail/SkillGroup/SkillContent/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_activeSkill1;

	[AutoBind("./Main (1)/Detail/SkillGroup/SkillContent/Skill2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_activeSkill2;

	[AutoBind("./Main (1)/Detail/SkillGroup/SkillContent/Skill3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_activeSkill3;

	[AutoBind("./Main (1)/Detail/WeaponAndSoulStoneGroup/1stSoulitem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_equipIcon;

	[AutoBind("./Main (1)/Detail/WeaponAndSoulStoneGroup/1stSoulitem/LevelRoot ", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipLevelGroup;

	[AutoBind("./Main (1)/Detail/WeaponAndSoulStoneGroup/1stSoulitem/LevelRoot /LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_equipLevelText;

	[AutoBind("./Main (1)/Detail/WeaponAndSoulStoneGroup/ItemLayout/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_stoneItemDummy1;

	[AutoBind("./Main (1)/Detail/WeaponAndSoulStoneGroup/ItemLayout/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_stoneItemDummy2;

	[AutoBind("./Main (1)/Detail/WeaponAndSoulStoneGroup/ItemLayout/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_stoneItemDummy3;

	[AutoBind("./Main (1)/Detail/EquipGroup/ItemLayout/ItemDummy/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem1;

	[AutoBind("./Main (1)/Detail/EquipGroup/ItemLayout/ItemDummy2/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem2;

	[AutoBind("./Main (1)/Detail/EquipGroup/ItemLayout/ItemDummy3/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem3;

	[AutoBind("./Main (1)/Detail/EquipGroup/ItemLayout/ItemDummy4/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skillDescButton", OnClickSkillDescButton);
		m_bgBtn.AddClickListener(OnBGBtnClick);
		m_mainRootUIController.SetActiveSafely(_1: false);
		m_isCharShow = false;
		Singleton<EventManager>.Instance._0024sNb<int, SkillTypeEnum, int, bool>(EventID.Formation_UpdateActorSkill, OnActorSkillChange);
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillUIItem>(m_activeSkill3));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillUIItem>(m_activeSkill2));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillUIItem>(m_activeSkill1));
		m_equipOfHead = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem1);
		m_equipOfHead.m_onClickEquip = OnEquipClick;
		m_equipOfBody = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem2);
		m_equipOfBody.m_onClickEquip = OnEquipClick;
		m_equipOfBelt = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem3);
		m_equipOfBelt.m_onClickEquip = OnEquipClick;
		m_equipOfHand = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem4);
		m_equipOfHand.m_onClickEquip = OnEquipClick;
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		Transform[] array = new Transform[3] { m_stoneItemDummy1, m_stoneItemDummy2, m_stoneItemDummy3 };
		m_soulStoneCtrls = new CommonItemIconUIController[array.Length];
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i] = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, array[i]));
			m_soulStoneCtrls[i].Init();
			int idx = i;
			m_soulStoneCtrls[i].RegisterItemClickEvent((UIControllerBase uIControllerBase) =>
			{
				OnSoulStoneClick(idx, uIControllerBase);
			});
		}
		m_godDemonPanelCtrl = m_formationInfoState.gameObject.AddPrefabController<BanPickPlusGodDemonPanelUIController>();
		m_godDemonPanelCtrl.ActionOnFoldBtnClick = OnGodDemonFoldBtnClick;
		m_godDemonLinkBtn.AddClickListener(OnGodDemonUnfoldBtnClick);
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024UNb<int, SkillTypeEnum, int, bool>(EventID.Formation_UpdateActorSkill, OnActorSkillChange);
		m_isCharShow = false;
		m_isEquipShow = false;
		m_charConf = null;
		m_isFriendAidActor = false;
		base.Clear();
		if (m_descUIController != null)
		{
			m_descUIController.Clear();
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].Clear();
			m_soulStoneCtrls[i] = null;
		}
		m_equipOfHead.Clear();
		m_equipOfHead = null;
		m_equipOfBody.Clear();
		m_equipOfBody = null;
		m_equipOfBelt.Clear();
		m_equipOfBelt = null;
		m_equipOfHand.Clear();
		m_equipOfHand = null;
	}

	public void ShowAndUpdateInfo(StaticActor _1, Vector2? _1 = null, bool _1 = true, bool _1 = false, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		m_isCharShow = true;
		m_battleActor = null;
		m_staticActor = _1;
		m_charDataType = _1;
		if (m_staticActor == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_staticActor._0024MIC());
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = m_charConf == null || m_charConf.ID != m_staticActor._0024MIC() || m_staticActor._0024oLD() == StaticActorSourceFromType.Mercenary;
		m_charConf = configDataCharacterInfo;
		m_actorHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataCharacterInfo.GetCharacterHeadIconPath(m_staticActor._0024NIC()));
		m_bloodText.text = string.Format("{0}/{0}", m_staticActor._0024WoC());
		m_bloodBar.value = 1f;
		m_levelText.text = m_staticActor._0024bFC().ToString();
		m_name.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
		m_typeGroup.SetToUIStateExtra("We");
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy.transform);
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_staticActor._0024Smd();
		if (configDataSkillRangeInfo != null)
		{
			string text = (configDataCharacterInfo.IsGiantism ? configDataSkillRangeInfo.BossSkillSelectRangeStrKey : configDataSkillRangeInfo.SkillSelectRangeStrKey);
			m_attackRangeValue.text = ConfigDataUtils._0024MGb(text);
		}
		else
		{
			m_attackRangeValue.text = "Config Error";
		}
		m_physicalAttackValue.text = m_staticActor.GetAttack().ToString();
		m_physicalArmorValue.text = m_staticActor._0024SfC().ToString();
		m_craftValue.text = m_staticActor._0024BUb().ToString();
		m_movementValue.text = ((float)(int)(long)m_staticActor._0024WfC() / 1000f).ToString(CultureInfo.CurrentCulture);
		m_magicAttackValue.text = m_staticActor.GetSpirit().ToString();
		m_magicArmorValue.text = m_staticActor._0024TfC().ToString();
		foreach (SkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num = 0;
		foreach (int item in m_staticActor._0024khC())
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			if (configDataSkillInfo != null)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataSkillInfo.Icon, SkillTypeEnum.PositiveSkill);
				num++;
			}
		}
		foreach (int item2 in m_staticActor._0024NhC())
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataPassiveSkillInfo.Icon, SkillTypeEnum.PassiveSkill);
				num++;
			}
		}
		m_talentSkill.SetActiveSafely(_1: false);
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_staticActor._0024YoC());
		if (configDataPassiveSkillInfo2 != null)
		{
			m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo2.Icon);
			m_talentSkill.SetActiveSafely(_1: true);
		}
		_ = m_positionIsLeft;
		if (_1.HasValue)
		{
			m_positionIsLeft = _1.Value.x < (float)Screen.width / 2f;
			m_transform.SetLocalPositionY(_1.Value.y);
			m_transform.SetLocalPositionX(m_positionIsLeft ? (_1.Value.x + 50f) : (_1.Value.x - 50f));
		}
		if (flag || m_isFriendAidActor != _1)
		{
			m_isEquipShow = false;
			m_isFriendAidActor = _1;
		}
		UpdateAndShowActorEquipInfo(_1, m_charDataType, _1);
		m_formationInfoState.SetToUIStateExtra("Self", _1: true, _1: true, (bool flag2) =>
		{
			if (flag2)
			{
				m_mainRootUIController.SetActiveSafely(_1: true);
			}
		});
	}

	public void ShowGodDemonLinkPanel(StaticActor _1, CharInstanceGodDemonRefInfo _1, Vector2? _1 = null, bool _1 = true)
	{
		if (_1.HasValue)
		{
			m_positionIsLeft = _1.Value.x < (float)Screen.width / 2f;
			m_transform.SetLocalPositionY(_1.Value.y);
			m_transform.SetLocalPositionX(m_positionIsLeft ? (_1.Value.x + 50f) : (_1.Value.x - 50f));
		}
		UTuple<ActorSign, ActorSign> selfGodDemonLinkProperty = GetSelfGodDemonLinkProperty(_1);
		UTuple<ActorSign, ActorSign> enemyGodDemonLinkProperty = GetEnemyGodDemonLinkProperty(_1);
		m_godDemonPanelCtrl.FillInfo(selfGodDemonLinkProperty, enemyGodDemonLinkProperty);
		GodDemonFoldShowOrClose(true, true, false);
		m_formationInfoState.SetToUIStateExtra(_1 ? "Self" : "Ememy", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				m_mainRootUIController.SetActiveSafely(_1: true);
			}
		});
	}

	private UTuple<ActorSign, ActorSign> GetSelfGodDemonLinkProperty(StaticActor _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ActorSign attackSlotAddSign = GodDemonUIUtil.GetAttackSlotAddSign(_1);
		ActorSign defenseSlotAddSign = GodDemonUIUtil.GetDefenseSlotAddSign(_1);
		return new UTuple<ActorSign, ActorSign>(attackSlotAddSign, defenseSlotAddSign);
	}

	private UTuple<ActorSign, ActorSign> GetEnemyGodDemonLinkProperty(CharInstanceGodDemonRefInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ActorSign actorSign = ActorSign.ActorSign_Unknow;
		if (_1.GodDemonAttackLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonAttackLink.Value.JoinCharId);
				if (configDataCharacterInfo != null)
				{
					actorSign = configDataCharacterInfo.ActorSign;
					break;
				}
			}
		}
		ActorSign actorSign2 = ActorSign.ActorSign_Unknow;
		if (_1.GodDemonDefendLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonDefendLink.Value.JoinCharId);
				if (configDataCharacterInfo2 != null)
				{
					actorSign2 = configDataCharacterInfo2.ActorSign;
					break;
				}
			}
		}
		return new UTuple<ActorSign, ActorSign>(actorSign, actorSign2);
	}

	public void ShowAndUpdateInfoWithBattleActor(BattleActorInfo _1, Vector2? _1 = null, bool _1 = false, StaticActor _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		BattleActorInfoManager.Instance.UpdateActorHp(_1.BattleActor);
		m_isCharShow = true;
		m_battleActor = _1;
		m_staticActor = _1;
		m_charDataType = _1;
		if (m_battleActor != null)
		{
			bool num = m_charConf == null || m_charConf.ID != m_battleActor.CharacterId || !_1.BattleActor._0024EIC();
			m_charConf = m_battleActor.CharacterInfo;
			m_actorHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(_1.CharacterShowInfo.Head);
			m_bloodText.text = $"{_1.Hp}/{_1.MaxHp}";
			m_bloodBar.value = (float)_1.Hp * 1f / (float)_1.MaxHp;
			m_levelText.text = _1.Level.ToString();
			m_name.text = _1.Name;
			string text;
			if (CharacterUtil.IsURLCollectionChr(_1.CharacterId))
			{
				text = "DianCang";
			}
			else if (TeamUtility.IsHostTeamActorId(_1.ActorId))
			{
				text = "We";
			}
			else
			{
				text = (TeamUtility.IsFriendTeamActorId(_1.ActorId) ? "Friend" : "Enemy");
			}
			m_typeGroup.SetToUIStateExtra(text);
			ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy.transform);
			ActorSkillBase normalSkill = _1.NormalSkill;
			ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(normalSkill._0024dEA());
			if (skillRangeInfoBySkillFormType != null)
			{
				string text2 = (m_charConf.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
				m_attackRangeValue.text = ConfigDataUtils._0024MGb(text2);
			}
			m_physicalAttackValue.text = normalSkill._0024kdA().ToString();
			m_physicalArmorValue.text = normalSkill._0024mdA().ToString();
			m_craftValue.text = ((int)(long)normalSkill._0024KdA() / 10).ToString();
			m_movementValue.text = _1._0024Otb().ToString();
			m_magicAttackValue.text = normalSkill._0024LdA().ToString();
			m_magicArmorValue.text = normalSkill._0024MdA().ToString();
			m_talentSkill.SetActiveSafely(_1: true);
			InitializeActorSkills(_1.ActorId);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1.TalentPassiveSkillId);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo.Icon);
				m_talentSkill.SetActiveSafely(_1: true);
			}
			else
			{
				m_talentSkill.SetActiveSafely(_1: false);
			}
			_ = m_positionIsLeft;
			if (_1.HasValue)
			{
				m_positionIsLeft = _1.Value.x > (float)Screen.width / 2f;
				m_transform.localPosition = _1.Value;
			}
			bool flag;
			if (BattleHelper._0024sUb())
			{
				int curActivityEntryId = YunShanBigMapUIUtil.GetCurActivityEntryId();
				flag = GameStaticVar.gamePlayer._0024LeD(curActivityEntryId, _1.CharacterId) != null;
			}
			else
			{
				flag = GameStaticVar.gamePlayer._0024qmD(_1.CharacterId) != null;
			}
			flag &= TeamUtility.IsHostTeamActor(_1);
			_1._0024ztb();
			if (num || m_isFriendAidActor != _1)
			{
				m_isFriendAidActor = _1;
				m_isEquipShow = false;
			}
			UpdateAndShowActorEquipInfo(_1, null, m_charDataType, _1);
			m_mainRootUIController.SetActiveSafely(_1: true);
		}
	}

	public void ShowAndUpdateInfoWithCharId(int _1, int _1 = 0, Vector2? _1 = null, bool _1 = true, bool _1 = false)
	{
		m_isCharShow = true;
		m_battleActor = null;
		m_staticActor = null;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = m_charConf == null || m_charConf.ID != _1;
		m_charConf = configDataCharacterInfo;
		ConfigDataCharPropertiesTemplate charPropTemplateInfo = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0));
		if (charPropTemplateInfo == null)
		{
			return;
		}
		Func<PropertiesId, int> func = (PropertiesId propertiesId) =>
		{
			foreach (CommonPropertyInfo properties in charPropTemplateInfo.PropertiesList)
			{
				if (properties.Id == propertiesId)
				{
					return properties.Value;
				}
			}
			return 0;
		};
		if (_1 <= 0)
		{
			_1 = charPropTemplateInfo.StartLevel;
		}
		m_actorHeadIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		m_bloodText.text = string.Format("{0}/{0}", func(PropertiesId.PropertiesId_HpBaseMax));
		m_bloodBar.value = 1f;
		m_levelText.text = _1.ToString();
		m_name.text = configDataCharacterInfo.Name;
		m_typeGroup.SetToUIStateExtra("We");
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy.transform);
		ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataCharacterInfo.InitNormalSkillId).GridSelectFormType);
		if (skillRangeInfoBySkillFormType != null)
		{
			m_attackRangeValue.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
		}
		else
		{
			m_attackRangeValue.text = "Config Error";
		}
		m_physicalAttackValue.text = func(PropertiesId.PropertiesId_AttackBase).ToString();
		m_physicalArmorValue.text = func(PropertiesId.PropertiesId_PhysicDefendBase).ToString();
		m_craftValue.text = func(PropertiesId.PropertiesId_CriticalBaseAdd).ToString();
		m_movementValue.text = ((float)func(PropertiesId.PropertiesId_MovePointBaseMax) / 1000f).ToString(CultureInfo.CurrentCulture);
		m_magicAttackValue.text = func(PropertiesId.PropertiesId_SpiritBase).ToString();
		m_magicArmorValue.text = func(PropertiesId.PropertiesId_MagicDefendBase).ToString();
		foreach (SkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num = 0;
		foreach (int initSkillId in configDataCharacterInfo.InitSkillIdList)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(initSkillId);
			if (configDataSkillInfo != null)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataSkillInfo.Icon, SkillTypeEnum.PositiveSkill);
				num++;
			}
		}
		foreach (int initPassiveSkillId in configDataCharacterInfo.InitPassiveSkillIdList)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(initPassiveSkillId);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataPassiveSkillInfo.Icon, SkillTypeEnum.PassiveSkill);
				num++;
			}
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo((configDataCharacterInfo.StarSkillIdList.Count > 0) ? configDataCharacterInfo.StarSkillIdList.get_Item(0) : 0);
		m_talentSkill.SetActiveSafely(configDataPassiveSkillInfo2 != null);
		if (configDataPassiveSkillInfo2 != null)
		{
			m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo2.Icon);
		}
		if (_1.HasValue)
		{
			m_positionIsLeft = _1.Value.x < (float)Screen.width / 2f;
			m_transform.localPosition = _1.Value;
		}
		m_mainRootUIController.SetActiveSafely(_1: true);
		if (flag || m_isFriendAidActor != _1)
		{
			m_isEquipShow = false;
			m_isFriendAidActor = _1;
		}
	}

	private void InitializeActorSkills(int _1)
	{
		if (!m_isCharShow || m_battleActor == null || m_battleActor.ActorId != _1)
		{
			return;
		}
		foreach (SkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num = 0;
		foreach (SkillWrap positiveSkill in m_battleActor.PositiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(positiveSkill.SkillId);
			if (configDataSkillInfo == null)
			{
				Debug.LogError("[Skill] 主动技能配置信息不存在 id: " + positiveSkill);
				continue;
			}
			m_skillItems.get_Item(num).UpdateInfo(configDataSkillInfo.Icon, SkillTypeEnum.PositiveSkill);
			num++;
		}
		foreach (SkillWrap passiveSkill in m_battleActor.PassiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(passiveSkill.SkillId);
			if (configDataPassiveSkillInfo == null)
			{
				Debug.LogError("[Skill] 被动技能配置信息不存在 id: " + passiveSkill.SkillId);
			}
			else if (configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataPassiveSkillInfo.Icon, SkillTypeEnum.PassiveSkill);
				num++;
			}
		}
	}

	private void OnClickSkillDescButton(UIControllerBase _1)
	{
		if (m_descUIController == null)
		{
			GameObject asset = base.gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("SkillDescUIPrefab");
			if (asset == null)
			{
				Debug.LogError("对象获取失败: SkillDescUIPrefab");
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, transform);
			m_descUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(gameObject);
		}
		if (m_descUIController != null)
		{
			if (m_battleActor != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_battleActor, m_positionIsLeft, _1: true);
			}
			else if (m_staticActor != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_staticActor, m_positionIsLeft, _1: true);
			}
			else if (m_charConf != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_charConf, m_positionIsLeft, _1: true);
			}
		}
	}

	private void OnBGBtnClick()
	{
		m_mainRootUIController.SetActiveSafely(_1: false);
	}

	private void OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		InitializeActorSkills(_1);
	}

	private void OnSoulStoneClick(int _1, UIControllerBase _1)
	{
		if (m_soulItems.Count > _1 && m_soulItems.get_Item(_1) != null && m_soulItems.get_Item(_1)._0024dhd() is SoulItemInfo soulItemInfo)
		{
			soulItemInfo.InstanceId = 0L;
			SoulStoneDesTask.StartTask(soulItemInfo, _1.gameObject);
		}
	}

	private void OnEquipClick(GameObject _1, CharacterEquipInfo _1, StaticActor _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.ScrollId) != null)
		{
			EnchantmentTipUITask.StartUITask(_1, EnchantmentTipMode.InBattleTipMode, _1, null, null, _1);
		}
	}

	public void UpdateAndShowActorEquipInfo(StaticActor _1, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024SiC(_1._0024RiC());
		if (configDataWeaponGradeInfo != null)
		{
			int num = _1._0024QiC();
			m_equipLevelText.text = num.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(_1: true);
			m_equipIcon.SetActiveSafely(_1: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(_1: false);
			m_equipIcon.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(_1: false);
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024gMd();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[j];
			if (keyValuePair.Key == WeaponSlotStatus.Inlayed)
			{
				m_soulStoneCtrls[j].SetActiveSafely(_1: true);
				SetSoulStoneItemInfo(m_soulStoneCtrls[j], keyValuePair.Value, _1, _1);
				m_soulStoneCtrls[j].SetLock(_1: false);
				m_soulStoneCtrls[j].SetInsertHero(_1._0024MIC());
			}
		}
		m_equipOfHead.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Cuirass));
		m_equipOfBody.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Helmet));
		m_equipOfBelt.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Hangings));
		m_equipOfHand.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Utensil));
		UpdateCurrentSoulItems(_1);
	}

	public void UpdateAndShowActorEquipInfo(BattleActorInfo _1, StaticActor _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1.BattleActor._0024RiC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1.BattleActor._0024SiC(num);
		if (configDataWeaponGradeInfo != null)
		{
			int num2 = _1.BattleActor._0024QiC();
			m_equipLevelText.text = num2.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(_1: true);
			m_equipIcon.SetActiveSafely(_1: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(_1: false);
			m_equipIcon.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(_1: false);
		}
		SoulItemInfo[] array = _1.BattleActor._0024riC();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			SoulItemInfo soulItemInfo = array[j];
			if (soulItemInfo != null)
			{
				m_soulStoneCtrls[j].SetActiveSafely(_1: true);
				SetSoulStoneItemInfo(m_soulStoneCtrls[j], soulItemInfo, _1, _1);
				m_soulStoneCtrls[j].SetLock(_1: false);
				m_soulStoneCtrls[j].SetInsertHero(_1.CharacterId);
			}
		}
		CharInstanceInfo charInstanceInfo = _1.BattleActor._0024mI();
		if (charInstanceInfo != null && charInstanceInfo.m_equips != null)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Cuirass);
			m_equipOfHead.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo));
			CharacterEquipInstanceInfo characterEquipInstanceInfo2 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Helmet);
			m_equipOfBody.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo2));
			CharacterEquipInstanceInfo characterEquipInstanceInfo3 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Hangings);
			m_equipOfBelt.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo3));
			CharacterEquipInstanceInfo characterEquipInstanceInfo4 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Utensil);
			m_equipOfHand.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo4));
		}
		UpdateCurrentSoulItems(_1);
	}

	private static void SetSoulStoneItemInfo(CommonItemIconUIController _1, SoulItemInfo _1, CharacterDetailDataType _1, EquipSeparatorType _1)
	{
		if (_1 == CharacterDetailDataType.EquipSeparator && _1 != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.SetItemInfo(_1, _1, _1: false);
		}
		else
		{
			_1.SetItemInfo(_1, _1: false, _1);
		}
	}

	private void UpdateCurrentSoulItems(StaticActor _1)
	{
		m_soulItems.Clear();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024gMd();
		for (int i = 0; i < 3; i++)
		{
			SoulItemInfo item = null;
			if (array.Length > i && array[i].Key == WeaponSlotStatus.Inlayed)
			{
				item = array[i].Value;
			}
			m_soulItems.Add(item);
		}
	}

	private void UpdateCurrentSoulItems(BattleActorInfo _1)
	{
		m_soulItems.Clear();
		if (_1 == null || _1.BattleActor == null)
		{
			return;
		}
		SoulItemInfo[] array = _1.BattleActor._0024riC();
		for (int i = 0; i < 3; i++)
		{
			SoulItemInfo item = null;
			if (array.Length > i)
			{
				item = array[i];
			}
			m_soulItems.Add(item);
		}
	}

	public void GodDemonFoldShowOrClose(bool _1, bool _1 = true, bool _1 = false)
	{
		m_godDemonLinkPanelState.SetToUIStateExtra(_1 ? "Show" : "Close", _1);
		m_godDemonLinkBtn.SetActiveSafely(!_1 & _1);
		m_isGodDemonPanelShow = _1;
	}

	private void OnGodDemonFoldBtnClick()
	{
		GodDemonFoldShowOrClose(false, true, false);
	}

	private void OnGodDemonUnfoldBtnClick()
	{
		GodDemonFoldShowOrClose(true, true, false);
	}
}
