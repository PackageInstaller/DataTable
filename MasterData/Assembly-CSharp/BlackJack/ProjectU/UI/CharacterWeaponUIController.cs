using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterWeaponUIController : UIControllerBase
{
	public bool m_isLongPress;

	public CharacterShowInfo m_characterShowInfo;

	private List<WeaponItemBtnUIController> m_itemBtnLst = new List<WeaponItemBtnUIController>();

	private List<CharacterSoulIconUIController> m_soulIconLst = new List<CharacterSoulIconUIController>();

	private List<PropertyShow> m_propertyShows = new List<PropertyShow>();

	private List<ItemInfo> m_matItems = new List<ItemInfo>();

	private LevelLongPressUIController m_weaponLongCtrl;

	private CharacterMode m_characterMode;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ItemInfoDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemInfoDummy;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyDescGroupScrollView;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView3_1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyDescGroupScrollView3_1;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView/Viewport/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyNoneDesc;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView3_1/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_faBaoImage;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView3_1/Viewport/Content/DescItem1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_faBaoDescItem1;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView3_1/Viewport/Content/DescItem2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_faBaoDescItem2;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView3_1/Viewport/Content/DescItem3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_faBaoDescItem3;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView/Viewport/Content/DescItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descItem3;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView/Viewport/Content/DescItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descItem2;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyDescGroupScrollView/Viewport/Content/DescItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descItem1;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/BGImage/TitleGroup2/CarryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useFaBaoBtn;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/BGImage/TitleGroup3/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeFaBaoBtn;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/BGImage/TitleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup2;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/BGImage/TitleGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup3;

	[AutoBind("./SlotGroup/BGImages/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./SlotGroup/LevelImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./SlotGroup/BGImages/TitleGroup/Text/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./WeaponSpectrumButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spectrumButton;

	[AutoBind("./WeaponSpectrumButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_spectrumRedPoint;

	[AutoBind("./WeaponSpectrumButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weaponRefineState;

	[AutoBind("./SoulInsetPlanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_soulplanButton;

	[AutoBind("./ItemBGImage/ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ItemBGImage/ItemBGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemBGImage1;

	[AutoBind("./ItemBGImage/ItemBGImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemBGImage2;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_godWeaponGroup;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/WeaponItem/DetailGroup/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_artifactCtrl;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/WeaponItem/DetailGroup/WeaponImage/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_artifactIconImage;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/WeaponItem/DetailGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_artifactNameText;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/WeaponItem/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_artifactQuestGroup;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_questButton;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/Empty/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_artifactButton;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/Empty/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_artifactRedPoint;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/Empty/Attack", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_attack;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/Empty/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/Empty/Defense", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defense;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/LianHuaNewGroup/SkillIcon/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponIcon;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/LianHuaNewGroup/SkillIcon/SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_godWeaponName;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/GodWeaponGroup/LianHuaNewGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_godWeaponDesc;

	[AutoBind("./ItemBGImage/GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_divineTitleImage;

	[AutoBind("./OneClickUpGradeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oneClickUpGradeButton;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/QuenchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_quenchGroup;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/QuenchGroup/QuenchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quenchButton;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/QuenchGroup/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quenchItemButton1;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/QuenchGroup/ItemButton2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quenchItemButton2;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/QuenchGroup/ItemButton3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quenchItemButton3;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/QuenchGroup/ItemButton4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quenchItemButton4;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_switchBtn;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/ButtonGroup/QuenchingButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cuiHuoButton;

	[AutoBind("./LowerGroup/GodWeaponSeparationGroup/ButtonGroup/GodWeaponButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeaponButton;

	[AutoBind("./LowerGroup/WeaponPorpertyGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./LevelUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelUpStateCtrl;

	[AutoBind("./SlotGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot3;

	[AutoBind("./SlotGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot2;

	[AutoBind("./SlotGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot1;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public StaticActor StaticActor => m_characterShowInfo.m_info;

	private WeaponInfo WeaponInfo => StaticActor._0024HMd();

	private ConfigDataWeaponGradeInfo GradeInfo => StaticActor._0024siC();

	public event Action<WeaponInfo, int, string> OnEventShowOpenSlot;

	public event Action<WeaponInfo> OnEventWeaponLevelUp;

	public event Action<WeaponInfo, bool> OnEventWeaponShowSpectrum;

	public event Action<WeaponInfo> OnEventSoulSetPlan;

	public event Action<WeaponInfo> OnEventArtifact;

	public event Action<WeaponInfo> OnEventQuest;

	public event Action<ItemType, int, int> OnEventWeaponShowMat;

	public event Action OnEventOneClick;

	public event Action<CharacterShowInfo> OnEventUseFabaoClick;

	public event Action<CharacterShowInfo> OnEventChangeFaBaoClick;

	public event Action<WeaponInfo> OnEventOnGotoInner;

	public UIProcess ShowSucessProcess()
	{
		m_levelUpStateCtrl.SetActiveSafely(_1: false);
		AudioPlayUtility.PlaySoundIndependently("UI_Characteri_ZuHuo_Show");
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_levelUpStateCtrl, m_isLongPress ? "Show1" : "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(CharacterShowInfo _1, CharacterMode _1 = CharacterMode.MyCharacter)
	{
		m_characterShowInfo = _1;
		m_characterMode = _1;
		m_levelUpStateCtrl.SetActiveSafely(_1: false);
		UpdateWeaponInfo();
	}

	public void UpdateViweWithOutSlot(CharacterShowInfo _1)
	{
		m_characterShowInfo = _1;
		UpdateWeaponBasicInfo();
		ShowBufProperty();
		UpdateWQuench();
		UpdateRedPoint();
	}

	private void UpdateWeaponInfo()
	{
		UpdateWeaponBasicInfo();
		ShowBufProperty();
		ShowSoulMat();
		UpdateWQuench();
		UpdateMyCharacterView();
		UpdateRedPoint();
	}

	public UIProcess CreateSlotOpeningProcess(int _1)
	{
		GameObject[] array = new GameObject[3] { m_slot1, m_slot2, m_slot3 };
		if (_1 >= array.Length)
		{
			return null;
		}
		return array[_1].GetComponent<CharacterSoulIconUIController>().CreateSlotOpeningProcess();
	}

	public void LevelUpEffEnd()
	{
		m_levelUpStateCtrl.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_spectrumButton.onClick.AddListener(OnSpectrumCb);
		m_soulplanButton.onClick.AddListener(OnSoulPlanCb);
		m_quenchButton.onClick.AddListener(OnQuenchCb);
		m_weaponLongCtrl = GameObjectUtility.AddControllerToGameObject<LevelLongPressUIController>(m_quenchButton.gameObject);
		m_weaponLongCtrl.EventOnLongPress += OnQuenchLongIngCb;
		m_weaponLongCtrl.EventOnItemPointUp += OnQuenchUpCb;
		m_weaponLongCtrl.Init();
		Button[] array = new Button[4] { m_quenchItemButton1, m_quenchItemButton2, m_quenchItemButton3, m_quenchItemButton4 };
		for (int i = 0; i < array.Length; i++)
		{
			WeaponItemBtnUIController weaponItemBtnUIController = GameObjectUtility.AddControllerToGameObject<WeaponItemBtnUIController>(array[i].gameObject);
			weaponItemBtnUIController.EventOnItemClick += CtrlOnEventOnItemClick;
			m_itemBtnLst.Add(weaponItemBtnUIController);
		}
		m_artifactButton.onClick.AddListener(OnArtifactCb);
		m_questButton.onClick.AddListener(OnQuestCb);
		m_oneClickUpGradeButton.onClick.AddListener(OnOneGradeCb);
		m_useFaBaoBtn.onClick.AddListener(OnUseFaBaoBtnClick);
		m_changeFaBaoBtn.onClick.AddListener(OnChangeFaBaoBtnClick);
		EventTriggerListener.Get(m_godWeaponButton.gameObject).onClick = OnGodWeaponBtnClick;
		EventTriggerListener.Get(m_cuiHuoButton.gameObject).onClick = OnCuihuoBtnClick;
	}

	private void OnDisable()
	{
		m_godWeaponGroup.SetActiveSafely(_1: false);
	}

	private void UpdateMyCharacterView()
	{
		bool flag = m_characterMode == CharacterMode.MyCharacter;
		m_soulplanButton.SetActiveSafely(flag);
		m_quenchButton.SetActiveSafely(flag);
		m_spectrumButton.SetActiveSafely(flag);
		if (flag)
		{
			m_weaponRefineState.SetToUIStateExtra(ArtifactUtils.UseNewDivineWeapon(StaticActor) ? "New" : "Old");
		}
	}

	private void CtrlOnEventOnItemClick(ItemInfo _1)
	{
		if (OnEventWeaponShowMat != null && _1 != null)
		{
			_ = _1.Count;
			GameStaticVar.gamePlayer._0024rtd(_1.ItemType, _1.ItemId);
			OnEventWeaponShowMat(_1.ItemType, _1.ItemId, _1.Count);
		}
	}

	private void UpdateWQuench()
	{
		int enhanceLevel = WeaponInfo.EnhanceLevel;
		int count = ConfigDataLoader.Instance.GetAllConfigDataWeaponEnhanceInfo().Count;
		if (enhanceLevel >= count && IsDivineUnlock())
		{
			UpdateWQuenchForDivine();
		}
		else
		{
			UpdateWQuenchForCuihuo();
		}
	}

	private void UpdateWQuenchForCuihuo()
	{
		UpdateWeaponCuihuoButtons(1);
		int enhanceLevel = WeaponInfo.EnhanceLevel;
		int count = ConfigDataLoader.Instance.GetAllConfigDataWeaponEnhanceInfo().Count;
		if (enhanceLevel >= count)
		{
			m_quenchGroup.SetActiveSafely(_1: false);
			m_panelState.SetToUIStateExtra("Full", true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", true);
			ShowQuench();
		}
		int  = 0;
		m_playerContext.GamePlayer._0024hND(WeaponInfo.CharacterId, WeaponInfo.EnhanceLevel + 1, out );
		bool flag = m_characterMode == CharacterMode.MyCharacter && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OneClickEnhance, _1: false) && enhanceLevel < count;
		bool flag2 =  != 3710 &&  != 3701;
		flag &= flag2;
		m_oneClickUpGradeButton.SetActiveSafely(flag);
		CommonUIStateController component = m_oneClickUpGradeButton.GetComponent<CommonUIStateController>();
		if ((component != null) & flag)
		{
			component.SetToUIStateExtra("CuiHuo");
		}
	}

	private void UpdateWQuenchForDivine()
	{
		UpdateWeaponCuihuoButtons(2);
		m_oneClickUpGradeButton.SetActiveSafely(_1: false);
		m_quenchGroup.SetActiveSafely(_1: false);
		m_godWeaponGroup.SetActiveSafely(_1: true);
		if (ArtifactUtils.IsDivineQuestComplete(StaticActor) && WeaponInfo.Grade >= 4)
		{
			m_panelState.SetToUIStateExtra("GoTo");
			m_artifactButton.SetActiveSafely(_1: true);
			ShowArtifactNum();
		}
		else if (ArtifactUtils.UseNewDivineWeapon(StaticActor))
		{
			ConfigDataDivineWeaponInfo divineConf = StaticActor._0024uld();
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(divineConf.ID);
			m_weaponIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon));
			m_godWeaponName.SetTextSafely(configDataWeaponGradeInfo.Name);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo value = ConfigDataLoader.Instance.GetAllConfigDataDivineWeaponEnhanceUnitLevelInfo().FirstOrDefault((KeyValuePair<int, ConfigDataDivineWeaponEnhanceUnitLevelInfo> keyValuePair) => keyValuePair.Value.UnitId == divineConf.SkillUnitId).Value;
			m_godWeaponDesc.SetTextSafely(value.Desc);
			m_panelState.SetToUIStateExtra("LianHuaNew");
		}
		else
		{
			m_panelState.SetToUIStateExtra("GodWeapon");
			ShowArtifactInfo();
		}
	}

	private bool IsDivineUnlock()
	{
		bool flag = StaticActor._0024uld() != null;
		bool flag2 = StaticActor._0024Rld();
		if (!flag || !flag2)
		{
			return false;
		}
		if (m_characterMode == CharacterMode.MyCharacter)
		{
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DivineWeapon, _1: false);
		}
		return true;
	}

	private void UpdateWeaponCuihuoButtons(int _1)
	{
		int enhanceLevel = WeaponInfo.EnhanceLevel;
		int count = ConfigDataLoader.Instance.GetAllConfigDataWeaponEnhanceInfo().Count;
		bool flag = enhanceLevel >= count || !IsDivineUnlock();
		m_godWeaponButton.transform.parent.SetActiveSafely(!flag);
		if (!flag)
		{
			m_godWeaponButton.SetToUIStateExtra((_1 == 2) ? "Selected" : "Normal");
			m_cuiHuoButton.SetToUIStateExtra((_1 == 1) ? "Selected" : "Normal");
		}
	}

	private void ShowQuench()
	{
		m_quenchGroup.SetActiveSafely(_1: true);
		new List<BagItem>();
		int  = 0;
		string text = (m_playerContext.GamePlayer._0024hND(WeaponInfo.CharacterId, WeaponInfo.EnhanceLevel + 1, out ) ? "Normal" : "Disable");
		CommonUIStateController component = m_quenchButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(text);
		}
		CharacterUtil.GetEnhanceMaterial(WeaponInfo.EnhanceLevel, WeaponInfo.CharacterId, ref m_matItems);
		for (int i = 0; i < m_itemBtnLst.Count; i++)
		{
			WeaponItemBtnUIController weaponItemBtnUIController = m_itemBtnLst.get_Item(i);
			if (i < m_matItems.Count)
			{
				weaponItemBtnUIController.ShowView(m_matItems.get_Item(i));
			}
			else
			{
				weaponItemBtnUIController.ShowView(null);
			}
		}
	}

	private void ShowArtifactNum()
	{
		int  = 0;
		ArtifactUtils.GetArtifactGroupNum(StaticActor, DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack, ref );
		ShowArtifactProgress(m_attack, , 14);
		int _2 = 0;
		ArtifactUtils.GetArtifactGroupNum(StaticActor, DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_HP, ref _2);
		ShowArtifactProgress(m_hp, _2, 14);
		int _3 = 0;
		ArtifactUtils.GetArtifactGroupNum(StaticActor, DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Defense, ref _3);
		ShowArtifactProgress(m_defense, _3, 14);
	}

	public bool ShowLackItem()
	{
		int enhanceLevel = WeaponInfo.EnhanceLevel;
		int count = ConfigDataLoader.Instance.GetAllConfigDataWeaponEnhanceInfo().Count;
		if (enhanceLevel >= count)
		{
			return false;
		}
		foreach (ItemInfo matItem in m_matItems)
		{
			if (m_playerContext.GamePlayer._0024Qtd(matItem.ItemId, matItem.ItemType) < matItem.Count)
			{
				if (OnEventWeaponShowMat != null)
				{
					OnEventWeaponShowMat(matItem.ItemType, matItem.ItemId, matItem.Count);
				}
				return true;
			}
		}
		return false;
	}

	private void UpdateRedPoint()
	{
		m_spectrumRedPoint._0024hpb(0, WeaponInfo.CharacterId);
		m_spectrumRedPoint._0024Fpb();
		RedPointComponent componentInChildren = m_quenchButton.GetComponentInChildren<RedPointComponent>(includeInactive: true);
		if ((bool)componentInChildren)
		{
			componentInChildren._0024hpb(0, WeaponInfo.CharacterId);
			componentInChildren._0024Fpb();
		}
		foreach (CharacterSoulIconUIController item in m_soulIconLst)
		{
			item.UpdateRedPoint();
		}
		if (m_artifactRedPoint.gameObject.activeSelf)
		{
			m_artifactRedPoint._0024hpb(0, WeaponInfo.CharacterId);
			m_artifactRedPoint._0024Fpb();
		}
	}

	private void UpdateWeaponBasicInfo()
	{
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = StaticActor._0024siC();
		if (configDataWeaponGradeInfo == null)
		{
			Debug.LogError("in UpdateWeaponBasicInfo, gradeInfo is null !!!");
			return;
		}
		m_nameText.text = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.NameStrKey);
		m_levelValueText.text = WeaponInfo.EnhanceLevel.ToString();
		if (!string.IsNullOrEmpty(GradeInfo.Image))
		{
			m_iconImage.sprite = AssetUtility.GetSprite(GradeInfo.Image);
		}
		m_itemBGImage1.SetActiveSafely(WeaponInfo.Grade != 4);
		m_itemBGImage2.SetActiveSafely(WeaponInfo.Grade == 4);
		m_divineTitleImage.SetActiveSafely(WeaponInfo.Grade == 4);
		UIUtility.SetRareImg(m_qualityImage, configDataWeaponGradeInfo.Rarity);
		UpdateCharacterWeaponProp();
	}

	private void UpdateCharacterWeaponProp()
	{
		CharacterUtil.GetCharWeaponShowProp(m_propertyShows, StaticActor);
		int childCount = m_propertyGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = m_propertyGroup.transform.GetChild(i).gameObject;
			if (i < m_propertyShows.Count)
			{
				PropertyShow propertyShow = m_propertyShows.get_Item(i);
				PropertiesId propertyId = propertyShow.m_propertyId;
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)propertyId);
				gameObject.SetActiveSafely(_1: true);
				Image component = gameObject.transform.Find("IconImage").GetComponent<Image>();
				Text component2 = gameObject.transform.Find("TitleText").GetComponent<Text>();
				Text component3 = gameObject.transform.Find("AddValueText").GetComponent<Text>();
				component2.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
				string propertyValueById = CharacterUtil.GetPropertyValueById((int)propertyId, (int)(long)propertyShow.m_propertyValue);
				component3.text = propertyValueById;
				UIUtility.SetCharacterPropImg(component, propertyId);
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	private void ShowBufProperty()
	{
		bool flag = m_characterMode == CharacterMode.MyCharacter && WeaponInfo != null && FaBaoUtility.IsFuncOpen(_1: false) && FaBaoUtility.IsCharWeaponUsingFaBao(WeaponInfo.CharacterId);
		if (flag || (m_characterMode == CharacterMode.MyCharacter && WeaponInfo != null && WeaponInfo.Grade >= 4 && FaBaoUtility.IsFuncOpen(_1: false) && FaBaoUtility.HasAnyFaBaoFuMoCanUse()))
		{
			if (flag)
			{
				m_titleGroup2.SetActiveSafely(_1: false);
				m_titleGroup3.SetActiveSafely(_1: true);
				m_changeFaBaoBtn.SetActiveSafely(_1: true);
				m_propertyDescGroupScrollView.SetActiveSafely(_1: false);
				m_propertyDescGroupScrollView3_1.SetActiveSafely(_1: true);
				ShowFaBaoBuffDesc();
			}
			else
			{
				m_titleGroup2.SetActiveSafely(_1: true);
				m_titleGroup3.SetActiveSafely(_1: false);
				m_propertyDescGroupScrollView.SetActiveSafely(_1: true);
				m_propertyDescGroupScrollView3_1.SetActiveSafely(_1: false);
				ShowBuffDesc();
				int  = 0;
				m_useFaBaoBtn.SetActiveSafely(GameStaticVar.gamePlayer._0024VsD(out ));
			}
		}
		else
		{
			m_titleGroup2.SetActiveSafely(_1: true);
			m_titleGroup3.SetActiveSafely(_1: false);
			m_useFaBaoBtn.SetActiveSafely(_1: false);
			m_propertyDescGroupScrollView.SetActiveSafely(_1: true);
			m_propertyDescGroupScrollView3_1.SetActiveSafely(_1: false);
			ShowBuffDesc();
		}
	}

	private void ShowBuffDesc()
	{
		ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(WeaponInfo.CharacterId);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = StaticActor._0024siC();
		GameObject[] array = new GameObject[3] { m_descItem1, m_descItem2, m_descItem3 };
		if (configDataWeaponGradeInfo == null)
		{
			Debug.LogError("in ShowBuffDesc, curWeaponGradeInfo is null!");
			return;
		}
		int num = 0;
		bool flag = false;
		int replaceSkillId = configDataWeaponGradeInfo.ReplaceSkillId;
		if (replaceSkillId > 0)
		{
			SkillUIInfo skillUIInfo = new SkillUIInfo(replaceSkillId, configDataWeaponGradeInfo.ReplaceIsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			num++;
			string text = $"[{skillUIInfo.m_name}]";
			text += skillUIInfo.m_desc;
			SetItemBuff(array[0], _1: true, _1: true, text);
			flag = true;
		}
		for (int i = num; i < array.Length; i++)
		{
			GameObject gameObject = array[i];
			int num2 = 0;
			string text2 = "";
			if (i == num)
			{
				num2 = configDataWeaponGradeInfo.ActorBuffId1;
				text2 = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.BuffId1DesStrKey);
			}
			else if (i == num + 1)
			{
				num2 = configDataWeaponGradeInfo.ActorBuffId2;
				text2 = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.BuffId2DesStrKey);
			}
			else
			{
				num2 = configDataWeaponGradeInfo.ActorBuffId3;
				text2 = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.BuffId3DesStrKey);
			}
			if (num2 != 0)
			{
				SetItemBuff(gameObject, _1: true, _1: true, text2);
				flag = true;
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
		m_propertyNoneDesc.SetActiveSafely(!flag);
	}

	private void ShowFaBaoBuffDesc()
	{
		List<string> list = new List<string>();
		int charWeaponCurrBuffDescribes = FaBaoUtility.GetCharWeaponCurrBuffDescribes(WeaponInfo.CharacterId, list);
		FaBaoUtility.SetFaBaoSmallIcon(m_faBaoImage, charWeaponCurrBuffDescribes);
		GameObject[] array = new GameObject[3] { m_faBaoDescItem1, m_faBaoDescItem2, m_faBaoDescItem3 };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i];
			if (i < list.Count)
			{
				SetItemBuff(gameObject, _1: true, _1: true, list.get_Item(i));
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	public void SetItemBuff(GameObject _1, bool _1, bool _1, string _1)
	{
		Text component = _1.transform.Find("Text").GetComponent<Text>();
		if (_1)
		{
			_1.SetActiveSafely(_1: true);
			_1.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1 ? "Normal" : "Grey");
			component.text = _1;
		}
		else
		{
			_1.SetActiveSafely(_1: false);
		}
	}

	private void ShowSoulMat()
	{
		SoulIntensifyUITask.UpdateSoulLvLimit();
		long[] soulStoneInstanceIds = WeaponInfo.SoulStoneInstanceIds;
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] source = StaticActor._0024gMd();
		int  = 0;
		List<SoulItemInfo> list = source.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList();
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, null, ref );
		int num = -1;
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = null;
		if (soulSuitProp > 0)
		{
			configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			if (configDataSoulSuitInfo != null)
			{
				num = configDataSoulSuitInfo.Group;
			}
		}
		GameObject[] array = new GameObject[3] { m_slot1, m_slot2, m_slot3 };
		for (int num2 = 0; num2 < soulStoneInstanceIds.Length; num2++)
		{
			GameObject gameObject = array[num2];
			CharacterSoulIconUIController characterSoulIconUIController = null;
			if (num2 < m_soulIconLst.Count)
			{
				characterSoulIconUIController = m_soulIconLst.get_Item(num2);
			}
			else
			{
				characterSoulIconUIController = GameObjectUtility.AddControllerToGameObject<CharacterSoulIconUIController>(gameObject);
				characterSoulIconUIController.OnEventShowOpenSlot += OnSoulItemCb;
				m_soulIconLst.Add(characterSoulIconUIController);
			}
			characterSoulIconUIController.ShowInfo(WeaponInfo, num2, StaticActor);
			if (list.get_Item(num2) != null)
			{
				characterSoulIconUIController.SetSuitFlag((list.get_Item(num2).Config.SuitGroupId == num) ? configDataSoulSuitInfo.Rarity : Rarity.Rarity_None);
			}
			else
			{
				characterSoulIconUIController.SetSuitFlag(Rarity.Rarity_None);
			}
		}
	}

	public void SetQuenchBtnUp()
	{
		if (m_weaponLongCtrl != null)
		{
			m_weaponLongCtrl.m_isPointDown = false;
		}
	}

	private void ShowArtifactInfo()
	{
		if (WeaponInfo.Config.GradeInfos.Count < 5 || StaticActor._0024uld() == null)
		{
			Debug.LogError("WeaponInfo has no GradeInfos");
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = WeaponInfo.Config.GradeInfos.get_Item(4);
		m_artifactNameText.text = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.NameStrKey);
		m_artifactIconImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		m_artifactCtrl.SetToUIStateExtra((WeaponInfo.Grade == 4) ? "Normal" : "Gray");
		RepeatedField<int> achievements = StaticActor._0024uld().Achievements;
		for (int i = 0; i < 7; i++)
		{
			CommonUIStateController component = m_artifactQuestGroup.transform.Find("Item" + (i + 1)).GetComponent<CommonUIStateController>();
			if (!(component != null))
			{
				continue;
			}
			if (i < achievements.Count)
			{
				ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(achievements.get_Item(i));
				LBStaticActorProcessingAchievement obj = StaticActor._0024kKd(configDataCharacterAchievementInfo.ID) as LBStaticActorProcessingAchievement;
				bool flag = DestinyUIUtility.IsAchComplete(configDataCharacterAchievementInfo, StaticActor);
				if (obj == null)
				{
					component.SetToUIStateExtra("Gray");
				}
				else
				{
					component.SetToUIStateExtra(flag ? "Normal" : "Light");
				}
			}
			else
			{
				component.SetActiveSafely(_1: false);
			}
		}
	}

	private void ShowArtifactProgress(GameObject _1, int _1, int _1)
	{
		Text text = UIUtility.FindChildComponent<Text>(_1, "BottomGroup/LeftNumText", _1: false);
		Text text2 = UIUtility.FindChildComponent<Text>(_1, "BottomGroup/RightNumText", _1: false);
		if (text == null || text2 == null)
		{
			Debug.LogError("in ShowArtifactProgress, get error !");
			return;
		}
		text.text = _1.ToString();
		text2.text = _1.ToString();
	}

	public void OnSoulItemCb(CharacterSoulIconUIController _1)
	{
		foreach (CharacterSoulIconUIController item in m_soulIconLst)
		{
			item.ShowFrame(_1: false);
		}
		if (m_characterMode == CharacterMode.MyCharacter && _1.GetSlotStateName() == "Insetted")
		{
			_1.ShowFrame(_1: true);
		}
		if (OnEventShowOpenSlot != null)
		{
			OnEventShowOpenSlot(_1.WeaponInfo, _1.SlotIndex, _1.GetSlotStateName());
		}
	}

	private void OnSpectrumCb()
	{
		bool flag = ArtifactUtils.UseNewDivineWeapon(StaticActor);
		if (flag)
		{
			if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DivineWeaponRefine))
			{
				return;
			}
		}
		else if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WeaponAtlas))
		{
			return;
		}
		if (OnEventWeaponShowSpectrum != null)
		{
			OnEventWeaponShowSpectrum(WeaponInfo, flag);
		}
	}

	public void OnSoulPlanCb()
	{
		if (OnEventSoulSetPlan != null)
		{
			OnEventSoulSetPlan(WeaponInfo);
		}
	}

	private void OnArtifactCb()
	{
		if (OnEventArtifact != null)
		{
			OnEventArtifact(WeaponInfo);
		}
	}

	private void OnQuestCb()
	{
		if (OnEventQuest != null)
		{
			OnEventQuest(WeaponInfo);
		}
	}

	private void OnQuenchCb()
	{
		m_isLongPress = false;
		WeaponLevelUp();
	}

	private void OnQuenchLongIngCb(LevelLongPressUIController _1)
	{
		if (!Singleton<GuideManager>.Instance.isGuiding)
		{
			m_isLongPress = true;
			WeaponLevelUp();
		}
	}

	private void OnQuenchUpCb(LevelLongPressUIController _1)
	{
		m_isLongPress = false;
	}

	private void WeaponLevelUp(bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WeaponEnhance))
		{
			SetQuenchBtnUp();
			return;
		}
		int _2 = 0;
		int num = StaticActor._0024HMd().EnhanceLevel + 1;
		if (!m_playerContext.GamePlayer._0024hND(StaticActor._0024MIC(), num, out _2))
		{
			switch (_2)
			{
			case 3002:
				if (!ShowLackItem())
				{
					CommonUtility.ShowErrorCodeStringInfo(_2);
				}
				break;
			case 3710:
				ShowLevelLimitMessageBox(3710);
				break;
			default:
				CommonUtility.ShowErrorCodeStringInfo(_2);
				break;
			}
			SetQuenchBtnUp();
		}
		else if (OnEventWeaponLevelUp != null)
		{
			OnEventWeaponLevelUp(WeaponInfo);
		}
	}

	private void ShowLevelLimitMessageBox(int _1)
	{
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.WeaponToInner))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_WeaponTip1), () =>
			{
				GoToInner();
			}, null, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.WeaponToInner, !flag);
			}, "", ConfigDataUtils._0024nGb(StringTableId.StringTableId_WeaponTip3), ConfigDataUtils._0024nGb(StringTableId.StringTableId_WeaponTip2));
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
	}

	private void GoToInner()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_InnerPower) && OnEventOnGotoInner != null)
		{
			OnEventOnGotoInner(WeaponInfo);
		}
	}

	private void OnOneGradeCb()
	{
		if (OnEventOneClick != null)
		{
			OnEventOneClick();
		}
	}

	private void OnUseFaBaoBtnClick()
	{
		if (OnEventUseFabaoClick != null)
		{
			OnEventUseFabaoClick(m_characterShowInfo);
		}
	}

	private void OnChangeFaBaoBtnClick()
	{
		if (OnEventChangeFaBaoClick != null)
		{
			OnEventChangeFaBaoClick(m_characterShowInfo);
		}
	}

	private void OnGodWeaponBtnClick(GameObject _1)
	{
		UpdateWQuenchForDivine();
	}

	private void OnCuihuoBtnClick(GameObject _1)
	{
		UpdateWQuenchForCuihuo();
	}
}
