using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactQuestUIController : UIControllerBase
{
	private int m_charId;

	private GameObjectPool<ArtifactQuestItemUIController> m_itemPool = new GameObjectPool<ArtifactQuestItemUIController>();

	private List<WeaponManualPropUIController> m_propCtrlList = new List<WeaponManualPropUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/ItemScrollGroup/Scroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/ItemScrollGroup/Scroll/ViewPort/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/ItemScrollGroup/Scroll/ViewPort/ItemGroup/ItemTop", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemTop;

	[AutoBind("./Detail/ItemScrollGroup/Scroll/ViewPort/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item1;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Detail/WeaponImage/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	[AutoBind("./Detail/WeaponImage/IconImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImageGray;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponNameText;

	[AutoBind("./Detail/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_weaponImageState;

	[AutoBind("./Detail/LeftUpGroup/TitleGroup1/InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_infoText;

	[AutoBind("./Detail/LeftUpGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./Detail/LeftUpGroup/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./Detail/LeftUpGroup/PropertyGroup/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aT;

	[AutoBind("./Detail/LeftUpGroup/PropertyGroup/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dF;

	[AutoBind("./Detail/LeftUpGroup/PropertyGroup/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mG;

	[AutoBind("./Detail/LeftUpGroup/PropertyGroup/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mD;

	[AutoBind("./Detail/LeftUpGroup/PropertyGroup/CR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cR;

	[AutoBind("./Detail/LeftUpGroup/ScrollGroup/IconGroup/Slot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillSlot;

	[AutoBind("./Detail/LeftUpGroup/ScrollGroup/IconGroup/Slot/Slot/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./Detail/LeftUpGroup/ScrollGroup/IconGroup/Slot/Slot/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_newImage;

	[AutoBind("./Detail/LeftUpGroup/ScrollGroup/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillName;

	[AutoBind("./Detail/LeftUpGroup/ScrollGroup/Scroll/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDesc;

	public StaticActor StaticActor => GameStaticVar.gamePlayer._0024qmD(m_charId) as StaticActor;

	public WeaponInfo WeaponInfo => StaticActor._0024HMd();

	public event Action<LBStaticActorProcessingAchievement> EventOnItemClick;

	public event Action<LBStaticActorProcessingAchievement> EventOnReceiveReward;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1)
	{
		m_charId = _1;
		UpdateWeaponInfo();
		ShowList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[6] { m_hp, m_aT, m_dF, m_mG, m_mD, m_cR };
		for (int i = 0; i < array.Length; i++)
		{
			WeaponManualPropUIController item = GameObjectUtility.AddControllerToGameObject<WeaponManualPropUIController>(array[i].gameObject);
			m_propCtrlList.Add(item);
		}
		m_itemPool.Setup(m_item1.gameObject, m_itemGroup);
		m_itemTop.SetActiveSafely(_1: false);
		m_item1.SetActiveSafely(_1: false);
	}

	private void UpdateWeaponInfo()
	{
		WeaponInfo weaponInfo = WeaponInfo;
		int num = StaticActor._0024RiC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = weaponInfo.Config.GradeInfos.get_Item(weaponInfo.Config.GradeInfos.Count - 1);
		ConfigDataDivineWeaponInfo divineWeaponInfo = weaponInfo.Config.DivineWeaponInfo;
		bool flag = num == 4;
		m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		m_weaponImageGray.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		m_weaponImageState.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_weaponNameText.text = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.NameStrKey);
		UpdateProp(configDataWeaponGradeInfo, flag ? num : (num + 1), weaponInfo);
		UpdateSkillGroup(divineWeaponInfo);
	}

	private void UpdateSkillGroup(ConfigDataDivineWeaponInfo _1)
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(_1.SkillUnitId);
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			Debug.LogError("in UpdateSkillGroup,skillUnitConf is error !");
			return;
		}
		List<ConfigDataDivineWeaponEnhanceUnitLevelInfo> unitLevelInfos = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos;
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = StaticActor._0024Tld(configDataDivineWeaponEnhanceUnitInfo.ID);
		int index = (StaticActor._0024Vld(characterDivineWeaponEnhanceUnitInfo) ? (unitLevelInfos.Count - 1) : 0);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = unitLevelInfos.get_Item(index);
		m_skillImage.sprite = AssetUtility.GetSprite(configDataDivineWeaponEnhanceUnitLevelInfo.Icon);
		m_skillName.text = ConfigDataUtils._0024MGb(configDataDivineWeaponEnhanceUnitLevelInfo.NameStrKey);
		m_skillDesc.text = ConfigDataUtils._0024MGb(configDataDivineWeaponEnhanceUnitLevelInfo.DescStrKey);
	}

	private void UpdateProp(ConfigDataWeaponGradeInfo _1, int _1, WeaponInfo _1)
	{
		int enhanceLevel = _1.EnhanceLevel;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1.Config.GradeInfos.get_Item(_1.Grade);
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(enhanceLevel);
		int num = ((configDataWeaponEnhanceInfo.Properties.Count > 0) ? configDataWeaponEnhanceInfo.Properties.get_Item(0).Value : 0);
		bool flag = _1 != _1.Grade;
		m_infoText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CharacterWeaponTip1), enhanceLevel);
		int weaponHpMax = WeaponUtils.GetWeaponHpMax(_1.Porperties, num);
		int weaponHpMax2 = WeaponUtils.GetWeaponHpMax(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(0).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_HpBaseMax, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponPhyDef(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponPhyDef(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(1).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_PhysicDefendWeapon_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponMagicDef(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponMagicDef(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(2).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_MagicDefendWeapon_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponAttack(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponAttack(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(3).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_Attack_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponSprite(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponSprite(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(4).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_SpiritWeapon_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetCriticalRate(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetCriticalRate(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(5).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_CriticalRateWeapon_F, weaponHpMax, weaponHpMax2, flag);
	}

	private void ShowList()
	{
		m_itemPool.Deactive();
		ConfigDataDivineWeaponInfo divineWeaponInfo = WeaponInfo.Config.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			Debug.LogError("in ShowList,  ");
			return;
		}
		new List<LBStaticActorProcessingAchievement>();
		int num = 0;
		int num2 = 0;
		foreach (int achievement in divineWeaponInfo.Achievements)
		{
			bool  = false;
			ArtifactQuestItemUIController artifactQuestItemUIController = m_itemPool.Allocate(out );
			if ()
			{
				artifactQuestItemUIController.EventOnItemClick += OnItemClick;
				artifactQuestItemUIController.EventOnReward += OnReward;
			}
			LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = StaticActor._0024kKd(achievement) as LBStaticActorProcessingAchievement;
			ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(achievement);
			artifactQuestItemUIController.ShowItem(configDataCharacterAchievementInfo, lBStaticActorProcessingAchievement, num == 0);
			if (lBStaticActorProcessingAchievement != null && !lBStaticActorProcessingAchievement._0024EKd())
			{
				num2 = num;
			}
			num++;
		}
		UIUtility.SetNormalizeOfScrollIndex(m_scrollRect, num2, divineWeaponInfo.Achievements.Count);
	}

	private void OnItemClick(LBStaticActorProcessingAchievement _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}

	private void OnReward(LBStaticActorProcessingAchievement _1)
	{
		if (EventOnReceiveReward != null)
		{
			EventOnReceiveReward(_1);
		}
	}
}
