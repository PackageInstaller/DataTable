using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI.RewardToastUI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameUIController : UIControllerBase
{
	private int m_preItemNum;

	public Action<FlopGameLeftBagItemUIController> EventOnItemClick;

	public Action<FlopGameLeftFaBaoItemUIController> EventOnFaBaoItemClick;

	private FlopGameUITask m_belongTask;

	private FlopGameContext m_context;

	private List<FlopGameGridUIController> m_gridCtrlLst = new List<FlopGameGridUIController>();

	private FlopGameLeftBagUIController m_bagCtrl;

	private FlopGameItemTipUIController m_itemTipCtrl;

	private FlopGameFaBaoItemTipUIController m_faBaoItemTipCtrl;

	private FlopGameItemEffectTipUIController m_effectTipCtrl;

	private FlopGameItemBuffUIController m_itemBufCtrl;

	private CommonCurrencyItemsUIController m_itemCtrl;

	private RewardToastUIManager m_rewardToastUIManager;

	private Color m_redColor = Color.magenta;

	private GameObjectPool<FlopGameRewardItemController> m_rewardPool = new GameObjectPool<FlopGameRewardItemController>();

	private GameObject m_bgObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./DetailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailPanel;

	[AutoBind("./DetailPanel/BGImageDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bGImageDummy;

	[AutoBind("./DetailPanel/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./DetailPanel/ButtonGroup/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rewardButton;

	[AutoBind("./DetailPanel/ButtonGroup/TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_teamButton;

	[AutoBind("./DetailPanel/ButtonGroup/EndButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_endButton;

	[AutoBind("./DetailPanel/ButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeButton;

	[AutoBind("./DetailPanel/TextLayerNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textLayerNum;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./DetailPanel/ButtonGroup/MissionButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_missionButton;

	[AutoBind("./DetailPanel/main", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_main;

	[AutoBind("./DetailPanel/main/65Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_65Group;

	[AutoBind("./DetailPanel/main/55Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_55Group;

	[AutoBind("./DetailPanel/main/33Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_33Group;

	[AutoBind("./DetailPanel/main/44Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_44Group;

	[AutoBind("./DetailPanel/main/54Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_54Group;

	[AutoBind("./DetailPanel/main/66Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_66Group;

	[AutoBind("./DetailPanel/main/65Group/MaskImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_maskImage1;

	[AutoBind("./DetailPanel/main/55Group/MaskImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_maskImage2;

	[AutoBind("./DetailPanel/main/ButtonMain", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_gridBtnMain;

	[AutoBind("./DetailPanel/main/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefab;

	[AutoBind("./DetailPanel/main/Prefab/Item", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item;

	[AutoBind("./DetailPanel/main/Prefab/ItemActor", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item2;

	[AutoBind("./DetailPanel/main/Prefab/ItemDoor", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemDoor;

	[AutoBind("./DetailPanel/main/Prefab/ItemDoorRed", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemDoorRed;

	[AutoBind("./DetailPanel/main/Prefab/ItemDoorOrange", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_itemDoorOrange;

	[AutoBind("./DetailPanel/main/Prefab/DoorAni", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemDoorAni;

	[AutoBind("./DetailPanel/main/Prefab/DoorAniOrange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemDoorOriginAni;

	[AutoBind("./DetailPanel/main/Prefab/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./DetailPanel/main/Prefab/DoorAni/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reward;

	[AutoBind("./DetailPanel/main/Prefab/DoorAni/Reward/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItem;

	[AutoBind("./DetailPanel/main/Prefab/DoorAniOrange/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardOrange;

	[AutoBind("./DetailPanel/main/Prefab/DoorAniOrange/Reward/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemOrange;

	[AutoBind("./DetailPanel/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftGroup;

	[AutoBind("./TipLong", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipLong;

	[AutoBind("./TipLeft", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipLeft;

	[AutoBind("./TipLeft1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipLeft1;

	[AutoBind("./TipBuff", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipBuff;

	[AutoBind("./DetailPanel/PlayerCurrency/Fatigue/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fatigueValueNunBtn;

	[AutoBind("./DetailPanel/PlayerCurrency/Fatigue/TextNun", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fatigueValueNun;

	[AutoBind("./DetailPanel/PlayerCurrency/Fatigue/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fatigueValueImg;

	[AutoBind("./DetailPanel/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./DetailPanel/PlayerCurrency/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currencyTextNum;

	[AutoBind("./TipFatigueV", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipFatigueV;

	[AutoBind("./TipFatigueV/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipFatigueDesc;

	[AutoBind("./TipFatigueV/BackBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backBtn;

	[AutoBind("./DetailPanel/PlayerCurrency/BloodAni", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fatigueAni;

	[AutoBind("./DetailPanel/PlayerCurrency/BloodAni/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fatigueChgTxt;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./DetailPanel/ButtonGroup/EndButton/Points/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_pointNumText;

	[AutoBind("./DetailPanel/PlayerCurrency/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skipButtonCtrl;

	[AutoBind("./DetailPanel/PlayerCurrency/SkipButton/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickAreaButton;

	public FlopGameLeftBagUIController LeftBagCtrl => m_bagCtrl;

	public RewardToastUIManager RewardToastUIManager => m_rewardToastUIManager;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void SetContext(FlopGameContext _1)
	{
		foreach (FlopGameGridUIController item in m_gridCtrlLst)
		{
			item.SetContext(_1);
		}
		m_context = _1;
	}

	public void UpdatePanel(FlopGameContext _1)
	{
		m_context = _1;
		UpdateTitle();
		UpdateGridInfo();
		UpdateBagInfo();
		UpdateCurrencyCtrl();
		UpdateButtons();
		UpdateBg();
		UpdateSkipState();
		m_fatigueAni.SetActiveSafely(_1: false);
	}

	public void ClearItem()
	{
		foreach (FlopGameGridUIController item in m_gridCtrlLst)
		{
			item.ClearItem();
		}
	}

	public void GetGridByGridInfo(Grid2D _1, out FlopGameGridItemUIBaseController _1, out FlopGameActorController _1)
	{
		FlopGameGridUIController curGridCtrl = GetCurGridCtrl();
		if ((bool)curGridCtrl)
		{
			curGridCtrl.GetGridByGridInfo(_1, out _1, out _1);
			return;
		}
		_1 = null;
		_1 = null;
	}

	public void ShowClearAni(Action _1, List<BagItem> _1)
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		ShowClearReward(_1);
		CommonUIStateController doorAni = m_itemDoorAni;
		if (!m_context.IsNor())
		{
			doorAni = m_itemDoorOriginAni;
		}
		doorAni.SetToUIStateExtra((_1.Count == 0) ? "Show" : "ShowReward", _1: false, _1: true, delegate
		{
			LockUITask.HideLockUI();
			doorAni.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
			_1 = null;
		});
	}

	private void ShowClearReward(List<BagItem> _1)
	{
		m_reward.SetActiveSafely(_1: true);
		m_rewardOrange.SetActiveSafely(_1: true);
		if (_1.Count == 0)
		{
			m_reward.SetActiveSafely(_1: false);
			m_rewardOrange.SetActiveSafely(_1: false);
			return;
		}
		m_rewardPool.Setup(m_rewardItem, m_reward);
		if (!m_context.IsNor())
		{
			m_rewardPool.Setup(m_rewardItemOrange, m_rewardOrange);
		}
		m_rewardPool.Deactive();
		foreach (BagItem item in _1)
		{
			bool _2 = false;
			m_rewardPool.Allocate(out _2).ShowItem(item);
		}
	}

	public void UpdateGridInfo()
	{
		foreach (FlopGameGridUIController item in m_gridCtrlLst)
		{
			if (m_context.m_gridInfo.Length == item.GetSize())
			{
				item.Show();
			}
			else
			{
				item.Hide();
			}
		}
	}

	public void SetAllMonsterActorSelect(bool _1, ConfigDataTearlessGateItemInfo _1)
	{
		FlopGameGridUIController curGridCtrl = GetCurGridCtrl();
		if (curGridCtrl != null)
		{
			curGridCtrl.SetAllMonsterActorSelect(_1, _1);
		}
	}

	public void SetGridChoose(bool _1, Grid2D _1, ConfigDataTearlessGateItemInfo _1)
	{
		FlopGameGridUIController curGridCtrl = GetCurGridCtrl();
		if (curGridCtrl != null)
		{
			curGridCtrl.SetGridChoose(_1, _1, _1);
		}
	}

	public void SetAllMonsterSignRestraint(ActorSign _1)
	{
		FlopGameGridUIController curGridCtrl = GetCurGridCtrl();
		if ((bool)curGridCtrl)
		{
			curGridCtrl.SetAllMonsterSignRestraint(_1);
		}
	}

	public void UpdateBagInfo()
	{
		m_bagCtrl.ShowView(m_context);
	}

	public FlopGameGridUIController GetCurGridCtrl()
	{
		foreach (FlopGameGridUIController item in m_gridCtrlLst)
		{
			if (item.IsShow)
			{
				return item;
			}
		}
		return null;
	}

	public void UpdateCurrencyCtrl(bool _1 = false)
	{
		List<int> list = new List<int>();
		int item = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
		list.Add(item);
		m_itemCtrl.RefreshItems(list);
		if (_1)
		{
			m_currencyTextNum.SetToUIStateExtra("Show");
		}
	}

	public void UpdateButtons()
	{
		ConfigDataTearlessGateGameInfo confTearlessGateGameInfo = m_context.ConfTearlessGateGameInfo;
		m_storeButton.SetActiveSafely(confTearlessGateGameInfo?.OpenLevelShop ?? false);
		m_missionButton.SetActiveSafely(!m_context.IsNor());
		bool flag = m_context.IsNor();
		SetBtnState(m_rewardButton, flag);
		SetBtnState(m_teamButton, flag);
		SetBtnState(m_storeButton, flag);
		SetBtnState(m_endButton, flag);
		SetBtnState(m_missionButton, flag);
	}

	private void SetBtnState(Button _1, bool _1)
	{
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if (_1.gameObject.activeSelf && component != null)
		{
			component.SetToUIStateExtra(_1 ? "1.0" : "2.0");
		}
	}

	public void ShowEffTipCtrl(BagItem _1)
	{
		m_effectTipCtrl.ShowView(_1);
	}

	public void ShowFaBaoTipCtrl(ConfigDataTearlessGateFaBaoFacultyInfo _1)
	{
		m_effectTipCtrl.ShowView(_1);
	}

	public void HideEffTipCtrl()
	{
		m_effectTipCtrl.HideView();
		HideBufTip();
	}

	public void ShowBufTip(BagItem _1)
	{
		m_itemBufCtrl.ShowView(_1);
	}

	public void HideBufTip()
	{
		m_itemBufCtrl.HideView();
	}

	public void ShowFatigueAni(int _1, Action _1 = null)
	{
		m_fatigueAni.SetToUIStateExtra((_1 > 0) ? "ShowGreen" : "ShowRed", _1: false, _1: true, delegate
		{
			UpdateTitle();
			if (_1 != null)
			{
				_1();
			}
		});
		m_fatigueChgTxt.text = ((_1 > 0) ? ("+" + _1) : _1.ToString());
		float num = (float)m_context.m_gateGameInfo.FatigueValue / (float)m_context.m_gateGameInfo.MaxFatigueValue;
		StopAllCoroutines();
		StartCoroutine(UIUtility.AddProgressBar(m_fatigueValueImg, m_fatigueValueImg.fillAmount, num, 0, 0.2f, UpdateTitle));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddGridCtrl(m_65Group, 6, 5);
		AddGridCtrl(m_55Group, 5, 5);
		AddGridCtrl(m_33Group, 3, 3);
		AddGridCtrl(m_44Group, 4, 4);
		AddGridCtrl(m_54Group, 5, 4);
		AddGridCtrl(m_66Group, 6, 6);
		m_prefab.SetActiveSafely(_1: true);
		m_item.SetActiveSafely(_1: false);
		m_item2.SetActiveSafely(_1: false);
		m_itemDoor.SetActiveSafely(_1: false);
		m_itemDoorRed.SetActiveSafely(_1: false);
		m_itemDoorOrange.SetActiveSafely(_1: false);
		m_itemDoorAni.SetActiveSafely(_1: false);
		m_itemDoorOriginAni.SetActiveSafely(_1: false);
		m_bagCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameLeftBagUIController>(m_leftGroup);
		m_bagCtrl.EventOnLongClick = OnLongClick;
		m_bagCtrl.EventOnItemClick = OnItemClick;
		m_bagCtrl.EventOnLongEndClick = OnItemLongEnd;
		m_bagCtrl.EventOnFaBaoItemClick = OnFaBaoItemClick;
		m_bagCtrl.EventOnFaBaoLongClick = OnFaBaoLongClick;
		m_bagCtrl.EventOnFaBaoLongEndClick = OnFaBaoLongEnd;
		m_itemTipCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameItemTipUIController>(m_tipLeft.gameObject);
		m_faBaoItemTipCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameFaBaoItemTipUIController>(m_tipLeft1.gameObject);
		m_effectTipCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameItemEffectTipUIController>(m_tipLong.gameObject);
		m_effectTipCtrl.EventOnBuffClick += EffectTipCtrlOnEventOnBuffClick;
		m_itemBufCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameItemBuffUIController>(m_tipBuff.gameObject);
		m_itemTipCtrl.SetActiveSafely(_1: false);
		m_effectTipCtrl.SetActiveSafely(_1: false);
		m_tipBuff.SetActiveSafely(_1: false);
		m_faBaoItemTipCtrl.SetActiveSafely(_1: false);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrency);
		m_rewardToastUIManager = RewardToastUIManager.Create(m_detailPanel.transform, "RewardToastUIManager");
		m_rewardToastUIManager.transform.SetSiblingIndex(m_main.transform.GetSiblingIndex() + 1);
		m_redColor = m_fatigueValueImg.color;
		m_fatigueValueNunBtn.onClick.AddListener(ShowFatigueDesc);
		m_backBtn.onClick.AddListener(HideFatigueDesc);
		m_explainButton.onClick.AddListener(() =>
		{
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_TearlessGateContent;
			if (m_context.m_gateGameInfo.GameConfId == 2)
			{
				gameFunctionType = GameFunctionType.GameFunctionType_TearlessGateContent2;
			}
			FunctionDescUITask.StartTask(gameFunctionType);
		});
		m_tipFatigueV.SetActiveSafely(_1: false);
		m_rewardPool.Setup(m_rewardItem, m_reward);
		m_clickAreaButton.onClick.AddListener(OnSkipClick);
	}

	private void AddGridCtrl(GameObject _1, int _1, int _1)
	{
		FlopGameGridUIController flopGameGridUIController = GameObjectUtility.AddControllerToGameObject<FlopGameGridUIController>(_1);
		flopGameGridUIController.Init(m_item.gameObject, m_item2.gameObject, m_itemDoor.gameObject, m_itemDoorRed.gameObject, m_itemDoorOrange.gameObject, m_itemDummy, _1, _1);
		m_gridCtrlLst.Add(flopGameGridUIController);
	}

	private void EffectTipCtrlOnEventOnBuffClick(BagItem _1)
	{
		if (m_itemBufCtrl.gameObject.activeSelf)
		{
			m_itemBufCtrl.HideView();
		}
		else
		{
			m_itemBufCtrl.ShowView(_1);
		}
	}

	private void OnItemClick(FlopGameLeftBagItemUIController _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}

	private void OnFaBaoItemClick(FlopGameLeftFaBaoItemUIController _1)
	{
		if (EventOnFaBaoItemClick != null)
		{
			EventOnFaBaoItemClick(_1);
		}
	}

	private void OnLongClick(BagItem _1)
	{
		m_itemTipCtrl.ShowView(_1);
	}

	private void OnItemLongEnd(BagItem _1)
	{
		m_itemTipCtrl.Hide();
	}

	private void OnFaBaoLongClick(ConfigDataTearlessGateFaBaoFacultyInfo _1)
	{
		m_faBaoItemTipCtrl.ShowView(_1);
	}

	private void OnFaBaoLongEnd(ConfigDataTearlessGateFaBaoFacultyInfo _1)
	{
		m_faBaoItemTipCtrl.Hide();
	}

	private void UpdateTitle()
	{
		if (m_context.m_levelInfo == null || m_context.m_levelInfo.LevelConfId == 0)
		{
			Debug.LogError("In UpdateTitle, get title error !!!!");
			return;
		}
		ConfigDataTearlessGateLevelInfo configDataTearlessGateLevelInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelInfo(m_context.m_levelInfo.LevelConfId);
		m_textLayerNum.text = ConfigDataUtils._0024kGb(configDataTearlessGateLevelInfo.NameStrKey);
		m_fatigueValueNun.text = m_context.m_gateGameInfo.FatigueValue + "/" + m_context.m_gateGameInfo.MaxFatigueValue;
		m_fatigueValueImg.fillAmount = (float)m_context.m_gateGameInfo.FatigueValue / (float)m_context.m_gateGameInfo.MaxFatigueValue;
		m_fatigueValueImg.color = ((m_context.m_gateGameInfo.FatigueValue <= ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_TearlessGateFatigueValueChg)) ? m_redColor : Color.yellow);
		if (m_context.m_gateGameInfo != null && m_context.m_gateGameInfo.StatInfo != null)
		{
			int num = m_context.m_gateGameInfo.StatInfo._0024nMb(TearlessGateStatType.AddItem, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint));
			m_pointNumText.text = num.ToString();
		}
		else
		{
			Debug.LogError("weekly Score is null");
		}
	}

	private void UpdateBg()
	{
		if (m_bgObj == null)
		{
			string text = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithBGImage1.0Prefab.prefab";
			if (m_context.m_gateGameInfo.GameConfId == 2)
			{
				text = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithBGImage2.0Prefab.prefab";
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(text);
			m_bgObj = GameObjectUtility.CreateObject(asset, m_bGImageDummy.transform);
		}
		if (m_context.ConfTearlessGateLevelInfo != null && !string.IsNullOrEmpty(m_context.ConfTearlessGateLevelInfo.Bg))
		{
			Image image = UIUtility.FindChildComponent<Image>(m_bgObj, "Image/ImageZhongJing");
			if (image != null)
			{
				image.sprite = AssetUtility.GetSprite(m_context.ConfTearlessGateLevelInfo.Bg);
			}
		}
	}

	private void OnSkipClick()
	{
		m_context.m_flopGameSkip = !m_context.m_flopGameSkip;
		LocalUserConfig.Instance.Data.m_flopSkipDialgue = m_context.m_flopGameSkip;
		LocalUserConfig.Instance.Save();
		UpdateSkipState();
	}

	private void UpdateSkipState()
	{
		if (m_skipButtonCtrl.gameObject.activeSelf)
		{
			m_skipButtonCtrl.SetToUIStateExtra(m_context.m_flopGameSkip ? "Select" : "Unselect");
		}
	}

	private void ShowFatigueDesc()
	{
		m_tipFatigueV.SetToUIStateExtra("Show");
		int fatigueRuleGroup = m_context.ConfTearlessGateGameInfo.FatigueRuleGroup;
		string text = string.Empty;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFatigueRuleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFatigueRuleInfo())
		{
			if (item.Value.Group == fatigueRuleGroup && item.Value.FatigueValue == m_context.m_gateGameInfo.FatigueValue)
			{
				text = ConfigDataUtils._0024kGb(item.Value.DescStrKey);
				break;
			}
		}
		m_tipFatigueDesc.text = text;
	}

	private void HideFatigueDesc()
	{
		m_tipFatigueV.SetToUIStateExtra("Close");
	}
}
