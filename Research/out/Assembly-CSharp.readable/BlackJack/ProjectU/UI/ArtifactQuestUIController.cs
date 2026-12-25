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

	public StaticActor StaticActor => GameStaticVar.gamePlayer._0024snD(m_charId) as StaticActor;

	public WeaponInfo WeaponInfo => StaticActor._0024JNd();

	public event Action<LBStaticActorProcessingAchievement> EventOnItemClick;

	public event Action<LBStaticActorProcessingAchievement> EventOnReceiveReward;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		m_charId = p1;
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
		m_itemTop.SetActiveSafely(p2: false);
		m_item1.SetActiveSafely(p2: false);
	}

	private void UpdateWeaponInfo()
	{
		WeaponInfo weaponInfo = WeaponInfo;
		int num = StaticActor._0024NjC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = weaponInfo.Config.GradeInfos.get_Item(weaponInfo.Config.GradeInfos.Count - 1);
		ConfigDataDivineWeaponInfo divineWeaponInfo = weaponInfo.Config.DivineWeaponInfo;
		bool flag = num == 4;
		m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		m_weaponImageGray.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		m_weaponImageState.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_weaponNameText.text = ConfigDataUtils._0024Shb(configDataWeaponGradeInfo.NameStrKey);
		UpdateProp(configDataWeaponGradeInfo, flag ? num : (num + 1), weaponInfo);
		UpdateSkillGroup(divineWeaponInfo);
	}

	private void UpdateSkillGroup(ConfigDataDivineWeaponInfo p1)
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(p1.SkillUnitId);
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			Debug.LogError("in UpdateSkillGroup,skillUnitConf is error !");
			return;
		}
		List<ConfigDataDivineWeaponEnhanceUnitLevelInfo> unitLevelInfos = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos;
		CharacterDivineWeaponEnhanceUnitInfo p2 = StaticActor._0024Vmd(configDataDivineWeaponEnhanceUnitInfo.ID);
		int index = (StaticActor._0024Xmd(p2) ? (unitLevelInfos.Count - 1) : 0);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = unitLevelInfos.get_Item(index);
		m_skillImage.sprite = AssetUtility.GetSprite(configDataDivineWeaponEnhanceUnitLevelInfo.Icon);
		m_skillName.text = ConfigDataUtils._0024Shb(configDataDivineWeaponEnhanceUnitLevelInfo.NameStrKey);
		m_skillDesc.text = ConfigDataUtils._0024Shb(configDataDivineWeaponEnhanceUnitLevelInfo.DescStrKey);
	}

	private void UpdateProp(ConfigDataWeaponGradeInfo p1, int p2, WeaponInfo p3)
	{
		int enhanceLevel = p3.EnhanceLevel;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p3.Config.GradeInfos.get_Item(p3.Grade);
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(enhanceLevel);
		int p4 = ((configDataWeaponEnhanceInfo.Properties.Count > 0) ? configDataWeaponEnhanceInfo.Properties.get_Item(0).Value : 0);
		bool p5 = p2 != p3.Grade;
		m_infoText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterWeaponTip1), enhanceLevel);
		int weaponHpMax = WeaponUtils.GetWeaponHpMax(p1.Porperties, p4);
		int weaponHpMax2 = WeaponUtils.GetWeaponHpMax(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(0).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_HpBaseMax, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponPhyDef(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponPhyDef(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(1).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_PhysicDefendWeapon_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponMagicDef(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponMagicDef(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(2).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_MagicDefendWeapon_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponAttack(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponAttack(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(3).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_Attack_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponSprite(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponSprite(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(4).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_SpiritWeapon_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetCriticalRate(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetCriticalRate(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(5).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_CriticalRateWeapon_F, weaponHpMax, weaponHpMax2, p5);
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
		int p = 0;
		foreach (int achievement in divineWeaponInfo.Achievements)
		{
			bool p2 = false;
			ArtifactQuestItemUIController artifactQuestItemUIController = m_itemPool.Allocate(out p2);
			if (p2)
			{
				artifactQuestItemUIController.EventOnItemClick += OnItemClick;
				artifactQuestItemUIController.EventOnReward += OnReward;
			}
			LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = StaticActor._0024mLd(achievement) as LBStaticActorProcessingAchievement;
			ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(achievement);
			artifactQuestItemUIController.ShowItem(configDataCharacterAchievementInfo, lBStaticActorProcessingAchievement, num == 0);
			if (lBStaticActorProcessingAchievement != null && !lBStaticActorProcessingAchievement._0024GLd())
			{
				p = num;
			}
			num++;
		}
		UIUtility.SetNormalizeOfScrollIndex(m_scrollRect, p, divineWeaponInfo.Achievements.Count);
	}

	private void OnItemClick(LBStaticActorProcessingAchievement p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
	}

	private void OnReward(LBStaticActorProcessingAchievement p1)
	{
		if (EventOnReceiveReward != null)
		{
			EventOnReceiveReward(p1);
		}
	}
}
