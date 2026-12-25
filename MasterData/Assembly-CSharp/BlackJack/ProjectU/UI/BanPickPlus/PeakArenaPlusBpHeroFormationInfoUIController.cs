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
		m_mainRootUIController.SetActiveSafely(p2: false);
		m_isCharShow = false;
		Singleton<EventManager>.Instance._0024yob<int, SkillTypeEnum, int, bool>(EventID.Formation_UpdateActorSkill, OnActorSkillChange);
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
			m_soulStoneCtrls[i].RegisterItemClickEvent((UIControllerBase p1) =>
			{
				OnSoulStoneClick(idx, p1);
			});
		}
		m_godDemonPanelCtrl = m_formationInfoState.gameObject.AddPrefabController<BanPickPlusGodDemonPanelUIController>();
		m_godDemonPanelCtrl.ActionOnFoldBtnClick = OnGodDemonFoldBtnClick;
		m_godDemonLinkBtn.AddClickListener(OnGodDemonUnfoldBtnClick);
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024AOb<int, SkillTypeEnum, int, bool>(EventID.Formation_UpdateActorSkill, OnActorSkillChange);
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

	public void ShowAndUpdateInfo(StaticActor p1, Vector2? p2 = null, bool p3 = true, bool p4 = false, CharacterDetailDataType p5 = CharacterDetailDataType.Normal, EquipSeparatorType p6 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		m_isCharShow = true;
		m_battleActor = null;
		m_staticActor = p1;
		m_charDataType = p5;
		if (m_staticActor == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_staticActor._0024IJC());
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = m_charConf == null || m_charConf.ID != m_staticActor._0024IJC() || m_staticActor._0024qMD() == StaticActorSourceFromType.Mercenary;
		m_charConf = configDataCharacterInfo;
		m_actorHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataCharacterInfo.GetCharacterHeadIconPath(m_staticActor._0024JJC()));
		m_bloodText.text = string.Format("{0}/{0}", m_staticActor._0024vpC());
		m_bloodBar.value = 1f;
		m_levelText.text = m_staticActor._0024WgC().ToString();
		m_name.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		m_typeGroup.SetToUIStateExtra("We");
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy.transform);
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_staticActor._0024Und();
		if (configDataSkillRangeInfo != null)
		{
			string p7 = (configDataCharacterInfo.IsGiantism ? configDataSkillRangeInfo.BossSkillSelectRangeStrKey : configDataSkillRangeInfo.SkillSelectRangeStrKey);
			m_attackRangeValue.text = ConfigDataUtils._0024Shb(p7);
		}
		else
		{
			m_attackRangeValue.text = "Config Error";
		}
		m_physicalAttackValue.text = m_staticActor.GetAttack().ToString();
		m_physicalArmorValue.text = m_staticActor._0024ogC().ToString();
		m_craftValue.text = m_staticActor._0024jvb().ToString();
		m_movementValue.text = ((float)(int)(long)m_staticActor._0024sgC() / 1000f).ToString(CultureInfo.CurrentCulture);
		m_magicAttackValue.text = m_staticActor.GetSpirit().ToString();
		m_magicArmorValue.text = m_staticActor._0024pgC().ToString();
		foreach (SkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num = 0;
		foreach (int item in m_staticActor._0024giC())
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
		foreach (int item2 in m_staticActor._0024JiC())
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
		m_talentSkill.SetActiveSafely(p2: false);
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_staticActor._0024xpC());
		if (configDataPassiveSkillInfo2 != null)
		{
			m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo2.Icon);
			m_talentSkill.SetActiveSafely(p2: true);
		}
		_ = m_positionIsLeft;
		if (p2.HasValue)
		{
			m_positionIsLeft = p2.Value.x < (float)Screen.width / 2f;
			m_transform.SetLocalPositionY(p2.Value.y);
			m_transform.SetLocalPositionX(m_positionIsLeft ? (p2.Value.x + 50f) : (p2.Value.x - 50f));
		}
		if (flag || m_isFriendAidActor != p4)
		{
			m_isEquipShow = false;
			m_isFriendAidActor = p4;
		}
		UpdateAndShowActorEquipInfo(p1, m_charDataType, p6);
		m_formationInfoState.SetToUIStateExtra("Self", p2: true, p3: true, (bool flag2) =>
		{
			if (flag2)
			{
				m_mainRootUIController.SetActiveSafely(p2: true);
			}
		});
	}

	public void ShowGodDemonLinkPanel(StaticActor p1, CharInstanceGodDemonRefInfo p2, Vector2? p3 = null, bool p4 = true)
	{
		if (p3.HasValue)
		{
			m_positionIsLeft = p3.Value.x < (float)Screen.width / 2f;
			m_transform.SetLocalPositionY(p3.Value.y);
			m_transform.SetLocalPositionX(m_positionIsLeft ? (p3.Value.x + 50f) : (p3.Value.x - 50f));
		}
		UTuple<ActorSign, ActorSign> selfGodDemonLinkProperty = GetSelfGodDemonLinkProperty(p1);
		UTuple<ActorSign, ActorSign> enemyGodDemonLinkProperty = GetEnemyGodDemonLinkProperty(p2);
		m_godDemonPanelCtrl.FillInfo(selfGodDemonLinkProperty, enemyGodDemonLinkProperty);
		GodDemonFoldShowOrClose(p1: true);
		m_formationInfoState.SetToUIStateExtra(p4 ? "Self" : "Ememy", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				m_mainRootUIController.SetActiveSafely(p2: true);
			}
		});
	}

	private UTuple<ActorSign, ActorSign> GetSelfGodDemonLinkProperty(StaticActor p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ActorSign attackSlotAddSign = GodDemonUIUtil.GetAttackSlotAddSign(p1);
		ActorSign defenseSlotAddSign = GodDemonUIUtil.GetDefenseSlotAddSign(p1);
		return new UTuple<ActorSign, ActorSign>(attackSlotAddSign, defenseSlotAddSign);
	}

	private UTuple<ActorSign, ActorSign> GetEnemyGodDemonLinkProperty(CharInstanceGodDemonRefInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ActorSign p2 = ActorSign.ActorSign_Unknow;
		if (p1.GodDemonAttackLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonAttackLink.Value.JoinCharId);
				if (configDataCharacterInfo != null)
				{
					p2 = configDataCharacterInfo.ActorSign;
					break;
				}
			}
		}
		ActorSign p3 = ActorSign.ActorSign_Unknow;
		if (p1.GodDemonDefendLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonDefendLink.Value.JoinCharId);
				if (configDataCharacterInfo2 != null)
				{
					p3 = configDataCharacterInfo2.ActorSign;
					break;
				}
			}
		}
		return new UTuple<ActorSign, ActorSign>(p2, p3);
	}

	public void ShowAndUpdateInfoWithBattleActor(BattleActorInfo p1, Vector2? p2 = null, bool p3 = false, StaticActor p4 = null, CharacterDetailDataType p5 = CharacterDetailDataType.Normal, EquipSeparatorType p6 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		BattleActorInfoManager.Instance.UpdateActorHp(p1.BattleActor);
		m_isCharShow = true;
		m_battleActor = p1;
		m_staticActor = p4;
		m_charDataType = p5;
		if (m_battleActor != null)
		{
			bool num = m_charConf == null || m_charConf.ID != m_battleActor.CharacterId || !p1.BattleActor._0024AJC();
			m_charConf = m_battleActor.CharacterInfo;
			m_actorHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(p1.CharacterShowInfo.Head);
			m_bloodText.text = $"{p1.Hp}/{p1.MaxHp}";
			m_bloodBar.value = (float)p1.Hp * 1f / (float)p1.MaxHp;
			m_levelText.text = p1.Level.ToString();
			m_name.text = p1.Name;
			string p7;
			if (CharacterUtil.IsURLCollectionChr(p1.CharacterId))
			{
				p7 = "DianCang";
			}
			else if (TeamUtility.IsHostTeamActorId(p1.ActorId))
			{
				p7 = "We";
			}
			else
			{
				p7 = (TeamUtility.IsFriendTeamActorId(p1.ActorId) ? "Friend" : "Enemy");
			}
			m_typeGroup.SetToUIStateExtra(p7);
			ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy.transform);
			ActorSkillBase normalSkill = p1.NormalSkill;
			ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(normalSkill._0024HEA());
			if (skillRangeInfoBySkillFormType != null)
			{
				string p8 = (m_charConf.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
				m_attackRangeValue.text = ConfigDataUtils._0024Shb(p8);
			}
			m_physicalAttackValue.text = normalSkill._0024pdA().ToString();
			m_physicalArmorValue.text = normalSkill._0024rdA().ToString();
			m_craftValue.text = ((int)(long)normalSkill._0024PdA() / 10).ToString();
			m_movementValue.text = p1._0024wTb().ToString();
			m_magicAttackValue.text = normalSkill._0024QdA().ToString();
			m_magicArmorValue.text = normalSkill._0024RdA().ToString();
			m_talentSkill.SetActiveSafely(p2: true);
			InitializeActorSkills(p1.ActorId);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1.TalentPassiveSkillId);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo.Icon);
				m_talentSkill.SetActiveSafely(p2: true);
			}
			else
			{
				m_talentSkill.SetActiveSafely(p2: false);
			}
			_ = m_positionIsLeft;
			if (p2.HasValue)
			{
				m_positionIsLeft = p2.Value.x > (float)Screen.width / 2f;
				m_transform.localPosition = p2.Value;
			}
			bool flag;
			if (BattleHelper._0024Zvb())
			{
				int curActivityEntryId = YunShanBigMapUIUtil.GetCurActivityEntryId();
				flag = GameStaticVar.gamePlayer._0024NfD(curActivityEntryId, p1.CharacterId) != null;
			}
			else
			{
				flag = GameStaticVar.gamePlayer._0024snD(p1.CharacterId) != null;
			}
			flag &= TeamUtility.IsHostTeamActor(p1);
			p1._0024Gub();
			if (num || m_isFriendAidActor != p3)
			{
				m_isFriendAidActor = p3;
				m_isEquipShow = false;
			}
			UpdateAndShowActorEquipInfo(p1, null, m_charDataType, p6);
			m_mainRootUIController.SetActiveSafely(p2: true);
		}
	}

	public void ShowAndUpdateInfoWithCharId(int p1, int p2 = 0, Vector2? p3 = null, bool p4 = true, bool p5 = false)
	{
		m_isCharShow = true;
		m_battleActor = null;
		m_staticActor = null;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = m_charConf == null || m_charConf.ID != p1;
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
		if (p2 <= 0)
		{
			p2 = charPropTemplateInfo.StartLevel;
		}
		m_actorHeadIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		m_bloodText.text = string.Format("{0}/{0}", func(PropertiesId.PropertiesId_HpBaseMax));
		m_bloodBar.value = 1f;
		m_levelText.text = p2.ToString();
		m_name.text = configDataCharacterInfo.Name;
		m_typeGroup.SetToUIStateExtra("We");
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy.transform);
		ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataCharacterInfo.InitNormalSkillId).GridSelectFormType);
		if (skillRangeInfoBySkillFormType != null)
		{
			m_attackRangeValue.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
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
		if (p3.HasValue)
		{
			m_positionIsLeft = p3.Value.x < (float)Screen.width / 2f;
			m_transform.localPosition = p3.Value;
		}
		m_mainRootUIController.SetActiveSafely(p2: true);
		if (flag || m_isFriendAidActor != p5)
		{
			m_isEquipShow = false;
			m_isFriendAidActor = p5;
		}
	}

	private void InitializeActorSkills(int p1)
	{
		if (!m_isCharShow || m_battleActor == null || m_battleActor.ActorId != p1)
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

	private void OnClickSkillDescButton(UIControllerBase p1)
	{
		if (m_descUIController == null)
		{
			GameObject asset = gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("SkillDescUIPrefab");
			if (asset == null)
			{
				Debug.LogError("对象获取失败: SkillDescUIPrefab");
			}
			GameObject p2 = GameObjectInstanteUtil.Instantiate(asset, transform);
			m_descUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(p2);
		}
		if (m_descUIController != null)
		{
			if (m_battleActor != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_battleActor, m_positionIsLeft, p3: true);
			}
			else if (m_staticActor != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_staticActor, m_positionIsLeft, p3: true);
			}
			else if (m_charConf != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_charConf, m_positionIsLeft, p3: true);
			}
		}
	}

	private void OnBGBtnClick()
	{
		m_mainRootUIController.SetActiveSafely(p2: false);
	}

	private void OnActorSkillChange(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
		InitializeActorSkills(p1);
	}

	private void OnSoulStoneClick(int p1, UIControllerBase p2)
	{
		if (m_soulItems.Count > p1 && m_soulItems.get_Item(p1) != null && m_soulItems.get_Item(p1)._0024fid() is SoulItemInfo soulItemInfo)
		{
			soulItemInfo.InstanceId = 0L;
			SoulStoneDesTask.StartTask(soulItemInfo, p2.gameObject);
		}
	}

	private void OnEquipClick(GameObject p1, CharacterEquipInfo p2, StaticActor p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p2.ScrollId) != null)
		{
			EnchantmentTipUITask.StartUITask(p2, EnchantmentTipMode.InBattleTipMode, p1, null, null, p3);
		}
	}

	public void UpdateAndShowActorEquipInfo(StaticActor p1, CharacterDetailDataType p2 = CharacterDetailDataType.Normal, EquipSeparatorType p3 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1._0024OjC(p1._0024NjC());
		if (configDataWeaponGradeInfo != null)
		{
			int num = p1._0024MjC();
			m_equipLevelText.text = num.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(p2: true);
			m_equipIcon.SetActiveSafely(p2: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(p2: false);
			m_equipIcon.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(p2: false);
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024iNd();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[j];
			if (keyValuePair.Key == WeaponSlotStatus.Inlayed)
			{
				m_soulStoneCtrls[j].SetActiveSafely(p2: true);
				SetSoulStoneItemInfo(m_soulStoneCtrls[j], keyValuePair.Value, p2, p3);
				m_soulStoneCtrls[j].SetLock(p1: false);
				m_soulStoneCtrls[j].SetInsertHero(p1._0024IJC());
			}
		}
		m_equipOfHead.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass));
		m_equipOfBody.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Helmet));
		m_equipOfBelt.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Hangings));
		m_equipOfHand.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Utensil));
		UpdateCurrentSoulItems(p1);
	}

	public void UpdateAndShowActorEquipInfo(BattleActorInfo p1, StaticActor p2 = null, CharacterDetailDataType p3 = CharacterDetailDataType.Normal, EquipSeparatorType p4 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		if (p1 == null)
		{
			return;
		}
		int p5 = p1.BattleActor._0024NjC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1.BattleActor._0024OjC(p5);
		if (configDataWeaponGradeInfo != null)
		{
			int num = p1.BattleActor._0024MjC();
			m_equipLevelText.text = num.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(p2: true);
			m_equipIcon.SetActiveSafely(p2: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(p2: false);
			m_equipIcon.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(p2: false);
		}
		SoulItemInfo[] array = p1.BattleActor._0024njC();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			SoulItemInfo soulItemInfo = array[j];
			if (soulItemInfo != null)
			{
				m_soulStoneCtrls[j].SetActiveSafely(p2: true);
				SetSoulStoneItemInfo(m_soulStoneCtrls[j], soulItemInfo, p3, p4);
				m_soulStoneCtrls[j].SetLock(p1: false);
				m_soulStoneCtrls[j].SetInsertHero(p1.CharacterId);
			}
		}
		CharInstanceInfo charInstanceInfo = p1.BattleActor._0024mI();
		if (charInstanceInfo != null && charInstanceInfo.m_equips != null)
		{
			CharacterEquipInstanceInfo p6 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Cuirass);
			m_equipOfHead.UpdateView(p2, CharacterEquipInfo._0024VGb(p6));
			CharacterEquipInstanceInfo p7 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Helmet);
			m_equipOfBody.UpdateView(p2, CharacterEquipInfo._0024VGb(p7));
			CharacterEquipInstanceInfo p8 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Hangings);
			m_equipOfBelt.UpdateView(p2, CharacterEquipInfo._0024VGb(p8));
			CharacterEquipInstanceInfo p9 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Utensil);
			m_equipOfHand.UpdateView(p2, CharacterEquipInfo._0024VGb(p9));
		}
		UpdateCurrentSoulItems(p1);
	}

	private static void SetSoulStoneItemInfo(CommonItemIconUIController p1, SoulItemInfo p2, CharacterDetailDataType p3, EquipSeparatorType p4)
	{
		if (p3 == CharacterDetailDataType.EquipSeparator && p4 != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.SetItemInfo(p2, p4, p3: false);
		}
		else
		{
			p1.SetItemInfo(p2, p2: false, p3);
		}
	}

	private void UpdateCurrentSoulItems(StaticActor p1)
	{
		m_soulItems.Clear();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024iNd();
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

	private void UpdateCurrentSoulItems(BattleActorInfo p1)
	{
		m_soulItems.Clear();
		if (p1 == null || p1.BattleActor == null)
		{
			return;
		}
		SoulItemInfo[] array = p1.BattleActor._0024njC();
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

	public void GodDemonFoldShowOrClose(bool p1, bool p2 = true, bool p3 = false)
	{
		m_godDemonLinkPanelState.SetToUIStateExtra(p1 ? "Show" : "Close", p3);
		m_godDemonLinkBtn.SetActiveSafely(!p1 & p2);
		m_isGodDemonPanelShow = p1;
	}

	private void OnGodDemonFoldBtnClick()
	{
		GodDemonFoldShowOrClose(p1: false);
	}

	private void OnGodDemonUnfoldBtnClick()
	{
		GodDemonFoldShowOrClose(p1: true);
	}
}
