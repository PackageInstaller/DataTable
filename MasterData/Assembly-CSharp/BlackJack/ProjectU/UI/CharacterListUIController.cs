using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterListUIController : UIControllerBase
{
	public Color m_blackColor = new Color(8f / 255f, 1f / 255f, 1f / 255f);

	private int m_curPowerValue;

	public CharacterListMode m_curMode = CharacterListMode.ListMode;

	private CharacterMode m_characterMode;

	public int m_isAscend = 1;

	private List<CharacterShowInfo> m_unLockedHeroList = new List<CharacterShowInfo>();

	private List<CharacterShowInfo> m_lockedHeroList = new List<CharacterShowInfo>();

	private int m_curHeroIndex;

	private bool m_isUnLockHero = true;

	private CharFiltrateInfo m_filtrateInfo;

	private GameObjectPool<CharacterListItemUIController> m_heroCtrlPool;

	private GameObject m_listObj;

	public CharacterSortType m_characterSortType;

	public CharacterDialogUIController m_dialogUICtrl;

	private WeaponSoulDesUIController m_soulDesCtrl_;

	private GameObject m_namePrefabObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackToListButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_listBtn;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitBtn;

	[AutoBind("./Margin/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_infoBtn;

	[AutoBind("./Margin/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_infoRedPointComponent;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_margin;

	[AutoBind("./MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_magnifierButton;

	[AutoBind("./FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_collectButton;

	[AutoBind("./FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_collectButtonStateCtrl;

	[AutoBind("./Margin/HeroListPanel/HeroListScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_listContent;

	[AutoBind("./Margin/HeroListPanel/HeroListScrollView/Viewport/Content/NotGetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_noGetlistContent;

	[AutoBind("./Margin/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listRect;

	[AutoBind("./SetUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_setUpButton;

	[AutoBind("./StrarryButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_strarryButton;

	[AutoBind("./StrarryButton/HighLightImage", AutoBindAttribute.InitState.Inactive, false)]
	private Image m_highLightImage;

	[AutoBind("./StrarryButton/PointImage1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_destinypointImage1;

	[AutoBind("./StrarryButton/PointImage2", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_destinypointImage2;

	[AutoBind("./StrarryButton/PointImage3", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_destinypointImage3;

	[AutoBind("./StrarryButton/PointImage4", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_destinypointImage4;

	[AutoBind("./StrarryButton/PointImage5", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_destinypointImage5;

	[AutoBind("./StrarryButton/PointImage6", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_destinypointImage6;

	[AutoBind("./StrarryButton/PointImageBig", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_destinypointImageBig;

	[AutoBind("./Margin/DetialButtonGroup/ForwardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_forwardButton;

	[AutoBind("./Margin/DetialButtonGroup/ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewButton;

	[AutoBind("./Margin/DetialButtonGroup/CommentButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_commentButton;

	[AutoBind("./Margin/DetialButtonGroup/SkinChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skinChangeButton;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_wuNeiRedPointComponent;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton/YellowMark", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_wuNeiYellPointComponent;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_wuNeiButton;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wuNeiCtrl;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton/NeiLi/LightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_wuneiBarImage;

	[AutoBind("./Margin/DetialButtonGroup/MaterialButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_materialBtn;

	[AutoBind("./Margin/DetialButtonGroup/KuaiJieButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fastUpgradeBtn;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton/3CGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_3CItem1;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton/3CGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_3CItem2;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton/3CGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_3CItem3;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_3CFullItem;

	[AutoBind("./Margin/DetialButtonGroup/WuNeiButton/YuanXiPoint", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_reinforceState;

	[AutoBind("./HeroBreakPanel/BreakButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_breakAndSummyBtn;

	[AutoBind("./HeroBreakPanel/BreakButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_breakRedPointComponent;

	[AutoBind("./HeroBreakPanel/BreakButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_breakAndSummyBtnState;

	[AutoBind("./HeroBreakPanel/PieceGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fragmentBg;

	[AutoBind("./HeroBreakPanel/PieceGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fragmentNumText;

	[AutoBind("./HeroBreakPanel/PieceGroup/PieceImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./SummonEffect", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_summonEffect;

	[AutoBind("./PowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public ChangeNumberText m_fightNumText;

	[AutoBind("./PowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fightGroup;

	[AutoBind("./HeroBreakPanel/PieceGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./Margin/HeroNamePanel/NameTextDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameImage;

	[AutoBind("./Margin/HeroNamePanel/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Margin/HeroNamePanel/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityIcon;

	[AutoBind("./Margin/HeroNamePanel/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Margin/HeroNamePanel/CvInfoGourp/CVText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cVText;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dialogObj;

	[AutoBind("./Margin/HeroDetailPanel/StatePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_statePanel;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_statusToggleGroup;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup/StateToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_stateToggle;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup/WeaponToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_weaponToggle;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup/EquipToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_equiptToggle;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup/LifeToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_lifeToggle;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup/GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_godWeaponToggle;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup/EquipToggle", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_equiptToggleRedPointComponent;

	[AutoBind("./Margin/HeroDetailPanel/ToggleGroup/WeaponToggle", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_weaponToggleRedPointComponent;

	[AutoBind("./Margin/HeroDetailPanel/BGImages/ToggleBGGroup/ToggleBG1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponBG;

	[AutoBind("./Margin/HeroDetailPanel/BGImages/ToggleBGGroup/ToggleBG2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_equiptBG;

	[AutoBind("./Margin/HeroDetailPanel/BGImages/ToggleBGGroup/ToggleBG3 (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lifeBG;

	[AutoBind("./Margin/HeroDetailPanel/BGImages/ToggleBGGroup/ToggleBG3", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_godWeaponToggleBg;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_bgImage;

	[AutoBind("./RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./StrategyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_strategyBtn;

	[AutoBind("./HeroRateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rateBtn;

	[AutoBind("./OneUpGradeButtonDummy", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_oneUpGradeButtonDummy;

	[AutoBind("./ItemButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_itemButton;

	[AutoBind("./ItemButton/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_itemImage;

	[AutoBind("./Margin/HeroListPanel", AutoBindAttribute.InitState.Active, false)]
	public Transform m_listPanel;

	[AutoBind("./Margin/HeroListPanel/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sortBtn;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortUIState;

	[AutoBind("./Margin/HeroListPanel/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortText;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_ordertBtn;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_orderUIState;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/LevelToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_lvSortToggleEx;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/StarToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_starSortToggleEx;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/RarityToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_raritySortToggleEx;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/PowerToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_powerSortToggleEx;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/ProfessionToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_professionSortToggleEx;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/ZodiacToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_propertySortToggleEx;

	[AutoBind("./ReturnBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnSortBtn;

	[AutoBind("./Margin/HeroListPanel/SearchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_searchPanel;

	[AutoBind("./Margin/HeroListPanel/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filtrateBtn;

	[AutoBind("./Margin/HeroListPanel/FilterButton/Filter", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filtrateBtnBlue;

	[AutoBind("./Margin/HeroListPanel/FilterButton/FilterOrange", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filtrateBtnOrange;

	[AutoBind("./Margin/HeroListPanel/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filtrateBtnStateCtrl;

	[AutoBind("./SkillDetailPanel", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_skillDetailPanel;

	[AutoBind("./ItemForgeUIPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulDesPanel;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./WeaponGradeUpSucceedPanel/Text/WeaponGradeDesc", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponGradeDesc;

	[AutoBind("./WeaponGradeUpSucceedPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weaponGradeSuccessState;

	[AutoBind("./WeaponGradeUpSucceedPanel/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_weaponGradeSuccessBtn;

	[AutoBind("./KaiKongSucceedPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weaponOpenSlotSuccessState;

	[AutoBind("./KaiKongSucceedPanel/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_weaponOpenSlotSuccessCloseBtn;

	[AutoBind("./HeroBreakPanel/UniversalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_universalGroup;

	[AutoBind("./HeroBreakPanel/UniversalGroup/PieceImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_pieceImage;

	[AutoBind("./HeroBreakPanel/UniversalGroup/SplinterButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_splinterButton;

	[AutoBind("./HeroBreakPanel/UniversalGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./CollectionButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_collectionButton;

	private GameObjectPoolIns m_heroDummyPool;

	private float m_rowHeight;

	private int m_itemsOfOneRow;

	private int m_itemsOfOnePage;

	private Rect m_lastViewRect = new Rect(0f, 0f, 0f, 0f);

	private Queue<CharacterListItemUIController> m_outViewCtrls = new Queue<CharacterListItemUIController>();

	private List<int> m_filledIndexs = new List<int>();

	private bool m_isSwitching;

	public int CurHeroIndex => m_curHeroIndex;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public CharacterSearchFilterUIController SearchFilterCtrl { get; private set; }

	public WeaponSoulDesUIController m_soulDesCtrl
	{
		get
		{
			if (null == m_soulDesCtrl_)
			{
				m_soulDesCtrl_ = GameObjectUtility.AddControllerToGameObject<WeaponSoulDesUIController>(m_soulDesPanel);
				m_soulDesCtrl_.Belongtask = UIManager.Instance.FindUITaskWithName("CharacterListUITask") as CharacterListUITask;
			}
			return m_soulDesCtrl_;
		}
	}

	public event Action<int> EventOnUpdateViewInListAndDetail;

	public event Action<bool> EventOnUpdateGMStatus;

	public event Action EventOnSearchFilterUpdate;

	public event Action EventOnSearchFilterClose;

	public event Action EventOnSearchFilterOpen;

	public UIProcess CreateShowPanelState(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public CharacterShowInfo GetCurHeroInfo()
	{
		if (m_curHeroIndex < m_unLockedHeroList.Count)
		{
			if (m_unLockedHeroList.IsIndexValid(m_curHeroIndex))
			{
				return m_unLockedHeroList.get_Item(m_curHeroIndex);
			}
			return null;
		}
		if (m_lockedHeroList.IsIndexValid(m_curHeroIndex - m_unLockedHeroList.Count))
		{
			return m_lockedHeroList.get_Item(m_curHeroIndex - m_unLockedHeroList.Count);
		}
		return null;
	}

	public void UpdateHeroList(List<CharacterShowInfo> _1, List<CharacterShowInfo> _1, CharacterListMode _1 = CharacterListMode.ListMode, CharacterMode _1 = CharacterMode.MyCharacter, CharacterSortType _1 = CharacterSortType.Lv, int _1 = 0, CharFiltrateInfo _1 = null)
	{
		m_curMode = _1;
		m_characterSortType = _1;
		m_characterMode = _1;
		SetCurCharacterList(_1, _1);
		m_curHeroIndex = CalCurHeroIndex(_1);
		m_filtrateInfo = _1;
		UpdateIsLockHero();
	}

	public void UpdateView(bool _1 = true)
	{
		if (GetCurHeroInfo() != null)
		{
			UpdateListGroup(_1);
			UpdateRightCharacterInfo();
			UpdateSortInfo();
			UpdateStausByCharaterMode();
			UpdateCommonFragMat();
			UpdateReinforceInfo();
		}
		else
		{
			UpdateListGroup(_1);
			Debug.LogError("UpdateView , UpdateView error !!!");
		}
	}

	public void SetCharacterInfoList(List<CharacterShowInfo> _1, List<CharacterShowInfo> _1, int _1 = 0)
	{
		SetCurCharacterList(_1, _1);
		m_curHeroIndex = CalCurHeroIndex(_1);
		UpdateIsLockHero();
	}

	public void SetCurCharacterList(List<CharacterShowInfo> _1, List<CharacterShowInfo> _1)
	{
		m_unLockedHeroList = _1;
		m_lockedHeroList = _1;
	}

	public int CalCurHeroIndex(int _1)
	{
		int result = 0;
		for (int i = 0; i < m_unLockedHeroList.Count; i++)
		{
			if (_1 == m_unLockedHeroList.get_Item(i).m_confInfo.ID)
			{
				return i;
			}
		}
		for (int j = 0; j < m_lockedHeroList.Count; j++)
		{
			if (_1 == m_lockedHeroList.get_Item(j).m_confInfo.ID)
			{
				return j + m_unLockedHeroList.Count;
			}
		}
		return result;
	}

	public void ClearHeroList()
	{
		m_heroCtrlPool.Destroy();
	}

	public void UpdateListGroup(bool _1 = true)
	{
		if (!_1)
		{
			return;
		}
		m_heroCtrlPool.Deactive();
		DeactiveDummy();
		for (int i = 0; i < m_unLockedHeroList.Count; i++)
		{
			CharacterListItemUIController characterListItemUIController = AllocateCharController(i, out var _2);
			if (characterListItemUIController != null)
			{
				characterListItemUIController.InitializeCharacter(m_unLockedHeroList.get_Item(i), i, m_curHeroIndex);
				if (_2)
				{
					characterListItemUIController.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController.EventOnHeroItemClick, new Action<CharacterListItemUIController>(HeroIconClick));
				}
				characterListItemUIController.transform.SetParent(m_listContent);
			}
		}
		for (int j = 0; j < m_lockedHeroList.Count; j++)
		{
			CharacterListItemUIController characterListItemUIController2 = AllocateCharController(j + m_unLockedHeroList.Count, out var _3, m_noGetlistContent.gameObject);
			if (characterListItemUIController2 != null)
			{
				characterListItemUIController2.InitializeCharacter(m_lockedHeroList.get_Item(j), j + m_unLockedHeroList.Count, m_curHeroIndex);
				if (_3)
				{
					characterListItemUIController2.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController2.EventOnHeroItemClick, new Action<CharacterListItemUIController>(HeroIconClick));
				}
			}
		}
		OnUpdateListGroupEnd4Dummy();
	}

	public GameObject GetHeroIconObj(int _1)
	{
		if (m_heroCtrlPool == null)
		{
			return null;
		}
		foreach (CharacterListItemUIController item in m_heroCtrlPool.GetList())
		{
			if (item.ShowInfo != null && item.ShowInfo.m_confInfo != null && item.ShowInfo.m_confInfo.ID == _1)
			{
				return item.gameObject;
			}
		}
		return null;
	}

	public void ShowSortGroupPanel()
	{
		m_sortUIState.SetToUIStateExtra("Show");
		m_returnSortBtn.SetActiveSafely(_1: true);
		UpdateSortToggle();
	}

	private void UpdateSortToggle()
	{
		m_lvSortToggleEx.ResetOffColor();
		m_starSortToggleEx.ResetOffColor();
		m_raritySortToggleEx.ResetOffColor();
		m_powerSortToggleEx.ResetOffColor();
		m_professionSortToggleEx.ResetOffColor();
		m_propertySortToggleEx.ResetOffColor();
		if (m_characterSortType == CharacterSortType.Lv)
		{
			m_lvSortToggleEx.isOn = true;
			m_lvSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.StarLv)
		{
			m_starSortToggleEx.isOn = true;
			m_starSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Rarity)
		{
			m_raritySortToggleEx.isOn = true;
			m_raritySortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Power)
		{
			m_powerSortToggleEx.isOn = true;
			m_powerSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Professsion)
		{
			m_professionSortToggleEx.isOn = true;
			m_professionSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Property)
		{
			m_propertySortToggleEx.isOn = true;
			m_propertySortToggleEx.ResetOnColor();
		}
	}

	public void UpdateRightCharacterInfo()
	{
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo == null)
		{
			return;
		}
		StaticActor info = curHeroInfo.m_info;
		Rarity rarity = curHeroInfo.m_confInfo.Rarity;
		int num = curHeroInfo.m_confInfo.CharacterShowId;
		double num2 = 0.0;
		if (info != null)
		{
			rarity = info._0024EFC();
			num = info._0024NIC();
			num2 = curHeroInfo.m_info._0024hmd();
		}
		m_heroWrap.SetActor(num, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_heroWrap.SetNormalColor();
		m_heroWrap.Stop(0f);
		m_heroWrap.SetParticleActive(_1: true);
		int characterShowId = curHeroInfo.m_confInfo.CharacterShowId;
		characterShowId = info?._0024NIC() ?? characterShowId;
		m_dialogUICtrl.InitDialog(characterShowId, CharacterDialogUIController.DialogShowState.All, m_heroWrap);
		if (!m_isUnLockHero)
		{
			m_heroWrap.SetColor(m_blackColor);
			m_heroWrap.Play("idle_Normal_UI", 0f, _1: true, () =>
			{
			});
			m_heroWrap.SetParticleActive(_1: false);
		}
		if (!string.IsNullOrEmpty(curHeroInfo.m_confInfo.GetCharacterNameImgPath()))
		{
			if (m_namePrefabObj != null)
			{
				UnityEngine.Object.DestroyImmediate(m_namePrefabObj);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(curHeroInfo.m_confInfo.GetCharacterNameImgPath());
			if ((bool)asset)
			{
				m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
				m_namePrefabObj.transform.SetParent(m_nameImage.transform, worldPositionStays: false);
			}
		}
		ConfigDataCharacterShowInfo characterShowInfo = curHeroInfo.m_confInfo.GetCharacterShowInfo();
		if (characterShowInfo != null)
		{
			m_nameText.text = characterShowInfo.NamePingYing;
			m_cVText.text = ConfigDataUtils._0024MGb(characterShowInfo.CVNameStrKey);
		}
		UIUtility.SetRareImg(m_qualityIcon, rarity, curHeroInfo.m_confInfo.ID);
		m_infoBtn.gameObject.SetActive(value: false);
		if (m_isUnLockHero && m_curMode == CharacterListMode.ListMode)
		{
			m_infoBtn.gameObject.SetActive(value: true);
		}
		UpdateForwardBtn();
		ShowStarUpOrComposeInfo();
		m_wuNeiCtrl.SetToUIStateExtra((num2 > 0.0) ? "Neili" : "WithoutNeili");
		m_wuneiBarImage.fillAmount = (float)num2;
		if (info == null || ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(info.GetCharacterId()) == null || num2 <= 0.0)
		{
			m_3CFullItem.SetToUIStateExtra((num2 >= 1.0) ? "Full" : "UnFull");
			m_3CItem1.gameObject.SetActiveSafely(_1: false);
			m_3CItem2.gameObject.SetActiveSafely(_1: false);
			m_3CItem3.gameObject.SetActiveSafely(_1: false);
			return;
		}
		int characterId = info.GetCharacterId();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(characterId);
		List<CommonUIStateController> list = new List<CommonUIStateController> { m_3CItem1, m_3CItem2, m_3CItem3 };
		bool flag = true;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if (num3 < configDataInnerForceCharacterInfo.ArcaneSkills.Count)
			{
				list.get_Item(num3).gameObject.SetActiveSafely(_1: true);
				ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(characterId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(num3));
				bool flag2 = configDataInnerForceArcaneSkillInfo != null && CharacterInnerUIUtil.HaveLearnedArcaneSkillIdByActor(curHeroInfo.m_info, configDataInnerForceArcaneSkillInfo.Skill1);
				bool flag3 = configDataInnerForceArcaneSkillInfo != null && CharacterInnerUIUtil.HaveLearnedArcaneSkillIdByActor(curHeroInfo.m_info, configDataInnerForceArcaneSkillInfo.Skill2);
				list.get_Item(num3).SetToUIStateExtra(flag2 ? "Light" : "Normal");
				flag &= flag3;
			}
			else
			{
				list.get_Item(num3).gameObject.SetActiveSafely(_1: false);
			}
		}
		flag &= num2 >= 1.0;
		m_3CFullItem.SetToUIStateExtra(flag ? "Full" : "UnFull");
	}

	private void UpdateForwardBtn()
	{
		if (m_curMode != CharacterListMode.ListMode)
		{
			m_reviewButton.SetActiveSafely(_1: true);
			m_forwardButton.SetActiveSafely(_1: true);
		}
		bool flag = m_characterMode == CharacterMode.MyCharacter;
		if (m_unLockedHeroList.Count == 1 && !flag)
		{
			m_reviewButton.SetActiveSafely(_1: false);
			m_forwardButton.SetActiveSafely(_1: false);
		}
	}

	public void InitDialog()
	{
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo != null)
		{
			int characterShowId = curHeroInfo.m_confInfo.CharacterShowId;
			characterShowId = ((curHeroInfo.m_info != null) ? curHeroInfo.m_info._0024NIC() : characterShowId);
			m_dialogUICtrl.InitDialog(characterShowId, CharacterDialogUIController.DialogShowState.All, m_heroWrap);
		}
	}

	public void UpdateRedPointComponent()
	{
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo == null)
		{
			return;
		}
		int iD = curHeroInfo.m_confInfo.ID;
		IEnumerable<IStaticActor> enumerable = m_playerContext.GamePlayer._0024QmD();
		if (m_characterMode == CharacterMode.MyCharacter)
		{
			foreach (IStaticActor item in enumerable)
			{
				CharacterUtil.UpdateShowRedPoint(item as StaticActor);
			}
		}
		else
		{
			foreach (CharacterShowInfo unLockedHero in m_unLockedHeroList)
			{
				CharacterUtil.UpdateOtherRedPoint(unLockedHero.m_info);
			}
		}
		m_infoRedPointComponent._0024hpb(0, curHeroInfo.m_confInfo.ID);
		m_infoRedPointComponent._0024Fpb();
		m_breakRedPointComponent._0024hpb(0, curHeroInfo.m_confInfo.ID);
		m_breakRedPointComponent._0024Fpb();
		m_equiptToggleRedPointComponent._0024hpb(0, iD);
		m_equiptToggleRedPointComponent._0024Fpb();
		m_weaponToggleRedPointComponent._0024hpb(0, iD);
		m_weaponToggleRedPointComponent._0024Fpb();
		m_wuNeiRedPointComponent._0024hpb(0, iD);
		m_wuNeiRedPointComponent._0024Fpb();
		m_wuNeiYellPointComponent._0024hpb(0, iD);
		m_wuNeiYellPointComponent._0024Fpb();
	}

	private void ShowStarUpOrComposeInfo()
	{
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo == null)
		{
			return;
		}
		StaticActor info = curHeroInfo.m_info;
		int num = 1;
		if (curHeroInfo.m_growInfo == null)
		{
			Debug.LogError("in charcterlIst, get growth error!");
			return;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int composeAndUpStarItemId = curHeroInfo.m_growInfo.ComposeAndUpStarItemId;
		BagItem bagItem = m_playerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, composeAndUpStarItemId);
		if (bagItem != null)
		{
			num2 = bagItem.m_count;
		}
		BagItem commonFragBagItem = CharacterUtil.GetCommonFragBagItem();
		if (commonFragBagItem != null && CharacterUtil.CanUserCommonFrag(curHeroInfo.m_info))
		{
			num4 = commonFragBagItem.m_count;
		}
		m_fragmentBg.SetActiveSafely(_1: true);
		if (m_isUnLockHero && info != null)
		{
			if (info._0024BFC() <= curHeroInfo.m_growInfo.UpStarCounts.Count)
			{
				num3 = curHeroInfo.m_growInfo.UpStarCounts.get_Item(info._0024BFC() - 1);
				num = info._0024BFC();
				if (num2 >= num3)
				{
					m_breakAndSummyBtnState.SetToUIStateExtra("CanBreak");
				}
				else if (num2 + num4 >= num3)
				{
					m_breakAndSummyBtnState.SetToUIStateExtra("CanBreakWeak");
				}
				else
				{
					m_breakAndSummyBtnState.SetToUIStateExtra("Break");
				}
			}
			else
			{
				num3 = 0;
				num = info._0024BFC();
				m_breakAndSummyBtnState.SetToUIStateExtra("ExChange");
			}
		}
		else
		{
			num = curHeroInfo.m_confInfo.InitStar;
			num3 = curHeroInfo.m_growInfo.ComposeCount;
			if (num2 + num4 >= num3)
			{
				m_breakAndSummyBtnState.SetToUIStateExtra("Summon");
			}
			else
			{
				m_breakAndSummyBtnState.SetToUIStateExtra("SummonGrey");
			}
		}
		UIUtility.SetGameObjectChildrenActive(m_starGroup.gameObject, num);
		UIUtility.SetItemIcon(m_headIcon, composeAndUpStarItemId, ItemType.ItemType_CharacterFragment);
		m_fragmentNumText.text = ((num3 > 0) ? (num2 + "/" + num3) : num2.ToString());
		UpdateCommonFragMat();
	}

	private void UpdateCommonFragMat()
	{
		m_universalGroup.SetActiveSafely(_1: false);
		if (m_characterMode != CharacterMode.MyCharacter)
		{
			return;
		}
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo != null && curHeroInfo.m_info != null)
		{
			if (CharacterUtil.CanUserCommonFrag(curHeroInfo.m_info))
			{
				m_universalGroup.SetActiveSafely(_1: true);
			}
			ConfigDataItemInfo value = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().FirstOrDefault((KeyValuePair<int, ConfigDataItemInfo> keyValuePair) => keyValuePair.Value.ItemType == ItemType.ItemType_CommonCharacterFrag).Value;
			if (value != null)
			{
				int num = m_playerContext.GamePlayer._0024Qtd(value.ID, value.ItemType);
				m_pieceImage.sprite = AssetUtility.GetSprite(value.ItemIcon);
				m_valueText.text = num.ToString();
			}
		}
	}

	public void UpdateBattlePower()
	{
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo == null)
		{
			return;
		}
		StaticActor info = curHeroInfo.m_info;
		if (info != null)
		{
			m_fightGroup.SetActiveSafely(_1: true);
			int num = info._0024dJC();
			if (m_curPowerValue == 0 || m_characterMode != CharacterMode.MyCharacter)
			{
				m_fightNumText.StopCoroutines();
				m_fightNumText.text = num.ToString();
			}
			else
			{
				m_fightNumText.PlayNumberChgByTimes(m_curPowerValue, num, 1);
			}
			m_curPowerValue = num;
		}
		else
		{
			m_fightGroup.SetActiveSafely(_1: false);
		}
	}

	public void ResetActorBattlePower()
	{
		m_curPowerValue = 0;
	}

	public void ResetScrollViewToTop()
	{
		m_listRect.normalizedPosition = Vector2.one;
	}

	public Vector2 GetBgImageSizeDelta()
	{
		return m_bgImage.rect.size;
	}

	public Vector2 GetBgImageScale()
	{
		return m_bgImage.localScale;
	}

	public void InitStatus()
	{
		ToggleEx[] array = new ToggleEx[5] { m_stateToggle, m_weaponToggle, m_equiptToggle, m_godWeaponToggle, m_lifeToggle };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].group = m_statusToggleGroup;
		}
		m_sortUIState.SetActiveSafely(_1: false);
	}

	public void UpdateStausByCharaterMode()
	{
		UpdateBattlePower();
		bool flag = m_characterMode == CharacterMode.MyCharacter;
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		m_lifeToggle.SetActiveSafely(flag);
		m_lifeBG.SetActiveSafely(flag);
		m_magnifierButton.SetActiveSafely(m_isUnLockHero && curHeroInfo != null);
		bool flag2 = flag && !SearchFilterCtrl.IsShowingUI;
		m_filtrateBtn.SetActiveSafely(flag2);
		if (flag2)
		{
			m_filtrateBtnStateCtrl.SetToUIStateExtra((m_filtrateInfo != null && m_filtrateInfo.HasValue()) ? "Orange" : "Blue");
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ((curHeroInfo != null) ? ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(curHeroInfo.m_confInfo.ID) : null);
		m_skinChangeButton.SetActiveSafely(m_curMode != CharacterListMode.ListMode && configDataCharacterBaseInfo != null);
		bool flag3 = ((m_curMode != CharacterListMode.ListMode) & flag) && curHeroInfo != null && curHeroInfo.m_info != null && CharacterFastUpgradeUtil.CanOpenFastUpgrade(curHeroInfo.m_info._0024MIC());
		m_fastUpgradeBtn.SetActiveSafely(flag3);
		m_rankBtn.SetActiveSafely(flag && curHeroInfo != null && curHeroInfo.m_info != null);
		m_strategyBtn.SetActiveSafely(flag && curHeroInfo != null && curHeroInfo.m_info != null);
		m_setUpButton.SetActiveSafely(flag && curHeroInfo != null && curHeroInfo.m_info != null);
		bool flag4 = flag && curHeroInfo != null && curHeroInfo.m_info != null && curHeroInfo.m_info._0024wld() && ArtifactUtils.IsStaryCryOpen(curHeroInfo.m_info);
		m_godWeaponToggle.SetActiveSafely(flag4);
		m_godWeaponToggleBg.SetActiveSafely(flag4);
		m_strarryButton.SetActiveSafely(flag && curHeroInfo != null && curHeroInfo.m_info != null && CharacterUtil.CheckCharacterDestinyOpen(curHeroInfo.m_info));
		m_rateBtn.SetActiveSafely(IsRateVisible());
		UpdateDestinyBtn();
		m_mainButton.SetActiveSafely(flag);
		m_itemButton.SetActiveSafely(flag && curHeroInfo != null && curHeroInfo.m_info != null && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Shenlinjindan, _1: false));
		bool flag5 = (curHeroInfo != null && m_isUnLockHero) & flag;
		m_collectButton.SetActiveSafely(flag5);
		if (flag5)
		{
			m_collectButtonStateCtrl.SetToUIStateExtra(GameStaticVar.gamePlayer._0024MMD().Contains(GetCurHeroInfo().m_confInfo.ID) ? "Normal" : "Gray");
		}
		UpdateExclusiveMaterialBtnState(flag, curHeroInfo);
		m_collectionButton.SetActiveSafely(flag5 && CharacterUtil.IsURBoxValid(GameStaticVar.gamePlayer._0024fDD(GetCurHeroInfo().m_confInfo.ID)));
	}

	private void UpdateExclusiveMaterialBtnState(bool _1, CharacterShowInfo _1)
	{
		UIStateDesc currentUIState = m_panelState.GetCurrentUIState();
		if (_1 && _1 != null && currentUIState != null && (currentUIState.StateName.Equals("ListToDetail") || currentUIState.StateName.Equals("StartDetail")) && SpecificMaterialUtility.HaveExclusiveMaterial(_1.m_confInfo.ID))
		{
			m_materialBtn.SetActiveSafely(_1: true);
		}
		else
		{
			m_materialBtn.SetActiveSafely(_1: false);
		}
	}

	public void SetToggleToInfo()
	{
		m_statePanel.SetActiveSafely(_1: true);
		SetTogleIndexOn(m_stateToggle, _1: true);
	}

	public void SetToggleToWeapon()
	{
		SetTogleIndexOn(m_weaponToggle);
	}

	public void SetToggleToEquip()
	{
		SetTogleIndexOn(m_equiptToggle);
	}

	public void SetToggleStarCry()
	{
		SetTogleIndexOn(m_godWeaponToggle);
	}

	private void SetTogleIndexOn(ToggleEx _1, bool _1 = false)
	{
		ToggleEx[] array = new ToggleEx[4] { m_stateToggle, m_weaponToggle, m_equiptToggle, m_godWeaponToggle };
		foreach (ToggleEx toggleEx in array)
		{
			if (toggleEx == _1)
			{
				toggleEx.isOn = true;
			}
			else if (_1)
			{
				toggleEx.isOn = false;
			}
		}
		_1.UpdateShowOrHideObj();
	}

	private void UpdateSortInfo()
	{
		string charSortTypeStr = CharacterUtil.GetCharSortTypeStr(m_characterSortType);
		if (!string.IsNullOrEmpty(charSortTypeStr))
		{
			m_sortText.text = charSortTypeStr;
		}
		m_orderUIState.SetToUIStateExtra((m_isAscend == 1) ? "Down" : "Up");
	}

	public void ShowSkillDesc(int _1, SkillTypeEnum _1)
	{
		CommonSkillDescUIControllder commonSkillDescUIControllder = null;
		for (int i = 0; i < m_skillDetailPanel.transform.childCount; i++)
		{
			commonSkillDescUIControllder = m_skillDetailPanel.transform.GetChild(i).GetComponent<CommonSkillDescUIControllder>();
			if (commonSkillDescUIControllder != null)
			{
				break;
			}
		}
		if (commonSkillDescUIControllder == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
			commonSkillDescUIControllder = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			gameObject.transform.SetParent(m_skillDetailPanel.transform, worldPositionStays: false);
		}
		commonSkillDescUIControllder.ShowSkillDesc(_1, _1);
	}

	public void ShowBuf(int _1)
	{
		CommonSkillDescUIControllder commonSkillDescUIControllder = null;
		for (int i = 0; i < m_skillDetailPanel.transform.childCount; i++)
		{
			commonSkillDescUIControllder = m_skillDetailPanel.transform.GetChild(i).GetComponent<CommonSkillDescUIControllder>();
			if (commonSkillDescUIControllder != null)
			{
				break;
			}
		}
		if (commonSkillDescUIControllder == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
			commonSkillDescUIControllder = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			gameObject.transform.SetParent(m_skillDetailPanel.transform, worldPositionStays: false);
		}
		commonSkillDescUIControllder.ShowSingleBufDesc(_1);
	}

	public UIProcess CreateOpenSlotSuccess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_weaponOpenSlotSuccessState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateWeaponGradeSuccess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_weaponGradeSuccessState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowWeaponGradeSuccess(WeaponInfo _1)
	{
		m_weaponGradeDesc.text = "";
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		m_heroCtrlPool = new GameObjectPool<CharacterListItemUIController>();
		m_heroCtrlPool.Setup(asset, m_listContent.gameObject);
		m_heroWrap.Init(m_staticHeroWrap);
		m_heroWrap.actionOnClick = OnActorClick;
		m_returnSortBtn.onClick.AddListener(CloseSortTypesPanel);
		m_commentButton.GetComponent<Image>().enabled = false;
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialogObj);
		m_summonEffect.SetActiveSafely(_1: false);
		m_godWeaponToggle.OnClickBefore = OnClickBefore;
		SearchFilterCtrl = CharacterSearchFilterUIController.Bind(m_searchPanel);
		SearchFilterCtrl.EventOnTriggerSearch += OnSearchKeyFilter;
		SearchFilterCtrl.EventOnClose += OnSearchKeyFilterClose;
		SearchFilterCtrl.EventOnOpen += OnSearchKeyFilterOpen;
		OnBindFiledsCompletedDummy();
	}

	private void OnSearchKeyFilter()
	{
		if (EventOnSearchFilterUpdate != null)
		{
			EventOnSearchFilterUpdate();
		}
	}

	private void OnSearchKeyFilterClose()
	{
		if (EventOnSearchFilterClose != null)
		{
			EventOnSearchFilterClose();
		}
	}

	private void OnSearchKeyFilterOpen()
	{
		if (EventOnSearchFilterOpen != null)
		{
			EventOnSearchFilterOpen();
		}
	}

	private bool OnClickBefore()
	{
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo == null || curHeroInfo.m_info._0024uld() == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DivineWeaponTip4);
			return false;
		}
		if (!ArtifactUtils.IsStaryCryOpen(curHeroInfo.m_info))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DivineWeaponTip4);
			return false;
		}
		return true;
	}

	private void OnActorClick(FlatActorWrap _1)
	{
		if (m_curHeroIndex < m_unLockedHeroList.Count)
		{
			m_dialogUICtrl.IsRight = m_curMode == CharacterListMode.ListMode;
			m_dialogUICtrl.PlayOneRandomPerformance();
		}
	}

	public void CloseSortTypesPanel()
	{
		if (EventOnUpdateGMStatus != null)
		{
			EventOnUpdateGMStatus(obj: true);
		}
		m_sortUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_returnSortBtn.SetActiveSafely(_1: false);
			m_sortUIState.SetActiveSafely(_1: false);
		});
	}

	private void HeroIconClick(CharacterListItemUIController _1)
	{
		CharacterListItemUIController charControllerByIdx = GetCharControllerByIdx(m_curHeroIndex);
		if (null != charControllerByIdx)
		{
			charControllerByIdx.SetSelect(_1: false);
		}
		CharacterShowInfo showInfo = _1.ShowInfo;
		m_curHeroIndex = _1.IndexCtrl;
		_1.SetSelect(_1: true);
		UpdateIsLockHero();
		if (EventOnUpdateViewInListAndDetail != null)
		{
			EventOnUpdateViewInListAndDetail(showInfo.m_confInfo.ID);
		}
		UpdateRightCharacterInfo();
		UpdateBattlePower();
		UpdateStausByCharaterMode();
		UpdateRedPointComponent();
		UpdateReinforceInfo();
		if (GetCurHeroInfo() != null && GetCurHeroInfo().m_info != null)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.Gm_CharSelected, GetCurHeroInfo().m_info._0024MIC());
		}
	}

	private void UpdateIsLockHero()
	{
		if (m_curHeroIndex < m_unLockedHeroList.Count)
		{
			m_isUnLockHero = true;
		}
		else
		{
			m_isUnLockHero = false;
		}
	}

	private bool IsRateVisible()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterEvaluate, _1: false))
		{
			return false;
		}
		bool flag = m_characterMode == CharacterMode.MyCharacter;
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (flag && curHeroInfo != null && curHeroInfo.m_info != null)
		{
			return CharacterUtil.GetCharacterEvaluateInfoById(curHeroInfo.m_info._0024MIC()) != null;
		}
		return false;
	}

	private void UpdateDestinyBtn()
	{
		if (m_characterMode != CharacterMode.MyCharacter)
		{
			return;
		}
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo == null || curHeroInfo.m_info == null)
		{
			return;
		}
		m_highLightImage.SetActiveSafely(_1: false);
		int num = 0;
		Image[] array = new Image[7] { m_destinypointImage1, m_destinypointImage2, m_destinypointImage3, m_destinypointImage4, m_destinypointImage5, m_destinypointImage6, m_destinypointImageBig };
		if (DestinyUIUtility.GetStarGazingInfoCfgByCharID(curHeroInfo.m_info._0024MIC()) == null)
		{
			return;
		}
		IEnumerable<CharacterStargazingStepInfo> enumerable = curHeroInfo.m_info._0024DNC();
		int num2 = 0;
		foreach (CharacterStargazingStepInfo item in enumerable)
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId);
			bool flag = item.Level >= configDataCharacterStargazingStepInfo.LevelNum;
			if (array.Length > num2)
			{
				array[num2].SetActiveSafely(flag);
			}
			if (flag)
			{
				num++;
			}
			num2++;
		}
		IEnumerable<CharacterStargazingStepInfo> enumerable2 = curHeroInfo.m_info._0024ENC();
		bool flag2 = true;
		foreach (CharacterStargazingStepInfo item2 in enumerable2)
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item2.StepId);
			if (item2.Level < configDataCharacterStargazingStepInfo2.LevelNum)
			{
				flag2 = false;
				break;
			}
		}
		m_highLightImage.SetActiveSafely((num >= 7) & flag2);
	}

	public void ShowInnerSuccess(StaticActor _1, float _1 = 0f)
	{
	}

	private void UpdateReinforceInfo()
	{
		m_reinforceState.SetActiveSafely(_1: false);
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_ReInforceSystem, out var _))
		{
			return;
		}
		CharacterShowInfo curHeroInfo = GetCurHeroInfo();
		if (curHeroInfo == null)
		{
			return;
		}
		StaticActor info = curHeroInfo.m_info;
		if (info != null && info._0024hmd() >= 1.0)
		{
			if (!info._0024ChC())
			{
				m_reinforceState.SetToUIStateExtra("None");
				return;
			}
			bool flag = info._0024ehC().Any();
			m_reinforceState.SetToUIStateExtra(flag ? "Studied" : "Studying");
		}
	}

	private void OnBindFiledsCompletedDummy()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroItemUIPrefabDummy.prefab");
		m_heroDummyPool = new GameObjectPoolIns();
		m_heroDummyPool.Setup(asset, m_listContent.gameObject);
		m_listRect.onValueChanged.AddListener(OnScrollValueChange);
		UpdateItemsNumOfOnePage();
	}

	private void UpdateItemsNumOfOnePage()
	{
		Rect rect = m_listRect.viewport.rect;
		if (!rect.Equals(m_lastViewRect) && !(rect.height < m_lastViewRect.height - 1f))
		{
			m_lastViewRect = rect;
			GridLayoutGroup component = m_listContent.GetComponent<GridLayoutGroup>();
			m_rowHeight = component.cellSize.y + component.spacing.y;
			float num = component.cellSize.x + component.spacing.x;
			int num2 = Mathf.CeilToInt(rect.height / m_rowHeight) + 1;
			m_itemsOfOneRow = Mathf.FloorToInt(rect.width / num);
			int itemsOfOnePage = m_itemsOfOnePage;
			m_itemsOfOnePage = num2 * m_itemsOfOneRow;
			int count = m_heroDummyPool.m_list.Count;
			int num3 = ((m_itemsOfOnePage > itemsOfOnePage) ? (m_itemsOfOnePage - itemsOfOnePage) : 0);
			int num4 = count - 1;
			while (num4 >= 0 && num4 > count - num3 - 1)
			{
				UnityEngine.Object.Destroy(m_heroDummyPool.m_list.get_Item(num4));
				m_heroDummyPool.m_list.RemoveAt(num4);
				num4--;
			}
		}
	}

	private void DeactiveDummy()
	{
		m_heroDummyPool.Deactive();
		List<GameObject> list = m_heroDummyPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).transform.SetAsLastSibling();
		}
		UpdateItemsNumOfOnePage();
	}

	private CharacterListItemUIController AllocateCharController(int _1, out bool _1, GameObject _1 = null)
	{
		if (null == _1)
		{
			_1 = m_listContent.gameObject;
		}
		if (_1 < m_itemsOfOnePage)
		{
			return m_heroCtrlPool.Allocate(out _1, _1);
		}
		m_heroDummyPool.Allocate(out _1, _1);
		return null;
	}

	private void OnScrollValueChange(Vector2 _1)
	{
		if (!m_isSwitching && m_unLockedHeroList.Count + m_lockedHeroList.Count > m_itemsOfOnePage)
		{
			SwitchDummyAndHeroCtrls();
		}
	}

	private void OnUpdateListGroupEnd4Dummy()
	{
		if (m_unLockedHeroList.Count + m_lockedHeroList.Count <= m_itemsOfOnePage)
		{
			return;
		}
		List<CharacterListItemUIController> list = m_heroCtrlPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			CharacterListItemUIController characterListItemUIController = list.get_Item(i);
			Transform transform = characterListItemUIController.transform;
			if (transform.parent == m_listContent && transform.GetSiblingIndex() != characterListItemUIController.IndexCtrl)
			{
				transform.SetSiblingIndex(characterListItemUIController.IndexCtrl);
			}
			else if (transform.parent == m_noGetlistContent)
			{
				int num = characterListItemUIController.IndexCtrl - m_unLockedHeroList.Count;
				if (transform.GetSiblingIndex() != num)
				{
					transform.SetSiblingIndex(num);
				}
			}
		}
		SwitchDummyAndHeroCtrls();
	}

	private void SwitchDummyAndHeroCtrls()
	{
		int num = m_unLockedHeroList.Count + m_lockedHeroList.Count;
		int num2 = Mathf.FloorToInt(Mathf.Clamp(m_listRect.content.anchoredPosition.y, 0f, m_listRect.content.rect.height) / m_rowHeight);
		int num3 = m_unLockedHeroList.Count / m_itemsOfOneRow;
		num3 += ((m_unLockedHeroList.Count % m_itemsOfOneRow != 0) ? 1 : 0);
		int num4 = ((num2 >= num3) ? (num3 * m_itemsOfOneRow - m_unLockedHeroList.Count) : 0);
		int num5 = Mathf.Clamp(num2 * m_itemsOfOneRow - num4, 0, num - 1);
		int num6 = Mathf.Clamp(num5 + m_itemsOfOnePage, 0, num);
		if (num6 - num5 < m_itemsOfOnePage)
		{
			int num7 = m_itemsOfOnePage - (num6 - num5);
			num5 = Mathf.Clamp(num5 - num7, 0, num - 1);
			num6 = Mathf.Clamp(num6 + num7, 0, num);
		}
		List<CharacterListItemUIController> list = m_heroCtrlPool.GetList();
		m_filledIndexs.Clear();
		m_outViewCtrls.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			CharacterListItemUIController characterListItemUIController = list.get_Item(i);
			if (characterListItemUIController.IndexCtrl < num5 || characterListItemUIController.IndexCtrl >= num6)
			{
				m_outViewCtrls.Enqueue(characterListItemUIController);
			}
			else if (!m_filledIndexs.Contains(characterListItemUIController.IndexCtrl))
			{
				m_filledIndexs.Add(characterListItemUIController.IndexCtrl);
			}
		}
		if (m_filledIndexs.Count == m_itemsOfOnePage)
		{
			return;
		}
		m_isSwitching = true;
		if (m_outViewCtrls.Count + m_filledIndexs.Count != m_itemsOfOnePage)
		{
			Debug.LogError("!!!!  characterListDummy scroll data ERROR");
		}
		int count = m_unLockedHeroList.Count;
		for (int j = num5; j < num6; j++)
		{
			if (m_filledIndexs.Contains(j))
			{
				continue;
			}
			CharacterListItemUIController characterListItemUIController2 = m_outViewCtrls.Dequeue();
			Transform transform = characterListItemUIController2.transform;
			bool num8 = (transform.parent == m_listContent && j < count) || (transform.parent == m_noGetlistContent && j >= count);
			Transform transform2 = null;
			if (!num8)
			{
				if (j >= count)
				{
					transform2 = m_noGetlistContent.GetChild(j - count);
					transform.SetParent(m_noGetlistContent);
					transform2.SetParent(m_listContent);
				}
				else
				{
					transform2 = m_listContent.GetChild(j);
					transform.SetParent(m_listContent);
					transform2.SetParent(m_noGetlistContent);
				}
			}
			else
			{
				transform2 = ((j < count) ? m_listContent.GetChild(j) : m_noGetlistContent.GetChild(j - count));
			}
			transform2.SetSiblingIndex((characterListItemUIController2.IndexCtrl < count) ? characterListItemUIController2.IndexCtrl : (characterListItemUIController2.IndexCtrl - count));
			transform.SetSiblingIndex((j < count) ? j : (j - count));
			characterListItemUIController2.InitializeCharacter((j < count) ? m_unLockedHeroList.get_Item(j) : m_lockedHeroList.get_Item(j - count), j, m_curHeroIndex);
		}
		m_isSwitching = false;
	}

	private CharacterListItemUIController GetCharControllerByIdx(int _1)
	{
		List<CharacterListItemUIController> list = m_heroCtrlPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).IndexCtrl == _1)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}
}
