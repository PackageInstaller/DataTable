using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FriendUIController : UIControllerBase
{
	private FriendServerListUIController m_serverInfoCtrl;

	public FriendHelperUIController m_friendHelperCtrl;

	private int m_currentChannelID;

	public bool m_isFindFriend;

	public bool m_isRecommendFriend;

	private List<UserSummary> m_recommendFriendList = new List<UserSummary>();

	private List<UserSummary> m_applyFriendList = new List<UserSummary>();

	private List<string> m_inviteToGroupList = new List<string>();

	private List<string> m_friendApplyAcceptList = new List<string>();

	private List<string> m_friendApplyDeclineList = new List<string>();

	private List<string> m_friendAddList = new List<string>();

	private float m_findFriendCd;

	private float m_suggestedFriendCd;

	public GameObjectPoolIns m_frinedBgIns = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnButton;

	[AutoBind("./FriendListPanel/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buttonGroup;

	[AutoBind("./FriendListPanel/ButtonGroup/ShieldButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shieldButton;

	[AutoBind("./FriendListPanel/ButtonGroup/AddFriendButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendButton;

	[AutoBind("./FriendListPanel/ButtonGroup/AllGiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sendAllButton;

	[AutoBind("./FriendListPanel/ButtonGroup/AllGetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_receiveAllButton;

	[AutoBind("./FriendListPanel/Margin/FriendCount/Friend/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendTypeCount;

	[AutoBind("./FriendListPanel/Margin/FriendCount", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_friendTypeObj;

	[AutoBind("./FriendListPanel/Margin/FriendCount/Friend/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendTypeTitle;

	[AutoBind("./FriendListPanel/Margin/ListScrollView/Viewport/PatternGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_patternGroup;

	[AutoBind("./FriendListPanel/Margin/ListScrollView/Viewport/PatternGroup/UnderPattern", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_underPatternItem;

	[AutoBind("./FriendListPanel/Margin/ToggleGroup/FriendToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Toggle m_friendToggle;

	[AutoBind("./FriendListPanel/Margin/ToggleGroup/ServerToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Toggle m_acrossServerToggle;

	[AutoBind("./FriendListPanel/Margin/ToggleGroup/NearlyToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Toggle m_recentToggle;

	[AutoBind("./FriendListPanel/Margin/ToggleGroup/AssistToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_friendHelperToggle;

	[AutoBind("./FriendListPanel/Margin/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_friendScrollView;

	[AutoBind("./FriendListPanel/Margin/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_friendScrollViewContent;

	[AutoBind("./FriendListPanel/Margin/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneGroup;

	[AutoBind("./Prefab/FriendItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_friendBigItemPrefab;

	[AutoBind("./Prefab/FriendItemSmall", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_friendSmallItemPrefab;

	[AutoBind("./Prefab/SeverItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_servertemPrefab;

	[AutoBind("./AddFriendOrServesPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addFriendPanelUIStateController;

	[AutoBind("./AddFriendOrServesPanel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendPanelCloseButton;

	[AutoBind("./AddFriendOrServesPanel/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendPanelBackgroundButton;

	[AutoBind("./AddFriendOrServesPanel/Detail/ServerSelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendPanelSelectServerButton;

	[AutoBind("./AddFriendOrServesPanel/Detail/ServerSelectButton/TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addFriendPanelServerNameText;

	[AutoBind("./AddFriendOrServesPanel/Detail/ServerSelectButton/TextLight", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addFriendPanelServerNameText2;

	[AutoBind("./AddFriendOrServesPanel/Detail/SearchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendPanelSearchButton;

	[AutoBind("./AddFriendOrServesPanel/Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_addFriendPanelInputText;

	[AutoBind("./AddFriendOrServesPanel/Detail/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendPanelChangeButton;

	[AutoBind("./AddFriendOrServesPanel/Panels/RecommendGroup/PlayerListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addFriendPanelRecommendScrollView;

	[AutoBind("./AddFriendOrServesPanel/Panels/RecommendGroup/PlayerListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addFriendPanelRecommendScrollViewContent;

	[AutoBind("./AddFriendOrServesPanel/Panels/RecommendGroup/TextState/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addFriendPanelRecommendTextGameObject;

	[AutoBind("./AddFriendOrServesPanel/Panels/RecommendGroup/TextState/TitleText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addFriendPanelFindFriendTextGameObject;

	[AutoBind("./AddFriendOrServesPanel/Panels/RecommendGroup/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addFriendPanelNotFindFriendGameObject;

	[AutoBind("./AddFriendOrServesPanel/Panels/RecommendGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_recommendGroup;

	[AutoBind("./AddFriendOrServesPanel/Panels/ApplyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_applyGroup;

	[AutoBind("./AddFriendOrServesPanel/Panels/ApplyGroup/PlayerListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addFriendPanelApplyScrollView;

	[AutoBind("./AddFriendOrServesPanel/Panels/ApplyGroup/PlayerListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addFriendPanelApplyScrollViewContent;

	[AutoBind("./AddFriendOrServesPanel/Panels/ApplyGroup/AllRefuseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addFriendPanelRefuseAllButton;

	[AutoBind("./AddFriendOrServesPanel/Panels/ApplyGroup/AllAgreeButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_addFriendPanelAgreeAllButton;

	[AutoBind("./AddFriendOrServesPanel/Panels/PlayerListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_playerListScrollView;

	[AutoBind("./AddFriendOrServesPanel/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addFriendSwitchUIStateController;

	[AutoBind("./ShieldPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shieldPanelUIStateController;

	[AutoBind("./ShieldPanel/Detail/ShieldGroup/PlayerListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shieldPanelScrollView;

	[AutoBind("./ShieldPanel/Detail/ShieldGroup/PlayerListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shieldPanelScrollViewContent;

	[AutoBind("./ShieldPanel/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shieldPanelBackgroundButton;

	[AutoBind("./ShieldPanel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shieldPanelCloseButton;

	[AutoBind("./ShieldPanel/Detail/BGImages/ShieldPanelCount/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shieldPanelShieldCount;

	[AutoBind("./ShieldPanel/Detail/ShieldGroup/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_shieldEmptyDesc;

	[AutoBind("./FriendListPanel/Margin/FriendHelper", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_friendHelperGroup;

	public event Action EventOnReturn;

	public event Action<FriendPanelType> EventOnShowPanel;

	public event Action<List<string>> EventOnAddFriend;

	public event Action<string> EventOnUnblockPlayer;

	public event Action<UserSummary> EventOnChat;

	public event Action<string> EventOnSendFriendshipPoint;

	public event Action<string> EventOnGetFriendshipPoint;

	public event Action<string> EventOnFinishStateFriendshipPoint;

	public event Action<int, string> EventOnFindFriend;

	public event Action EventOnSendAllFriendshipPoint;

	public event Action EventOnGetAllFriendshipPoint;

	public event Action EventOnGetRecommendFriendsList;

	public event Action<List<string>> EventOnFriendApplyAceept;

	public event Action<List<string>> EventOnFriendApplyDecline;

	public event Action<UserSummary, Vector3, PostionType> EventOnShowPlayerSimpleInfo;

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess GetFriendHelperCloseProcess(bool _1 = false)
	{
		return m_friendHelperCtrl.GetFriendHelperCloseProcess(_1);
	}

	public void InitViews(int _1)
	{
		SetSendAllFriendshipPointButtonState();
		SetGetAllFriendshipPointButtonState();
		SetFriendshipPointButtonsVisible(FriendUITask.IsFriendshipGivingFunctionOpen());
		m_friendHelperToggle.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FriendAssistance, _1: false));
	}

	public void SetPanelScrollViewReset()
	{
		m_friendScrollView.GetComponent<ScrollRect>().normalizedPosition = new Vector2(0f, 1f);
	}

	public void SetScrollViewActive(bool _1)
	{
		m_friendScrollViewContent.SetActiveSafely(_1);
	}

	public void SetFirstToggleOn(FriendPanelType _1 = FriendPanelType.Friend)
	{
		switch (_1)
		{
		case FriendPanelType.AcrossServerFriend:
			m_acrossServerToggle.isOn = true;
			break;
		case FriendPanelType.Recent:
			m_recentToggle.isOn = true;
			break;
		default:
			m_friendToggle.isOn = true;
			break;
		}
	}

	public void SetFriendshipPointButtonsVisible(bool _1)
	{
		m_sendAllButton.SetActiveSafely(_1);
		m_receiveAllButton.SetActiveSafely(_1);
	}

	public void SetSendAllFriendshipPointButtonInteractable(bool _1)
	{
		CommonUIStateController component = m_sendAllButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(_1 ? "Normal" : "Grey");
		}
		m_sendAllButton.interactable = _1;
	}

	public void SetReceiveAllFriendshipPointButtonInteractable(bool _1, bool _1)
	{
		CommonUIStateController component = m_receiveAllButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(_1 ? "Normal" : "Grey");
		}
		m_receiveAllButton.interactable = _1;
	}

	public void SetFriendPanel(List<UserSummary> _1)
	{
		m_friendTypeObj.SetActiveSafely(_1: true);
		m_friendTypeCount.text = _1.Count + "/" + ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MaxFriendsCount);
		m_friendTypeTitle.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FriendTip1);
		_1.Sort(FriendUIController_Sort);
		SetBasicBigFriendInfo(m_friendScrollViewContent, _1, FriendInfoType.Friend);
		if (FriendUITask.IsFriendshipGivingFunctionOpen())
		{
			SetSendAllFriendshipPointButtonState();
			SetGetAllFriendshipPointButtonState();
			SetFriendshipPointButtonsVisible(_1: true);
		}
		else
		{
			SetFriendshipPointButtonsVisible(_1: false);
		}
		m_friendScrollView.SetActiveSafely(_1.Count != 0);
		m_noneGroup.SetActiveSafely(_1.Count == 0);
	}

	public void SetAcrossServerFriendPanel(List<UserSummary> _1)
	{
		m_friendTypeObj.SetActiveSafely(_1: true);
		m_friendTypeTitle.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FriendTip2);
		m_friendTypeCount.text = _1.Count + "/" + ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MaxFriendsCount);
		_1.Sort(FriendUIController_Sort);
		SetBasicBigFriendInfo(m_friendScrollViewContent, _1, FriendInfoType.AcrossServerFriend);
		SetFriendshipPointButtonsVisible(_1: false);
		m_friendScrollView.SetActiveSafely(_1.Count != 0);
		m_noneGroup.SetActiveSafely(_1.Count == 0);
	}

	public void SetRecentPanel(List<UserSummary> _1)
	{
		m_friendTypeObj.SetActiveSafely(_1: false);
		_1.Sort(FriendUIController_Sort);
		SetBasicBigFriendInfo(m_friendScrollViewContent, _1, FriendInfoType.Recent);
		SetFriendshipPointButtonsVisible(_1: false);
		m_friendScrollView.SetActiveSafely(_1.Count != 0);
		m_noneGroup.SetActiveSafely(_1.Count == 0);
	}

	public void SetAddFriendPanel()
	{
		m_addFriendPanelInputText.text = string.Empty;
		ProjectUPlayerContext projectUPlayerContext = ((ProjectUGameManager)GameManager.Instance).PlayerContext as ProjectUPlayerContext;
		m_currentChannelID = projectUPlayerContext.GetBornChannelIdFromUserId(projectUPlayerContext.GamePlayer._0024PeD());
		m_addFriendPanelServerNameText.text = LoginUITask.GetCurrentSelectServerInfo().m_serverName;
		m_addFriendPanelServerNameText2.text = LoginUITask.GetCurrentSelectServerInfo().m_serverName;
	}

	public void ShowFriendShipPointTip(string _1)
	{
		TipWindowUITask.ShowTipWindow(_1);
	}

	public void SetShieldPanel(List<UserSummary> _1)
	{
		m_shieldPanelShieldCount.text = _1.Count + "/" + ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MaxBlacklist);
		SetBasicSmallFriendInfo(m_shieldPanelScrollViewContent, _1, FriendInfoType.Shield);
		m_shieldPanelScrollView.GetComponent<ScrollRect>().normalizedPosition = Vector2.one;
		m_shieldEmptyDesc.SetActiveSafely(_1.Count == 0);
	}

	public void SetFindFriendList(List<UserSummary> _1)
	{
		m_isFindFriend = true;
		m_isRecommendFriend = false;
		m_addFriendPanelFindFriendTextGameObject.SetActive(value: true);
		m_addFriendPanelRecommendTextGameObject.SetActive(value: false);
		UpdateFriendPanelChangeButton();
		if (_1.Count > 0)
		{
			m_addFriendPanelNotFindFriendGameObject.SetActive(value: false);
			SetBasicSmallFriendInfo(m_addFriendPanelRecommendScrollViewContent, _1, FriendInfoType.AddFriend);
			m_addFriendPanelRecommendScrollView.GetComponent<ScrollRect>().normalizedPosition = Vector2.one;
		}
		else
		{
			m_addFriendPanelNotFindFriendGameObject.SetActive(value: true);
			SetBasicSmallFriendInfo(m_addFriendPanelRecommendScrollViewContent, _1, FriendInfoType.AddFriend);
			m_addFriendPanelRecommendScrollView.GetComponent<ScrollRect>().normalizedPosition = Vector2.one;
		}
	}

	public void SetRecommendFriendsList(List<UserSummary> _1)
	{
		m_isFindFriend = false;
		m_isRecommendFriend = true;
		m_addFriendPanelNotFindFriendGameObject.SetActive(value: false);
		UpdateFriendPanelChangeButton();
		if (_1 != null)
		{
			m_recommendFriendList.Clear();
			m_recommendFriendList.AddRange(_1);
			m_addFriendPanelFindFriendTextGameObject.SetActive(value: false);
			m_addFriendPanelRecommendTextGameObject.SetActive(value: true);
			SetBasicSmallFriendInfo(m_addFriendPanelRecommendScrollViewContent, _1, FriendInfoType.RecommendFriend);
			m_addFriendPanelRecommendScrollView.GetComponent<ScrollRect>().normalizedPosition = Vector2.one;
		}
	}

	private void UpdateFriendPanelChangeButton()
	{
		m_addFriendPanelChangeButton.SetActiveSafely(!m_isFindFriend);
	}

	public void SetApplyFriendsList(List<UserSummary> _1)
	{
		if (_1 != null)
		{
			m_applyFriendList.Clear();
			m_applyFriendList.AddRange(_1);
			SetBasicSmallFriendInfo(m_addFriendPanelApplyScrollViewContent, _1, FriendInfoType.FriendApply);
			m_addFriendPanelApplyScrollView.GetComponent<ScrollRect>().normalizedPosition = Vector2.one;
			m_applyGroup.SetToUIStateExtra((_1.Count > 0) ? "Have" : "None");
		}
	}

	public void SetInviteFriendToGroupPanel()
	{
		m_inviteToGroupList.Clear();
	}

	public void SetFriendHelperPanel()
	{
		m_friendHelperCtrl.UpdateFriendHelperInfo();
	}

	public void ToggleFriendHelperMode(bool _1)
	{
		m_buttonGroup.SetActiveSafely(!_1);
		m_friendHelperCtrl.SetActiveSafely(_1);
		if (_1)
		{
			m_friendScrollView.SetActiveSafely(_1: false);
			m_noneGroup.SetActiveSafely(_1: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnButton.onClick.AddListener(OnReturnButtonClick);
		m_friendToggle.onValueChanged.AddListener(OnFriendToggle);
		m_acrossServerToggle.onValueChanged.AddListener(OnAcrossServerToggle);
		m_recentToggle.onValueChanged.AddListener(OnRecentToggle);
		m_friendHelperToggle.onValueChanged.AddListener(OnFriendHelperToggle);
		m_friendHelperToggle.OnClickBefore = OnHelpBefore;
		m_shieldButton.onClick.AddListener(OnShieldButtonClick);
		m_shieldPanelCloseButton.onClick.AddListener(OnShieldPanelCloseButtonClick);
		m_shieldPanelBackgroundButton.onClick.AddListener(OnShieldPanelCloseButtonClick);
		m_addFriendButton.onClick.AddListener(OnAddFriendButtonClick);
		m_addFriendPanelCloseButton.onClick.AddListener(OnAddFriendPanelCloseButtonClick);
		m_addFriendPanelBackgroundButton.onClick.AddListener(OnAddFriendPanelCloseButtonClick);
		m_addFriendPanelSearchButton.onClick.AddListener(OnAddFriendPanelSearchButtonClick);
		m_addFriendPanelChangeButton.onClick.AddListener(OnAddFriendPanelChangeRecommendFriendButtonClick);
		m_addFriendPanelRefuseAllButton.onClick.AddListener(OnAddFriendPanelRefuseAllButtonClick);
		m_addFriendPanelAgreeAllButton.onClick.AddListener(OnAddFriendPanelAddAllButtonClick);
		m_addFriendPanelSelectServerButton.onClick.AddListener(OnSelectServerButtonClick);
		m_sendAllButton.AddClickListener(OnSendAllButtonClick);
		m_receiveAllButton.AddClickListener(OnReceiveAllButtonClick);
		m_serverInfoCtrl = GameObjectUtility.AddControllerToGameObject<FriendServerListUIController>(m_playerListScrollView.gameObject);
		m_serverInfoCtrl.EventOnClick += FriendServerInfoUIController_OnItemClick;
		m_frinedBgIns.Setup(m_underPatternItem, m_patternGroup);
		m_friendScrollView.onValueChanged.AddListener(delegate
		{
			RectTransform component = m_patternGroup.GetComponent<RectTransform>();
			RectTransform component2 = m_friendScrollViewContent.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
		m_underPatternItem.SetActiveSafely(_1: false);
		m_friendHelperCtrl = GameObjectUtility.AddControllerToGameObject<FriendHelperUIController>(m_friendHelperGroup);
	}

	private int FriendUIController_Sort(UserSummary _1, UserSummary _1)
	{
		int num = (_1.Online ? 1 : 0);
		int num2 = (_1.Online ? 1 : 0) - num;
		int num3 = _1.AllCharBattlePower - _1.AllCharBattlePower;
		TimeSpan timeSpan = _1.LogoutTime - _1.LogoutTime;
		int result = 1;
		if (num2 != 0)
		{
			result = num2;
		}
		else if ((int)timeSpan.TotalSeconds != 0)
		{
			result = (int)timeSpan.TotalSeconds;
		}
		else if (num3 != 0)
		{
			result = num3;
		}
		return result;
	}

	private void SetBasicBigFriendInfo(GameObject _1, List<UserSummary> _1, FriendInfoType _1, bool _1 = false)
	{
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			_1.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		int count = _1.Count;
		for (int j = 0; j < count; j++)
		{
			FriendBigItemUIController friendBigItemUIController = null;
			if (j >= childCount)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_friendBigItemPrefab);
				friendBigItemUIController = GameObjectUtility.AddControllerToGameObject<FriendBigItemUIController>(gameObject);
				friendBigItemUIController.EventOnShowPlayerSimpleInfo += OnPlayerItemButtonClick;
				friendBigItemUIController.EventOnAdd += OnItemAddFriendButtonClick;
				friendBigItemUIController.EventOnKickFromGroup += OnItemKickFromGroupButtonClick;
				friendBigItemUIController.EventOnUnblock += OnUnblockPlayerButtonClick;
				friendBigItemUIController.EventOnChat += OnChatButtonClick;
				friendBigItemUIController.EventOnSendFriendShipPoints += OnSendFriendshipPointButtonClick;
				friendBigItemUIController.EventOnGetFriendShipPoints += OnGetFriendshipPointButtonClick;
				friendBigItemUIController.EventOnFriendShipPointsDone += OnFriendshipPointDoneButtonClick;
				gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
			}
			else
			{
				friendBigItemUIController = _1.transform.GetChild(j).GetComponent<FriendBigItemUIController>();
			}
			friendBigItemUIController.SetFriendInfo(_1.get_Item(j), _1, _1);
			friendBigItemUIController.gameObject.SetActive(value: true);
		}
		m_frinedBgIns.Deactive();
		int num = count / 8;
		if (count % 8 != 0)
		{
			num++;
		}
		for (int k = 0; k < num; k++)
		{
			bool _2 = false;
			m_frinedBgIns.Allocate(out _2);
		}
	}

	private void SetBasicSmallFriendInfo(GameObject _1, List<UserSummary> _1, FriendInfoType _1, int _1 = 0)
	{
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			_1.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		int count = _1.Count;
		for (int j = 0; j < count; j++)
		{
			FriendSmallItemUIController friendSmallItemUIController = null;
			friendSmallItemUIController = ((j < childCount) ? _1.transform.GetChild(j).GetComponent<FriendSmallItemUIController>() : CreateSmallFriendItem(_1));
			friendSmallItemUIController.SetFriendInfo(_1.get_Item(j), _1);
			friendSmallItemUIController.gameObject.SetActive(value: true);
		}
		if (count < _1)
		{
			for (int k = count; k < _1; k++)
			{
				FriendSmallItemUIController friendSmallItemUIController2 = null;
				friendSmallItemUIController2 = ((k < childCount) ? _1.transform.GetChild(k).GetComponent<FriendSmallItemUIController>() : CreateSmallFriendItem(_1));
				friendSmallItemUIController2.SetFriendInfo(null, _1);
			}
		}
	}

	private FriendSmallItemUIController CreateSmallFriendItem(GameObject _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_friendSmallItemPrefab);
		FriendSmallItemUIController friendSmallItemUIController = GameObjectUtility.AddControllerToGameObject<FriendSmallItemUIController>(gameObject);
		friendSmallItemUIController.EventOnShowPlayerSimpleInfo += OnPlayerItemButtonClick;
		friendSmallItemUIController.EventOnAdd += OnItemAddFriendButtonClick;
		friendSmallItemUIController.EventOnChat += OnChatButtonClick;
		friendSmallItemUIController.EventOnAgree += OnFriendApplyAceeptButtonClick;
		friendSmallItemUIController.EventOnDisagree += OnFriendApplyDeclineButtonClick;
		friendSmallItemUIController.EventOnSelectToggleValueChanged += OnInviteFriendToGroupToggleValueChanged;
		friendSmallItemUIController.EventOnUnblock += FriendSmallItem_OnUnblockButtonCb;
		gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
		return friendSmallItemUIController;
	}

	private void SetSendAllFriendshipPointButtonState()
	{
		bool sendAllFriendshipPointButtonInteractable = (((ProjectUGameManager)GameManager.Instance).PlayerContext as ProjectUPlayerContext).GamePlayer._0024jsd(out var );
		Debug.Log("设置‘全部赠送按钮’状态，CanGiveReputationAll " + );
		SetSendAllFriendshipPointButtonInteractable(sendAllFriendshipPointButtonInteractable);
	}

	private void SetGetAllFriendshipPointButtonState()
	{
		bool flag = (((ProjectUGameManager)GameManager.Instance).PlayerContext as ProjectUPlayerContext).GamePlayer._0024wOD(out var );
		Debug.Log("设置‘全部领取按钮’状态，CanReceiveReputationAll " + );
		bool flag2 = flag;
		bool flag3 = flag;
		if (!flag &&  == 4156)
		{
			flag2 = true;
			flag3 = false;
		}
		SetReceiveAllFriendshipPointButtonInteractable(flag2, flag3);
	}

	private void OnFriendToggle(bool _1)
	{
		if (_1 && EventOnShowPanel != null)
		{
			EventOnShowPanel(FriendPanelType.Friend);
			SetPanelScrollViewReset();
		}
	}

	private void OnAcrossServerToggle(bool _1)
	{
		if (_1 && EventOnShowPanel != null)
		{
			EventOnShowPanel(FriendPanelType.AcrossServerFriend);
			SetPanelScrollViewReset();
		}
	}

	private void OnRecentToggle(bool _1)
	{
		if (_1 && EventOnShowPanel != null)
		{
			EventOnShowPanel(FriendPanelType.Recent);
			SetPanelScrollViewReset();
		}
	}

	private void OnFriendHelperToggle(bool _1)
	{
		if (_1 && EventOnShowPanel != null)
		{
			EventOnShowPanel(FriendPanelType.FriendHelper);
		}
	}

	private bool OnHelpBefore()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FriendAssist))
		{
			return false;
		}
		return true;
	}

	private void OnReturnButtonClick()
	{
		if (EventOnReturn != null)
		{
			EventOnReturn();
		}
	}

	private void OnShieldButtonClick()
	{
		if (EventOnShowPanel != null)
		{
			EventOnShowPanel(FriendPanelType.Shield);
		}
		m_shieldPanelUIStateController.SetToUIStateExtra("Show");
	}

	private void OnShieldPanelCloseButtonClick()
	{
		m_shieldPanelUIStateController.SetToUIStateExtra("Close");
		m_shieldPanelUIStateController.SetActiveSafely(_1: false);
	}

	public void OnAddFriendButtonClick()
	{
		if (EventOnGetRecommendFriendsList != null)
		{
			EventOnGetRecommendFriendsList();
		}
		if (EventOnShowPanel != null)
		{
			EventOnShowPanel(FriendPanelType.AddFriend);
		}
		SetAddFriendPanel();
		m_addFriendPanelUIStateController.SetToUIStateExtra("Show");
		m_addFriendSwitchUIStateController.SetToUIStateExtra("AddFriend", true);
	}

	private void OnAddFriendPanelCloseButtonClick()
	{
		if (m_friendToggle.isOn)
		{
			EventOnShowPanel(FriendPanelType.Friend);
		}
		else if (m_acrossServerToggle.isOn)
		{
			EventOnShowPanel(FriendPanelType.AcrossServerFriend);
		}
		else if (m_recentToggle.isOn)
		{
			EventOnShowPanel(FriendPanelType.Recent);
		}
		m_addFriendPanelUIStateController.SetToUIStateExtra("Close");
		m_addFriendPanelUIStateController.SetActiveSafely(_1: false);
	}

	private void OnSelectServerButtonClick()
	{
		CommonUIStateController component = m_addFriendPanelSelectServerButton.GetComponent<CommonUIStateController>();
		if (m_addFriendSwitchUIStateController.GetCurrentUIState() != null && m_addFriendSwitchUIStateController.GetCurrentUIState().StateName != "AddFriend")
		{
			m_addFriendSwitchUIStateController.SetToUIStateExtra("AddFriend", true);
			if ((bool)component)
			{
				component.SetToUIStateExtra("Grey");
			}
			UpdateFriendPanelChangeButton();
		}
		else
		{
			m_addFriendSwitchUIStateController.SetToUIStateExtra("Server");
			m_serverInfoCtrl.ShowServerInfo(m_servertemPrefab);
			if ((bool)component)
			{
				component.SetToUIStateExtra("Light");
			}
		}
	}

	private void FriendServerInfoUIController_OnItemClick(LoginUIServerInfo.ServerInfo _1)
	{
		m_addFriendSwitchUIStateController.SetToUIStateExtra("AddFriend", true);
		UpdateFriendPanelChangeButton();
		m_currentChannelID = _1.m_bornChannelId;
		m_addFriendPanelServerNameText.text = _1.m_serverName;
		m_addFriendPanelServerNameText2.text = _1.m_serverName;
		CommonUIStateController component = m_addFriendPanelSelectServerButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra("Grey");
		}
	}

	private void OnAddFriendPanelSearchButtonClick()
	{
		if (m_findFriendCd > 0f)
		{
			CommonUtility.ShowErrorCodeStringInfo(-35);
			return;
		}
		UIUtility.SetImageGray(m_addFriendPanelSearchButton.gameObject);
		float num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FindFriendCD);
		m_findFriendCd = num / 1000f;
		Singleton<TimerManager>.Instance.Start(num / 1000f, () =>
		{
			m_findFriendCd = 0f;
			UIUtility.SetImageDefault(m_addFriendPanelSearchButton.gameObject);
		});
		if (string.IsNullOrEmpty(m_addFriendPanelInputText.text))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Friend_SearchFriendNameEmpty);
		}
		else if (m_currentChannelID <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Friend_SelectServerError);
		}
		else if (EventOnFindFriend != null)
		{
			EventOnFindFriend(m_currentChannelID, m_addFriendPanelInputText.text);
		}
	}

	private void OnAddFriendPanelChangeRecommendFriendButtonClick()
	{
		if (m_suggestedFriendCd > 0f)
		{
			CommonUtility.ShowErrorCodeStringInfo(-35);
			return;
		}
		float num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SuggestedFriendCD);
		m_suggestedFriendCd = num / 1000f;
		UIUtility.SetImageGray(m_addFriendPanelChangeButton.gameObject);
		Singleton<TimerManager>.Instance.Start(num / 1000f, () =>
		{
			m_suggestedFriendCd = 0f;
			UIUtility.SetImageDefault(m_addFriendPanelChangeButton.gameObject);
		});
		if (EventOnGetRecommendFriendsList != null)
		{
			EventOnGetRecommendFriendsList();
		}
	}

	private void OnAddFriendPanelAddAllButtonClick()
	{
		if (m_applyFriendList == null || m_applyFriendList.Count <= 0 || EventOnFriendApplyAceept == null)
		{
			return;
		}
		m_friendAddList.Clear();
		foreach (UserSummary applyFriend in m_applyFriendList)
		{
			m_friendAddList.Add(applyFriend.UserId);
		}
		EventOnFriendApplyAceept(m_friendAddList);
	}

	private void OnAddFriendPanelRefuseAllButtonClick()
	{
		if (m_applyFriendList == null || m_applyFriendList.Count <= 0 || EventOnFriendApplyDecline == null)
		{
			return;
		}
		m_friendApplyDeclineList.Clear();
		foreach (UserSummary applyFriend in m_applyFriendList)
		{
			m_friendApplyDeclineList.Add(applyFriend.UserId);
		}
		EventOnFriendApplyDecline(m_friendApplyDeclineList);
	}

	private void OnSendAllButtonClick()
	{
		if (FriendUITask.IsFriendshipGivingFunctionOpen() && EventOnSendAllFriendshipPoint != null)
		{
			EventOnSendAllFriendshipPoint();
		}
	}

	private void OnReceiveAllButtonClick()
	{
		if (FriendUITask.IsFriendshipGivingFunctionOpen() && EventOnGetAllFriendshipPoint != null)
		{
			EventOnGetAllFriendshipPoint();
		}
	}

	private void OnPlayerItemButtonClick(FriendBigItemUIController _1)
	{
		if (EventOnShowPlayerSimpleInfo != null)
		{
			EventOnShowPlayerSimpleInfo(_1.GetUserSummy(), _1.GetPlayerSimpleInfoPos(), _1.GetSimpleInfoPostionType());
		}
	}

	private void OnPlayerItemButtonClick(FriendSmallItemUIController _1)
	{
		if (EventOnShowPlayerSimpleInfo != null)
		{
			EventOnShowPlayerSimpleInfo(_1.GetUserSummy(), _1.GetPlayerSimpleInfoPos(), _1.GetSimpleInfoPostionType());
		}
	}

	private void OnItemAddFriendButtonClick(FriendBigItemUIController _1)
	{
		if (EventOnAddFriend != null)
		{
			m_friendAddList.Clear();
			m_friendAddList.Add(_1.GetUserID());
			EventOnAddFriend(m_friendAddList);
		}
	}

	private void OnItemKickFromGroupButtonClick(FriendBigItemUIController _1)
	{
	}

	private void OnUnblockPlayerButtonClick(FriendBigItemUIController _1)
	{
		if (EventOnUnblockPlayer != null)
		{
			EventOnUnblockPlayer(_1.GetUserID());
		}
	}

	private void OnChatButtonClick(FriendBigItemUIController _1)
	{
		if (EventOnChat != null)
		{
			EventOnChat(_1.GetUserSummy());
		}
	}

	private void OnSendFriendshipPointButtonClick(FriendBigItemUIController _1)
	{
		if (EventOnSendFriendshipPoint != null)
		{
			EventOnSendFriendshipPoint(_1.GetUserID());
		}
	}

	private void OnGetFriendshipPointButtonClick(FriendBigItemUIController _1)
	{
		if (EventOnGetFriendshipPoint != null)
		{
			EventOnGetFriendshipPoint(_1.GetUserID());
		}
	}

	private void OnFriendshipPointDoneButtonClick(FriendBigItemUIController _1)
	{
		if (EventOnFinishStateFriendshipPoint != null)
		{
			EventOnFinishStateFriendshipPoint(_1.GetUserID());
		}
	}

	private void OnItemAddFriendButtonClick(FriendSmallItemUIController _1)
	{
		if (EventOnAddFriend != null)
		{
			m_friendAddList.Clear();
			m_friendAddList.Add(_1.GetUserID());
			EventOnAddFriend(m_friendAddList);
		}
	}

	private void OnChatButtonClick(FriendSmallItemUIController _1)
	{
		if (EventOnChat != null)
		{
			EventOnChat(_1.GetUserSummy());
		}
	}

	private void OnFriendApplyAceeptButtonClick(FriendSmallItemUIController _1)
	{
		if (EventOnFriendApplyAceept != null)
		{
			m_friendApplyAcceptList.Clear();
			m_friendApplyAcceptList.Add(_1.GetUserID());
			EventOnFriendApplyAceept(m_friendApplyAcceptList);
		}
	}

	private void OnFriendApplyDeclineButtonClick(FriendSmallItemUIController _1)
	{
		if (EventOnFriendApplyDecline != null)
		{
			m_friendApplyDeclineList.Clear();
			m_friendApplyDeclineList.Add(_1.GetUserID());
			EventOnFriendApplyDecline(m_friendApplyDeclineList);
		}
	}

	private void OnInviteFriendToGroupToggleValueChanged(bool _1, FriendSmallItemUIController _1)
	{
	}

	private void FriendSmallItem_OnUnblockButtonCb(FriendSmallItemUIController _1)
	{
		if (EventOnUnblockPlayer != null)
		{
			EventOnUnblockPlayer(_1.GetUserID());
		}
	}
}
