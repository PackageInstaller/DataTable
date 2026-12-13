using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerInfoChgHeadUIController : UIControllerBase
{
	private List<int> m_hasFrameInfo = new List<int>();

	private List<ConfigDataPetInfo> m_petInfos = new List<ConfigDataPetInfo>();

	private List<int> m_allHeadIds = new List<int>();

	private List<int> m_tmpHeadIds = new List<int>();

	private CharacterFiltrateSimpleUIController m_headFilterCtrl;

	private PlayerInfoHeadIconPanelType m_curPanelType = PlayerInfoHeadIconPanelType.HeadFrame;

	private PlayerInfoHeadIconPanelType m_lastHeadType = PlayerInfoHeadIconPanelType.HeadPortrait;

	private List<PlayerInfoHeadPortraitItemUIController> m_itemCtrlList = new List<PlayerInfoHeadPortraitItemUIController>();

	private List<PlayerInfoHeadFrameItemUIController> m_framesCtrlList = new List<PlayerInfoHeadFrameItemUIController>();

	public static bool m_showAll;

	private int m_curSelectedHeadPortraitItem;

	private int m_curSelectedHeadFrameItem;

	private List<PlayerInfoPetItemUIController> m_headPetItemList = new List<PlayerInfoPetItemUIController>();

	private int m_curPetItemCtrl;

	private List<ConfigDataNameplateInfo> m_nameplateInfos = new List<ConfigDataNameplateInfo>();

	private List<PlayerInfoNameplateUIController> m_nameplateItemList = new List<PlayerInfoNameplateUIController>();

	private int m_curSelectedNameplateItem;

	private bool m_isShow;

	private List<ConfigDataHeadFrameInfo> m_confShowList = new List<ConfigDataHeadFrameInfo>();

	private Dictionary<int, ConfigDataHeadFrameInfo> m_tmpShowConf = new Dictionary<int, ConfigDataHeadFrameInfo>();

	private HashSet<int> m_hasGroupId = new HashSet<int>();

	[AutoBind("./FrameAndHeadPanel/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./HeadPanel/XiangRuiImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_petImage;

	[AutoBind("./HeadPanel/XiangRuiImage/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_petQualityImage;

	[AutoBind("./HeadPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./HeadPanel/NameTextXiangRui", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTextXiangRui;

	[AutoBind("./HeadPanel/XiangRuiGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_petTitleText;

	[AutoBind("./HeadPanel/XiangRuiGroup/DestText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_petDestText;

	[AutoBind("./FrameAndHeadPanel/HeadListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_headListScrollView;

	[AutoBind("./FrameAndHeadPanel/HeadListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_headortraitItemPool;

	[AutoBind("./FrameAndHeadPanel/FrameListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_frameListScrollView;

	[AutoBind("./FrameAndHeadPanel/FrameListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_headFrameItemPool;

	[AutoBind("./FrameAndHeadPanel/XiangRuiScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_xiangRuiScrollView;

	[AutoBind("./FrameAndHeadPanel/XiangRuiScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_headPetItemPool;

	[AutoBind("./FrameAndHeadPanel/NameTagScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_nameTagScrollView;

	[AutoBind("./FrameAndHeadPanel/NameTagScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_nameTagPool;

	[AutoBind("./FrameAndHeadPanel/XiangRuiScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_xiangRuiContent;

	[AutoBind("./Prefab/XiangRUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_xiangUIPrefab;

	[AutoBind("./Prefab/HeadPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_headPrefabItem;

	[AutoBind("./Prefab/FrameItem", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_headFrameItem;

	[AutoBind("./Prefab/NameTagItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTagItem;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefab;

	[AutoBind("./FrameAndHeadPanel/BGImages/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headTypeBtnParent;

	[AutoBind("./FrameAndHeadPanel/BGImages/ButtonGroup/Button01", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headCharBtn;

	[AutoBind("./FrameAndHeadPanel/BGImages/ButtonGroup/Button01 (1)", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headCustomBtn;

	[AutoBind("./FrameAndHeadPanel/BGImages/ButtonGroup/Button01", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headCharStateCtrl;

	[AutoBind("./FrameAndHeadPanel/BGImages/ButtonGroup/Button01 (1)", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headCustomStateCtrl;

	[AutoBind("./FrameAndHeadPanel/BGImages/ButtonSelect", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headFilterBtn;

	[AutoBind("./FilterCommonPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFilterPanel;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/FrameToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_frameToggle;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/HeadToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_headToggle;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/XiangRuiToggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_petToggle;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/NameTagToggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_nameTagToggle;

	[AutoBind("./HeadPanel/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_previewHeadFrameTransform;

	[AutoBind("./HeadPanel/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./HeadPanel/CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charBgImage;

	[AutoBind("./HeadPanel/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./HeadPanel/GetPathGroup/DestText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fameDestText;

	[AutoBind("./HeadPanel/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./HeadPanel/SetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_setButton;

	[AutoBind("./FrameAndHeadPanel/BGImages/HeadToggleBG3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headToggleBG3;

	[AutoBind("./FrameAndHeadPanel/BGImages/HeadToggleBG4", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headToggleBG4;

	[AutoBind("./FrameAndHeadPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeButton;

	[AutoBind("./FrameAndHeadPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeButtonCtrl;

	[AutoBind("./FrameAndHeadPanel/BottomBuutonExchange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomBuutonExchange;

	[AutoBind("./FrameAndHeadPanel/TwoButtonsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_twoButtonsGroup;

	[AutoBind("./FrameAndHeadPanel/TwoButtonsGroup/ChangeButton_1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeButton_1;

	[AutoBind("./FrameAndHeadPanel/TwoButtonsGroup/ChangeButton_1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeButton_1Ctr;

	[AutoBind("./FrameAndHeadPanel/TwoButtonsGroup/ScoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_scoreButton;

	[AutoBind("./FrameAndHeadPanel/TwoButtonsGroup/ScoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreCtr;

	[AutoBind("./HeadPanel/BGImages/LimitedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_limitedGroup;

	[AutoBind("./FrameAndHeadPanel/ LimitTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_LimitTimeText;

	private bool IsCurHeadToggle
	{
		get
		{
			if (m_curPanelType != PlayerInfoHeadIconPanelType.HeadPortrait)
			{
				return m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortraitCustom;
			}
			return true;
		}
	}

	private int CurSelectedHeadPortraitItem
	{
		get
		{
			if (m_curSelectedHeadPortraitItem == 0)
			{
				return m_playerContext.GamePlayer._0024WiD();
			}
			return m_curSelectedHeadPortraitItem;
		}
		set
		{
			m_curSelectedHeadPortraitItem = value;
		}
	}

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int, int, PlayerInfoHeadIconPanelType> EventOnChangeHeadPortraitAndHeadFrame;

	public event Action<int> EventOnChangeBattleShow;

	public event Action<int> EventOnChangePet;

	public event Action EventOnChangeFrameFlag;

	public event Action<int> EventOnChangeNameplate;

	public event Action EventOnClose;

	public event Action EventOnClickCustomHeadPortrait;

	public void ShowChangeHeadIconPanel(PlayerInfoHeadIconPanelType _1 = PlayerInfoHeadIconPanelType.HeadPortrait, int _1 = 0)
	{
		ChangeHeadIconTogglePanel(_1, _1: true, _1);
		UpdateChangHeadIconPreview();
		if (!m_isShow)
		{
			m_panelState.SetToUIStateExtra("Show");
		}
		m_isShow = true;
	}

	public void UpdateChangeHeadIconPanel()
	{
		ChangeHeadIconTogglePanel(m_curPanelType, _1: false, 0, _1: false);
		UpdateChangHeadIconPreview();
	}

	public bool TryGetCurHeadSuitConfigId(out int _1)
	{
		_1 = 0;
		if (IsCurHeadToggle && PlayerInfoHeadSuitUIUtility.TryGetSuitByHeadPortrait(CurSelectedHeadPortraitItem, m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortraitCustom, out var _2))
		{
			_1 = _2.ID;
			return true;
		}
		if (m_curPanelType == PlayerInfoHeadIconPanelType.HeadFrame && PlayerInfoHeadSuitUIUtility.TryGetSuitByHeadFrame((m_curSelectedHeadFrameItem != 0) ? m_curSelectedHeadFrameItem : m_playerContext.GamePlayer._0024xiD(), out _2))
		{
			_1 = _2.ID;
			return true;
		}
		if (m_curPanelType == PlayerInfoHeadIconPanelType.Nameplate && PlayerInfoHeadSuitUIUtility.TryGetSuitByNameplate((m_curSelectedNameplateItem != 0) ? m_curSelectedNameplateItem : m_playerContext.GamePlayer._0024gyD().EquipTitleId, out _2))
		{
			_1 = _2.ID;
			return true;
		}
		return false;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.onClick.AddListener(OnChangeIconPanelCloseButtonClick);
		m_changeButton.onClick.AddListener(OnConfirmChangeIconButtonClick);
		m_changeButton_1.onClick.AddListener(OnConfirmChangeIconButtonClick);
		m_frameToggle.onClick.AddListener(OnHeadFrameValueChanged);
		m_headToggle.onClick.AddListener(OnHeadPortraitValueChanged);
		m_petToggle.onClick.AddListener(OnPetValueTChange);
		m_nameTagToggle.onClick.AddListener(OnNameplateValueChanged);
		m_scoreButton.onClick.AddListener(OnHideScore);
		m_headCharBtn.onClick.AddListener(() =>
		{
			ChangeHeadIconTogglePanel(PlayerInfoHeadIconPanelType.HeadPortrait, _1: true);
			UpdateHeadFrameAndPortPreview();
		});
		m_headCustomBtn.onClick.AddListener(() =>
		{
			if (EventOnClickCustomHeadPortrait != null)
			{
				EventOnClickCustomHeadPortrait();
			}
			ChangeHeadIconTogglePanel(PlayerInfoHeadIconPanelType.HeadPortraitCustom, _1: true);
			UpdateHeadFrameAndPortPreview();
		});
		m_headFilterBtn.onClick.AddListener(() =>
		{
			m_headFilterCtrl.PlayUIState(_1: true);
		});
		m_prefab.SetActiveSafely(_1: false);
		m_headToggleBG3.SetActiveSafely(_1: true);
		m_petToggle.SetActiveSafely(_1: true);
		m_petQualityImage.SetActiveSafely(_1: false);
		m_headToggleBG4.SetActiveSafely(_1: true);
		m_setButton.SetActiveSafely(_1: false);
		int  = 0;
		bool flag = GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_TiandiJourneyTitle, out );
		m_nameTagToggle.SetActiveSafely(flag);
		m_headFilterCtrl = GameObjectUtility.AddControllerToGameObject<CharacterFiltrateSimpleUIController>(m_headFilterPanel);
		m_headFilterCtrl.SetPanelInfo(null, typeof(Rarity), typeof(ActorGender));
		m_headFilterCtrl.EventOnSelectChange += () =>
		{
			UpdateHeadList(_1: true);
		};
		InitLoopScrollViewRect();
	}

	private void InitLoopScrollViewRect()
	{
		PoolInfo poolInfoByName = m_headortraitItemPool.GetPoolInfoByName("BagItem");
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_headPrefabItem.gameObject);
		GameObjectUtility.AddControllerToGameObject<PlayerInfoHeadPortraitItemUIController>(m_headPrefabItem.gameObject);
		poolInfoByName.prefab = m_headPrefabItem.gameObject;
		m_headortraitItemPool.EventOnPoolObjectCreated += OnHeadortraitPoolObjectCreated;
		m_headortraitItemPool.CreatePools();
		m_headPrefabItem.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_headFrameItem.gameObject);
		GameObjectUtility.AddControllerToGameObject<PlayerInfoHeadFrameItemUIController>(m_headFrameItem.gameObject);
		m_headFrameItemPool.GetPoolInfoByName("BagItem").prefab = m_headFrameItem.gameObject;
		m_headFrameItemPool.EventOnPoolObjectCreated += OnHeadFrameCreate;
		m_headFrameItemPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_xiangUIPrefab.gameObject);
		GameObjectUtility.AddControllerToGameObject<PlayerInfoPetItemUIController>(m_xiangUIPrefab.gameObject);
		m_headPetItemPool.GetPoolInfoByName("BagItem").prefab = m_xiangUIPrefab.gameObject;
		m_headPetItemPool.EventOnPoolObjectCreated += OnPetObjectCreated;
		m_headPetItemPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_nameTagItem.gameObject);
		GameObjectUtility.AddControllerToGameObject<PlayerInfoNameplateUIController>(m_nameTagItem.gameObject);
		m_nameTagPool.GetPoolInfoByName("NameTagItem").prefab = m_nameTagItem.gameObject;
		m_nameTagPool.EventOnPoolObjectCreated += OnNameplatePoolObjectCreate;
		m_nameTagPool.CreatePools();
	}

	private void ChangeHeadIconTogglePanel(PlayerInfoHeadIconPanelType _1, bool _1 = false, int _1 = 0, bool _1 = true)
	{
		m_curPanelType = _1;
		m_headTypeBtnParent.SetActiveSafely(IsCurHeadToggle);
		m_headFilterBtn.SetActiveSafely(m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortrait);
		if (IsCurHeadToggle)
		{
			m_lastHeadType = m_curPanelType;
			PlayerInfoUtility.GetUnlockCustomHeadIds(ref m_tmpHeadIds);
			m_headTypeBtnParent.SetActiveSafely(m_tmpHeadIds.Count > 0);
			if (m_tmpHeadIds.Count > 0)
			{
				m_headCharStateCtrl.SetToUIStateExtra((m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortrait) ? "Select" : "UnSelect");
				m_headCustomStateCtrl.SetToUIStateExtra((m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortraitCustom) ? "Select" : "UnSelect");
			}
			m_panelStateCtrl.SetToUIStateExtra("Head", true);
			UpdateHeadList(_1, _1);
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.HeadFrame)
		{
			if (_1 != 0)
			{
				m_curSelectedHeadFrameItem = _1;
			}
			m_panelStateCtrl.SetToUIStateExtra("Frame", true);
			UpdateFrameList(_1, _1);
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.Pet)
		{
			UpdatePetList(_1);
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.Nameplate)
		{
			UpdateNameplateList(_1);
		}
	}

	private void UpdateHeadList(bool _1 = false, bool _1 = true)
	{
		if (_1)
		{
			IEnumerable<IStaticActor> enumerable = m_playerContext.GamePlayer._0024QmD();
			m_allHeadIds.Clear();
			if (m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortrait)
			{
				m_tmpHeadIds.Clear();
				foreach (IStaticActor item in enumerable)
				{
					m_tmpHeadIds.Add(item._0024MIC());
				}
				m_headFilterCtrl.GetFilterResult(m_tmpHeadIds, m_allHeadIds);
			}
			else
			{
				PlayerInfoUtility.GetUnlockCustomHeadIds(ref m_tmpHeadIds);
				m_allHeadIds.AddRange(m_tmpHeadIds);
			}
			m_allHeadIds.Sort(HeroListItemCompare);
			if (!m_allHeadIds.Contains(CurSelectedHeadPortraitItem) && m_allHeadIds.Count > 0)
			{
				CurSelectedHeadPortraitItem = m_allHeadIds.get_Item(0);
			}
		}
		m_headListScrollView.totalCount = m_allHeadIds.Count;
		Vector2 normalizedPosition = m_headListScrollView.normalizedPosition;
		m_headListScrollView.RefillCells((!_1) ? (m_headListScrollView.StartItemIndex + 3) : 0);
		if (!_1)
		{
			m_headListScrollView.normalizedPosition = normalizedPosition;
		}
	}

	private string GetHeadIconName(int _1)
	{
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		bool flag = configDataCustomizedHeadInfo == null;
		ConfigDataCharacterInfo configDataCharacterInfo = (flag ? ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) : null);
		string text;
		if (flag && configDataCharacterInfo != null)
		{
			text = configDataCharacterInfo.NameStrKey;
		}
		else
		{
			text = ((configDataCustomizedHeadInfo != null) ? configDataCustomizedHeadInfo.NameStrKey : string.Empty);
		}
		return ConfigDataUtils._0024MGb(text);
	}

	private void OnHeadortraitPoolObjectCreated(string _1, GameObject _1)
	{
		PlayerInfoHeadPortraitItemUIController playerInfoHeadPortraitItemUIController = GameObjectUtility.AddControllerToGameObject<PlayerInfoHeadPortraitItemUIController>(_1);
		playerInfoHeadPortraitItemUIController.Init();
		playerInfoHeadPortraitItemUIController.RegisterItemClickEvent(OnHeadortraitClick);
		playerInfoHeadPortraitItemUIController.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(playerInfoHeadPortraitItemUIController);
	}

	private void OnHeadortraitClick(UIControllerBase _1)
	{
		PlayerInfoHeadPortraitItemUIController playerInfoHeadPortraitItemUIController = _1 as PlayerInfoHeadPortraitItemUIController;
		if (playerInfoHeadPortraitItemUIController == null)
		{
			return;
		}
		foreach (PlayerInfoHeadPortraitItemUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.SetSelect(_1: false);
		}
		playerInfoHeadPortraitItemUIController.SetSelect(_1: true);
		CurSelectedHeadPortraitItem = playerInfoHeadPortraitItemUIController.m_headPortraitId;
		UpdateChangHeadIconPreview();
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		PlayerInfoHeadPortraitItemUIController playerInfoHeadPortraitItemUIController = _1 as PlayerInfoHeadPortraitItemUIController;
		if (playerInfoHeadPortraitItemUIController == null)
		{
			return;
		}
		int itemIndex = playerInfoHeadPortraitItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_allHeadIds.Count)
		{
			if (!m_itemCtrlList.Contains(playerInfoHeadPortraitItemUIController))
			{
				m_itemCtrlList.Add(playerInfoHeadPortraitItemUIController);
			}
			int num = m_allHeadIds.get_Item(itemIndex);
			bool flag = num == CurSelectedHeadPortraitItem;
			playerInfoHeadPortraitItemUIController.UpdateItemInfo(num, GetHeadIconName(num), flag);
		}
		else
		{
			playerInfoHeadPortraitItemUIController.SetActiveSafely(_1: false);
		}
	}

	private void UpdateFrameList(bool _1 = false, int _1 = 0)
	{
		m_confShowList.Clear();
		m_hasGroupId.Clear();
		m_tmpShowConf.Clear();
		Dictionary<int, ConfigDataHeadFrameInfo> allConfigDataHeadFrameInfo = ConfigDataLoader.Instance.GetAllConfigDataHeadFrameInfo();
		m_hasFrameInfo = GameStaticVar.gamePlayer._0024cJD().ToList();
		foreach (KeyValuePair<int, ConfigDataHeadFrameInfo> item in allConfigDataHeadFrameInfo)
		{
			if (!item.Value.IsHide)
			{
				if (item.Value.GroupId == 0)
				{
					m_confShowList.Add(item.Value);
				}
				else if (m_hasFrameInfo.Contains(item.Value.ID))
				{
					m_confShowList.Add(item.Value);
					m_hasGroupId.Add(item.Value.GroupId);
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataHeadFrameInfo> item2 in allConfigDataHeadFrameInfo)
		{
			if (!item2.Value.IsHide && item2.Value.GroupId != 0 && !m_hasGroupId.Contains(item2.Value.GroupId) && !m_tmpShowConf.ContainsKey(item2.Value.GroupId))
			{
				ConfigDataHeadFrameGroup configDataHeadFrameGroup = ConfigDataLoader.Instance.GetConfigDataHeadFrameGroup(item2.Value.GroupId);
				if (configDataHeadFrameGroup != null && configDataHeadFrameGroup.UnLockShowId != 0)
				{
					ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(configDataHeadFrameGroup.UnLockShowId);
					m_tmpShowConf.Add(item2.Value.GroupId, configDataHeadFrameInfo);
				}
			}
		}
		m_confShowList.AddRange(m_tmpShowConf.Values.ToList());
		m_confShowList.Sort(FrameListItemCompare);
		m_frameListScrollView.totalCount = m_confShowList.Count;
		Vector2 normalizedPosition = m_frameListScrollView.normalizedPosition;
		if (_1 == 0)
		{
			m_frameListScrollView.RefillCells((!_1) ? m_frameListScrollView.StartItemIndex : 0, _1);
			if (!_1)
			{
				m_frameListScrollView.normalizedPosition = normalizedPosition;
			}
		}
		else
		{
			int num = m_confShowList.FindIndex((ConfigDataHeadFrameInfo configDataHeadFrameInfo2) => configDataHeadFrameInfo2.ID == _1);
			num = num / 3 * 3;
			num = Math.Max(0, num);
			m_frameListScrollView.RefillCells(num, _1: false);
		}
		Debug.LogError("chooseID  is " + _1);
		m_headFrameItem.SetActiveSafely(_1: false);
	}

	private int FrameListItemCompare(ConfigDataHeadFrameInfo _1, ConfigDataHeadFrameInfo _1)
	{
		int num = (m_hasFrameInfo.Contains(_1.ID) ? 1 : 0);
		int num2 = (m_hasFrameInfo.Contains(_1.ID) ? 1 : 0);
		int num3 = _1.SortID - _1.SortID;
		int result = _1.ID - _1.ID;
		int num4 = num - num2;
		if (num4 != 0)
		{
			return num4;
		}
		if (num3 != 0)
		{
			return num3;
		}
		return result;
	}

	private void OnHeadFrameCreate(string _1, GameObject _1)
	{
		PlayerInfoHeadFrameItemUIController component = _1.gameObject.GetComponent<PlayerInfoHeadFrameItemUIController>();
		component.Init();
		component.RegisterItemClickEvent(OnFrameItemClick);
		component.RegisterItemNeedFillEvent(OnFrameItemNeedFill);
		m_framesCtrlList.Add(component);
	}

	private void OnFrameItemNeedFill(UIControllerBase _1)
	{
		int num = ((m_curSelectedHeadFrameItem != 0) ? m_curSelectedHeadFrameItem : m_playerContext.GamePlayer._0024xiD());
		PlayerInfoHeadFrameItemUIController playerInfoHeadFrameItemUIController = _1 as PlayerInfoHeadFrameItemUIController;
		if (playerInfoHeadFrameItemUIController == null)
		{
			return;
		}
		int itemIndex = playerInfoHeadFrameItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_confShowList.Count)
		{
			if (!m_framesCtrlList.Contains(playerInfoHeadFrameItemUIController))
			{
				m_framesCtrlList.Add(playerInfoHeadFrameItemUIController);
			}
			int iD = m_confShowList.get_Item(itemIndex).ID;
			bool flag = iD == num;
			playerInfoHeadFrameItemUIController.UpdateItemInfo(iD, m_playerContext.GamePlayer._0024cJD().Contains(iD), flag);
		}
		else
		{
			playerInfoHeadFrameItemUIController.SetActiveSafely(_1: false);
		}
	}

	private void OnFrameItemClick(UIControllerBase _1)
	{
		PlayerInfoHeadFrameItemUIController playerInfoHeadFrameItemUIController = _1 as PlayerInfoHeadFrameItemUIController;
		if (playerInfoHeadFrameItemUIController == null || playerInfoHeadFrameItemUIController.HeadFrameId == m_curSelectedHeadFrameItem)
		{
			return;
		}
		m_curSelectedHeadFrameItem = playerInfoHeadFrameItemUIController.HeadFrameId;
		foreach (PlayerInfoHeadFrameItemUIController framesCtrl in m_framesCtrlList)
		{
			framesCtrl.SetSelect(_1: false);
		}
		UpdateChangHeadIconPreview();
		playerInfoHeadFrameItemUIController.SetSelect(_1: true);
	}

	private void UpdatePetList(bool _1 = false)
	{
		Dictionary<int, ConfigDataPetInfo> allConfigDataPetInfo = ConfigDataLoader.Instance.GetAllConfigDataPetInfo();
		m_petInfos.Clear();
		foreach (KeyValuePair<int, ConfigDataPetInfo> item in allConfigDataPetInfo)
		{
			if (CheckPetIdCanShow(item.Value))
			{
				m_petInfos.Add(item.Value);
			}
		}
		m_xiangRuiScrollView.totalCount = m_petInfos.Count;
		Vector2 normalizedPosition = m_xiangRuiScrollView.normalizedPosition;
		m_xiangRuiScrollView.RefillCells((!_1) ? m_xiangRuiScrollView.StartItemIndex : 0);
		if (!_1)
		{
			m_xiangRuiScrollView.normalizedPosition = normalizedPosition;
		}
	}

	private void OnPetObjectCreated(string _1, GameObject _1)
	{
		PlayerInfoPetItemUIController component = _1.gameObject.GetComponent<PlayerInfoPetItemUIController>();
		component.Init();
		component.RegisterItemClickEvent(OnPetItemClick);
		component.RegisterItemNeedFillEvent(OnPetItemNeedFill);
		m_headPetItemList.Add(component);
	}

	private void OnPetItemClick(UIControllerBase _1)
	{
		PlayerInfoPetItemUIController playerInfoPetItemUIController = _1 as PlayerInfoPetItemUIController;
		if (playerInfoPetItemUIController == null || playerInfoPetItemUIController.PetId == m_curPetItemCtrl)
		{
			return;
		}
		m_curPetItemCtrl = playerInfoPetItemUIController.PetId;
		foreach (PlayerInfoPetItemUIController headPetItem in m_headPetItemList)
		{
			headPetItem.SetSelect(_1: false);
		}
		playerInfoPetItemUIController.SetSelect(_1: true);
		UpdateChangHeadIconPreview();
	}

	private void OnPetItemNeedFill(UIControllerBase _1)
	{
		IEnumerable<int> source = m_playerContext.GamePlayer._0024dJD();
		int num = ((m_curPetItemCtrl != 0) ? m_curPetItemCtrl : m_playerContext.GamePlayer._0024JID());
		PlayerInfoPetItemUIController playerInfoPetItemUIController = _1 as PlayerInfoPetItemUIController;
		if (playerInfoPetItemUIController == null)
		{
			return;
		}
		int itemIndex = playerInfoPetItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_petInfos.Count)
		{
			if (!m_headPetItemList.Contains(playerInfoPetItemUIController))
			{
				m_headPetItemList.Add(playerInfoPetItemUIController);
			}
			ConfigDataPetInfo configDataPetInfo = m_petInfos.get_Item(itemIndex);
			bool flag = configDataPetInfo.ID == num;
			if (flag)
			{
				m_curPetItemCtrl = playerInfoPetItemUIController.PetId;
			}
			playerInfoPetItemUIController.UpdateItemInfo(configDataPetInfo, source.Contains(configDataPetInfo.ID), flag);
		}
		else
		{
			playerInfoPetItemUIController.SetActiveSafely(_1: false);
		}
	}

	private bool CheckPetIdCanShow(ConfigDataPetInfo _1)
	{
		IEnumerable<int> enumerable = m_playerContext.GamePlayer._0024dJD();
		if (_1.IsHide)
		{
			return false;
		}
		if (_1.Platform.Count == 0 || _1.Platform.Contains(Singleton<SDKProxy>.Instance.GetChannelID()))
		{
			if (IsSpecialPet(_1))
			{
				if (enumerable != null && enumerable.Contains(_1.ID))
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool IsSpecialPet(ConfigDataPetInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		string text = ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_SpiecalPetIDlist);
		string[] array = text.Split(new string[1] { "/" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			Debug.LogError($"PlayerInfoChgHeadUIController.HasSpecialPet  {text}");
			return false;
		}
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.Parse(array2[i]) == _1.ID)
			{
				return true;
			}
		}
		return false;
	}

	private int HeroListItemCompare(int _1, int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		int num = gamePlayer._0024WiD();
		bool flag = num == _1;
		bool flag2 = num == _1;
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(gamePlayer._0024wiD(), gamePlayer._0024XiD());
		bool flag3 = characterShowInfoByHeadIcon != null && characterShowInfoByHeadIcon.OwnerCharId == _1;
		bool flag4 = characterShowInfoByHeadIcon != null && characterShowInfoByHeadIcon.OwnerCharId == _1;
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		bool flag5 = PlayerInfoUtility.IsHeadPortratNew(_1);
		bool flag6 = PlayerInfoUtility.IsHeadPortratNew(_1);
		if (flag5 != flag6)
		{
			if (!flag5)
			{
				return 1;
			}
			return -1;
		}
		IStaticActor staticActor = gamePlayer._0024qmD(_1);
		IStaticActor staticActor2 = gamePlayer._0024qmD(_1);
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo2 = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		Rarity rarity = staticActor?._0024EFC() ?? configDataCustomizedHeadInfo?.Rarity ?? Rarity.Rarity_N;
		Rarity rarity2 = staticActor2?._0024EFC() ?? configDataCustomizedHeadInfo2?.Rarity ?? Rarity.Rarity_N;
		if (rarity != rarity2)
		{
			return rarity2 - rarity;
		}
		return _1 - _1;
	}

	private void UpdateNameplateList(bool _1 = false)
	{
		Dictionary<int, ConfigDataNameplateInfo> allConfigDataNameplateInfo = ConfigDataLoader.Instance.GetAllConfigDataNameplateInfo();
		m_nameplateInfos.Clear();
		IList<int> unlocked = GameStaticVar.gamePlayer._0024qjD();
		foreach (KeyValuePair<int, ConfigDataNameplateInfo> item in allConfigDataNameplateInfo)
		{
			if (!item.Value.IsHide)
			{
				m_nameplateInfos.Add(item.Value);
			}
		}
		m_nameplateInfos.Sort((ConfigDataNameplateInfo configDataNameplateInfo, ConfigDataNameplateInfo configDataNameplateInfo2) =>
		{
			if (unlocked.Contains(configDataNameplateInfo.ID) == unlocked.Contains(configDataNameplateInfo2.ID))
			{
				return configDataNameplateInfo.SortID - configDataNameplateInfo2.SortID;
			}
			return (!unlocked.Contains(configDataNameplateInfo.ID)) ? 1 : (-1);
		});
		if (m_curSelectedNameplateItem == 0)
		{
			m_curSelectedNameplateItem = m_playerContext.GamePlayer._0024gyD().EquipTitleId;
		}
		m_nameTagScrollView.totalCount = m_nameplateInfos.Count;
		Vector2 normalizedPosition = m_nameTagScrollView.normalizedPosition;
		m_nameTagScrollView.RefillCells((!_1) ? m_nameTagScrollView.StartItemIndex : 0);
		if (!_1)
		{
			m_nameTagScrollView.normalizedPosition = normalizedPosition;
		}
	}

	private void OnNameplatePoolObjectCreate(string _1, GameObject _1)
	{
		PlayerInfoNameplateUIController component = _1.gameObject.GetComponent<PlayerInfoNameplateUIController>();
		component.Init();
		component.RegisterItemClickEvent(OnNameplateClicked);
		component.RegisterItemNeedFillEvent(OnNameplateNeedFill);
		m_nameplateItemList.Add(component);
	}

	private void OnNameplateClicked(UIControllerBase _1)
	{
		PlayerInfoNameplateUIController playerInfoNameplateUIController = _1 as PlayerInfoNameplateUIController;
		if (playerInfoNameplateUIController == null || playerInfoNameplateUIController.NameplateId == m_curSelectedNameplateItem)
		{
			return;
		}
		m_curSelectedNameplateItem = playerInfoNameplateUIController.NameplateId;
		foreach (PlayerInfoNameplateUIController nameplateItem in m_nameplateItemList)
		{
			nameplateItem.SetSelect(_1: false);
		}
		playerInfoNameplateUIController.SetSelect(_1: true);
		UpdateChangHeadIconPreview();
	}

	private void OnNameplateNeedFill(UIControllerBase _1)
	{
		IList<int> list = m_playerContext.GamePlayer._0024qjD();
		HashSet<int> hashSet = m_playerContext.GamePlayer._0024ujD();
		PlayerInfoNameplateUIController playerInfoNameplateUIController = _1 as PlayerInfoNameplateUIController;
		if (playerInfoNameplateUIController == null)
		{
			return;
		}
		int itemIndex = playerInfoNameplateUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_nameplateInfos.Count)
		{
			if (!m_nameplateItemList.Contains(playerInfoNameplateUIController))
			{
				m_nameplateItemList.Add(playerInfoNameplateUIController);
			}
			ConfigDataNameplateInfo configDataNameplateInfo = m_nameplateInfos.get_Item(itemIndex);
			bool flag = configDataNameplateInfo.ID == m_curSelectedNameplateItem;
			bool flag2 = list.Contains(configDataNameplateInfo.ID);
			flag2 = !hashSet.Contains(configDataNameplateInfo.ID) & flag2;
			playerInfoNameplateUIController.UpdateItemInfo(configDataNameplateInfo, flag2, flag);
		}
		else
		{
			playerInfoNameplateUIController.SetActiveSafely(_1: false);
		}
	}

	private void UpdateChangHeadIconPreview()
	{
		UpdateHeadRightBottomButtons();
		if (IsCurHeadToggle || m_curPanelType == PlayerInfoHeadIconPanelType.HeadFrame)
		{
			UpdateHeadFrameAndPortPreview();
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.Pet)
		{
			UpdateUpdatePetPreview();
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.Nameplate)
		{
			UpdateNameplateIconPreview();
		}
		RefreshHeadSuitButton();
	}

	private void SetToggleState(GameObject _1, bool _1)
	{
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
		}
	}

	private void UpdateHeadFrameAndPortPreview()
	{
		SetToggleState(m_petToggle.gameObject, _1: false);
		SetToggleState(m_headToggle.gameObject, IsCurHeadToggle);
		SetToggleState(m_frameToggle.gameObject, m_curPanelType == PlayerInfoHeadIconPanelType.HeadFrame);
		SetToggleState(m_nameTagToggle.gameObject, m_curPanelType == PlayerInfoHeadIconPanelType.Nameplate);
		m_limitedGroup.SetActiveSafely(_1: false);
		m_nameText.text = "";
		string text = "";
		int num = 0;
		m_changeButton.SetActiveSafely(_1: false);
		m_twoButtonsGroup.SetActiveSafely(_1: false);
		m_LimitTimeText.SetActiveSafely(_1: false);
		IEnumerable<int> source = m_playerContext.GamePlayer._0024cJD();
		num = CurSelectedHeadPortraitItem;
		text = GetHeadIconName(num);
		UIUtility.SetSmallHeadIcon(m_charImage, m_charBgImage, num);
		m_charBgImage.SetActiveSafely(_1: true);
		string text2 = "";
		string text3 = "";
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = null;
		if (m_curSelectedHeadFrameItem != 0)
		{
			UIUtility.SetSelfPlayerHeadFrame(m_previewHeadFrameTransform, m_curSelectedHeadFrameItem);
			configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(m_curSelectedHeadFrameItem);
			text2 = ConfigDataUtils._0024MGb(configDataHeadFrameInfo.NameStrKey);
			text3 = ConfigDataUtils._0024MGb(configDataHeadFrameInfo.DescStrKey);
			m_bottomBuutonExchange.SetToUIStateExtra((configDataHeadFrameInfo.PeakArenaSeasonId != 0) ? "TwoButtons" : "OneButton");
			bool flag = source.Contains(m_curSelectedHeadFrameItem);
			m_changeButton_1.SetActiveSafely(flag);
			m_changeButton_1Ctr.SetToUIStateExtra("Change");
			m_changeButton.SetActiveSafely((configDataHeadFrameInfo.PeakArenaSeasonId == 0) & flag);
			m_scoreButton.SetActiveSafely(flag);
			bool flag2 = GameStaticVar.gamePlayer._0024KjD(PeakArenaFlag.HeadIcon);
			if (flag)
			{
				m_scoreCtr.SetToUIStateExtra(flag2 ? "Show" : "Hide");
			}
		}
		else
		{
			int num2 = ((m_playerContext.GamePlayer._0024xiD() == 0) ? 1 : m_playerContext.GamePlayer._0024xiD());
			UIUtility.SetSelfPlayerHeadFrame(m_previewHeadFrameTransform, num2);
			configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(num2);
			if (configDataHeadFrameInfo != null)
			{
				text2 = ConfigDataUtils._0024MGb(configDataHeadFrameInfo.NameStrKey);
				text3 = ConfigDataUtils._0024MGb(configDataHeadFrameInfo.DescStrKey);
			}
		}
		if (IsCurHeadToggle)
		{
			m_nameText.text = text;
			UpdateHeadRightBottomButtons();
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.HeadFrame)
		{
			m_nameText.text = text2;
			m_fameDestText.text = text3;
		}
	}

	private void UpdateHeadRightBottomButtons()
	{
		bool flag = m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortrait;
		m_twoButtonsGroup.SetActiveSafely(flag);
		m_bottomBuutonExchange.SetToUIStateExtra(flag ? "TwoButtons" : "OneButton");
		if (flag)
		{
			m_changeButton_1Ctr.SetToUIStateExtra("War");
			m_scoreCtr.SetToUIStateExtra("Head");
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.HeadPortraitCustom)
		{
			m_changeButtonCtrl.SetToUIStateExtra("War", true);
		}
		else
		{
			m_changeButtonCtrl.SetToUIStateExtra("Change", true);
			m_changeButton.SetActiveSafely(_1: false);
		}
	}

	private void UpdateUpdatePetPreview()
	{
		SetToggleState(m_petToggle.gameObject, _1: true);
		SetToggleState(m_headToggle.gameObject, _1: false);
		SetToggleState(m_frameToggle.gameObject, _1: false);
		SetToggleState(m_nameTagToggle.gameObject, _1: false);
		m_panelStateCtrl.SetToUIStateExtra("XiangRui");
		IEnumerable<int> source = m_playerContext.GamePlayer._0024dJD();
		m_petQualityImage.SetActiveSafely(_1: false);
		m_charBgImage.SetActiveSafely(_1: false);
		m_limitedGroup.SetActiveSafely(_1: false);
		m_LimitTimeText.SetActiveSafely(_1: false);
		m_petTitleText.text = "";
		m_petDestText.text = "";
		if (m_curPetItemCtrl == 0)
		{
			m_curPetItemCtrl = m_playerContext.GamePlayer._0024JID();
		}
		if (m_curPetItemCtrl != 0)
		{
			int curPetItemCtrl = m_curPetItemCtrl;
			ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(curPetItemCtrl);
			if (configDataPetInfo == null)
			{
				Debug.LogError("in UpdateUpdatePetPreview, get conf error !");
				return;
			}
			m_petImage.sprite = AssetUtility.GetSprite(configDataPetInfo.Image);
			m_nameTextXiangRui.text = ConfigDataUtils._0024MGb(configDataPetInfo.NameStrKey);
			m_petDestText.text = ConfigDataUtils._0024MGb(configDataPetInfo.DescStrKey);
			bool flag = source.Contains(curPetItemCtrl);
			m_changeButton.SetActiveSafely(flag);
		}
	}

	private void UpdateNameplateIconPreview()
	{
		SetToggleState(m_petToggle.gameObject, _1: false);
		SetToggleState(m_headToggle.gameObject, _1: false);
		SetToggleState(m_frameToggle.gameObject, _1: false);
		SetToggleState(m_nameTagToggle.gameObject, _1: true);
		m_charBgImage.SetActiveSafely(_1: false);
		m_limitedGroup.SetActiveSafely(_1: false);
		m_nameText.text = "";
		m_fameDestText.text = "";
		m_panelStateCtrl.SetToUIStateExtra("NameTag");
		m_LimitTimeText.SetActiveSafely(_1: false);
		IList<int> list = m_playerContext.GamePlayer._0024qjD();
		int equipTitleId = m_playerContext.GamePlayer._0024gyD().EquipTitleId;
		if (m_curSelectedNameplateItem != 0 && ConfigDataLoader.Instance.GetConfigDataNameplateInfo(m_curSelectedNameplateItem) != null)
		{
			ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(m_curSelectedNameplateItem);
			m_nameText.text = ConfigDataUtils._0024MGb(configDataNameplateInfo.NameStrKey);
			m_fameDestText.text = ConfigDataUtils._0024MGb(configDataNameplateInfo.DescStrKey);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, configDataNameplateInfo.ID);
			m_changeButton.SetActiveSafely(list.Contains(configDataNameplateInfo.ID) && m_curSelectedNameplateItem != equipTitleId);
			DateTime  = DateTime.MinValue;
			DateTime _2 = DateTime.MinValue;
			bool flag = PlayerInfoUtility.IsNameplateInfoTimeLimit(configDataNameplateInfo.ID, ref , ref _2);
			m_limitedGroup.SetActiveSafely(flag);
			if (flag)
			{
				m_LimitTimeText.SetActiveSafely(_1: true);
				string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PlayerCardNameTip1);
				m_LimitTimeText.text = string.Format(format, .Month, .Day, .Hour, .Minute, _2.Month, _2.Day, _2.Hour, _2.Minute);
			}
		}
	}

	private void RefreshHeadSuitButton()
	{
		m_setButton.SetActiveSafely(TryGetCurHeadSuitConfigId(out var _));
	}

	private void CleanChache()
	{
		CurSelectedHeadPortraitItem = 0;
		m_curSelectedHeadFrameItem = 0;
		m_curPetItemCtrl = 0;
		m_curSelectedNameplateItem = 0;
		m_frameListScrollView.normalizedPosition = Vector2.one;
		m_headListScrollView.normalizedPosition = Vector2.one;
		m_xiangRuiScrollView.normalizedPosition = Vector2.one;
		m_nameTagScrollView.normalizedPosition = Vector2.one;
	}

	private void OnChangeIconPanelCloseButtonClick()
	{
		m_panelState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (EventOnClose != null)
			{
				EventOnClose();
				CleanChache();
			}
			m_isShow = false;
		});
	}

	private void OnConfirmChangeIconButtonClick()
	{
		if (m_curPanelType == PlayerInfoHeadIconPanelType.Pet)
		{
			ChangePet();
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.HeadFrame || IsCurHeadToggle)
		{
			ChangeHeadFrameAndPortrait();
		}
		else if (m_curPanelType == PlayerInfoHeadIconPanelType.Nameplate)
		{
			ChangeNameplate();
		}
	}

	private void ChangeHeadFrameAndPortrait()
	{
		int curSelectedHeadPortraitItem = CurSelectedHeadPortraitItem;
		int num = ((m_curSelectedHeadFrameItem != 0) ? m_curSelectedHeadFrameItem : m_playerContext.GamePlayer._0024xiD());
		if (!m_playerContext.GamePlayer._0024cJD().Contains(num))
		{
			ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(num);
			if (configDataHeadFrameInfo != null && !string.IsNullOrEmpty(ConfigDataUtils._0024MGb(configDataHeadFrameInfo.SourceStrKey)))
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024MGb(configDataHeadFrameInfo.SourceStrKey));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(-13);
			}
		}
		else if (EventOnChangeHeadPortraitAndHeadFrame != null)
		{
			EventOnChangeHeadPortraitAndHeadFrame(curSelectedHeadPortraitItem, num, m_curPanelType);
		}
	}

	private void ChangePet()
	{
		int num = ((m_curPetItemCtrl != 0) ? m_curPetItemCtrl : m_playerContext.GamePlayer._0024JID());
		if (!m_playerContext.GamePlayer._0024dJD().Contains(num))
		{
			ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(num);
			if (configDataPetInfo != null && !string.IsNullOrEmpty(ConfigDataUtils._0024MGb(configDataPetInfo.DescStrKey)))
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024MGb(configDataPetInfo.DescStrKey));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(-28);
			}
		}
		else if (EventOnChangePet != null)
		{
			EventOnChangePet(num);
		}
	}

	private void ChangeNameplate()
	{
		int num = ((m_curSelectedNameplateItem != 0) ? m_curSelectedNameplateItem : m_playerContext.GamePlayer._0024gyD().EquipTitleId);
		m_playerContext.GamePlayer._0024qjD();
		int  = 0;
		if (m_playerContext.GamePlayer._0024hHD(num, out ))
		{
			if (EventOnChangeNameplate != null)
			{
				EventOnChangeNameplate(num);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo();
		}
	}

	private void OnHeadFrameValueChanged()
	{
		CheckHeadFrameValid();
		ChangeHeadIconTogglePanel(PlayerInfoHeadIconPanelType.HeadFrame);
		UpdateChangHeadIconPreview();
	}

	private void OnHeadPortraitValueChanged()
	{
		CheckHeadFrameValid();
		ChangeHeadIconTogglePanel(m_lastHeadType);
		UpdateChangHeadIconPreview();
	}

	private void OnPetValueTChange()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Pet))
		{
			CheckHeadFrameValid();
			ChangeHeadIconTogglePanel(PlayerInfoHeadIconPanelType.Pet);
			UpdateChangHeadIconPreview();
		}
	}

	private void OnNameplateValueChanged()
	{
		CheckHeadFrameValid();
		ChangeHeadIconTogglePanel(PlayerInfoHeadIconPanelType.Nameplate);
		UpdateChangHeadIconPreview();
	}

	private void OnHideScore()
	{
		if (IsCurHeadToggle)
		{
			int curSelectedHeadPortraitItem = CurSelectedHeadPortraitItem;
			if (EventOnChangeBattleShow != null)
			{
				EventOnChangeBattleShow(curSelectedHeadPortraitItem);
			}
		}
		else if (EventOnChangeFrameFlag != null)
		{
			EventOnChangeFrameFlag();
		}
	}

	private void CheckHeadFrameValid()
	{
		m_curSelectedHeadFrameItem = 0;
		CurSelectedHeadPortraitItem = 0;
		m_curPetItemCtrl = 0;
		m_curSelectedNameplateItem = 0;
	}
}
