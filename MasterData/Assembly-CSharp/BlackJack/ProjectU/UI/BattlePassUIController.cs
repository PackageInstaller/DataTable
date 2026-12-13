using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassUIController : UIControllerBase
{
	private int m_curLevel;

	private int m_curRewardCheckLevel;

	private int m_battlePassId;

	private ConfigDataBattlePassInfo m_battlePassInfo;

	private int m_maxLevel;

	private bool m_isPreviewHightLevel;

	private BattlePassOverviewRewardItemUIController m_rewardPreviewCtrl;

	private BattlePassRewardIconUIController m_normalRewardIconCtrl;

	private BattlePassRewardIconUIController m_premiumRewardIconCtrl;

	private List<ConfigDataBattlePassLevelInfo> m_levelInfoList = new List<ConfigDataBattlePassLevelInfo>();

	private const string RewardItemPoolName = "BattlePassRewardItem";

	[AutoBind("./MidRoot/LevelScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./MidRoot/LevelScrollView/Viewport/LevelGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemPrefab;

	[AutoBind("./MidRoot/LevelScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_scrollRect;

	[AutoBind("./MidRoot/LevelScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./MidRoot/RewardGroup/NormalReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalRewardIconRoot;

	[AutoBind("./MidRoot/RewardGroup/PremiumReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_premiumRewardIconRoot;

	[AutoBind("./MidRoot/LevelGroupPreview", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardCheckItemPrefab;

	[AutoBind("./MidRoot/Bg6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardCheckBackGround;

	[AutoBind("./DownRoot/Tips/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTimeText;

	[AutoBind("./TopRoot/LevelText/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curLevelText;

	[AutoBind("./TopRoot/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expText;

	[AutoBind("./TopRoot/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_expFillImage;

	[AutoBind("./TopRoot/LevelBuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyLevelButton;

	[AutoBind("./RightButton/MissionButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_showMissionPanelButton;

	[AutoBind("./DownRoot/ActivateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activeButton;

	[AutoBind("./DownRoot/ActivateButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeButtonStateCtrl;

	[AutoBind("./DownRoot/AllGetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getRewardButton;

	[AutoBind("./DownRoot/AllGetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getRewardButtonStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./TopRoot/Experience/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expProgressText;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<UIControllerBase> EventOnRewardIconClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemPrefab.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_rewardItemPrefab);
		GameObjectUtility.AddControllerToGameObject<BattlePassOverviewRewardItemUIController>(m_rewardItemPrefab);
		m_easyObjectPool.GetPoolInfoByName("BattlePassRewardItem").prefab = m_rewardItemPrefab;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_rewardCheckItemPrefab);
		m_rewardPreviewCtrl = GameObjectUtility.AddControllerToGameObject<BattlePassOverviewRewardItemUIController>(m_rewardCheckItemPrefab);
		m_rewardPreviewCtrl.Init();
		m_normalRewardIconCtrl = GameObjectUtility.AddControllerToGameObject<BattlePassRewardIconUIController>(m_normalRewardIconRoot);
		m_premiumRewardIconCtrl = GameObjectUtility.AddControllerToGameObject<BattlePassRewardIconUIController>(m_premiumRewardIconRoot);
		m_premiumRewardIconCtrl.EventOnButtonClick += OnRewardIconClick;
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("BattlePassRewardItem" != _1))
		{
			BattlePassOverviewRewardItemUIController component = _1.GetComponent<BattlePassOverviewRewardItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
		}
	}

	public UIProcess GetShowOrHideUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtl, m_isPreviewHightLevel ? "NormalShow" : "ShowHighLevel", false, true));
	}

	public UIProcess GetButtonGroupShowUIProcess()
	{
		BattlePassUtil.GetCurBattlePassId();
		bool flag = BattlePassUtil.CanGetRewardButtonShow(out var _);
		bool flag2 = BattlePassUtil.IsActiveButtonShow();
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel);
		if (flag)
		{
			commonUIStateEffectProcess.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_getRewardButtonStateCtrl, "ShowAni", false, true)));
		}
		if (flag2)
		{
			commonUIStateEffectProcess.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_activeButtonStateCtrl, "ShowAni", false, true)));
		}
		return commonUIStateEffectProcess;
	}

	public void UpdatePanel(int _1, int _1, int _1, List<ConfigDataBattlePassLevelInfo> _1, bool _1)
	{
		m_battlePassId = _1;
		m_battlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(m_battlePassId);
		m_maxLevel = _1.get_Item(_1.Count - 1).Level;
		UpdateLevel(_1, _1, _1, _1);
		UpdateRemainTime();
		UpdateRewardList(_1, _1, _1);
		UpdateButtonGroup(m_battlePassInfo.LevelMax, _1);
		UpdateRewardPreview(_1: true);
		m_expProgressText.text = BattlePassUtil.GetBattlePassWeekExpGetProgressStr();
	}

	private void UpdateLevel(int _1, int _1, int _1, List<ConfigDataBattlePassLevelInfo> _1)
	{
		if (_1 < m_maxLevel)
		{
			ConfigDataBattlePassLevelInfo configDataBattlePassLevelInfo = _1.get_Item(_1);
			if (configDataBattlePassLevelInfo != null)
			{
				m_curLevelText.text = _1.ToString();
				m_expText.text = $"{_1}/{configDataBattlePassLevelInfo.Exp}";
				m_expFillImage.normalizedValue = (float)_1 * 1f / (float)configDataBattlePassLevelInfo.Exp;
			}
		}
		else
		{
			ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1);
			m_curLevelText.text = _1.ToString();
			m_expText.text = $"{_1}/{configDataBattlePassInfo.ExtraExp}";
			m_expFillImage.normalizedValue = (float)_1 * 1f / (float)configDataBattlePassInfo.ExtraExp;
		}
	}

	private void UpdateRemainTime()
	{
		TimeSpan timeSpan = PlayerContext.GamePlayer._0024eTD(m_battlePassInfo.ActivityId)._0024gCe() - PlayerContext.GetCurrServerTime();
		m_remainTimeText.text = BattlePassUtil.TimeSpanToString(timeSpan);
	}

	private void UpdateButtonGroup(int _1, int _1)
	{
		bool flag = BattlePassUtil.CanGetRewardButtonShow(out var _);
		bool flag2 = BattlePassUtil.IsActiveButtonShow();
		m_getRewardButtonStateCtrl.SetToUIStateExtra(flag ? "Displayed" : "NotDisplay");
		m_activeButtonStateCtrl.SetToUIStateExtra(flag2 ? "Displayed" : "NotDisplay");
		m_buyLevelButton.SetActiveSafely(_1 < _1);
	}

	private void UpdateRewardList(int _1, List<ConfigDataBattlePassLevelInfo> _1, bool _1)
	{
		m_levelInfoList.Clear();
		m_levelInfoList.AddRange(_1);
		m_curLevel = _1;
		ConfigDataBattlePassActivationShowInfo configDataBattlePassActivationShowInfo = (BattlePassUtil.IsAdvancePassActivated(m_battlePassId) ? ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(m_battlePassInfo.AdvanceActivationShowID) : ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(m_battlePassInfo.NormalActivationShowID));
		m_normalRewardIconCtrl.UpdateIcon(m_battlePassInfo.NameStrKey, m_battlePassInfo.FreeActivationIcon);
		if (configDataBattlePassActivationShowInfo != null)
		{
			m_premiumRewardIconCtrl.UpdateIcon(configDataBattlePassActivationShowInfo.NameStrKey, configDataBattlePassActivationShowInfo.Icon, !PlayerContext.GamePlayer._0024RED());
		}
		int num = (_1 ? Math.Min(Math.Max(0, _1 - 2), m_levelInfoList.Count - 5) : m_scrollRect.StartItemIndex);
		m_scrollRect.totalCount = m_levelInfoList.Count - 1;
		m_scrollRect.RefillCells(num, _1);
	}

	public void UpdateRewardPreview(bool _1 = false)
	{
		BattlePassOverviewRewardItemUIController[] componentsInChildren = m_content.GetComponentsInChildren<BattlePassOverviewRewardItemUIController>();
		if (componentsInChildren.Length == 0)
		{
			return;
		}
		BattlePassOverviewRewardItemUIController battlePassOverviewRewardItemUIController = componentsInChildren[0];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (battlePassOverviewRewardItemUIController.GetIndex() < componentsInChildren[i].GetIndex())
			{
				battlePassOverviewRewardItemUIController = componentsInChildren[i];
			}
		}
		int nextRewardCheckLevel = GetNextRewardCheckLevel(battlePassOverviewRewardItemUIController.Level, m_maxLevel);
		if (m_curRewardCheckLevel != nextRewardCheckLevel || _1)
		{
			m_curRewardCheckLevel = nextRewardCheckLevel;
			if (battlePassOverviewRewardItemUIController.Level < m_maxLevel)
			{
				m_rewardCheckBackGround.SetActiveSafely(_1: true);
				m_rewardPreviewCtrl.SetActiveSafely(_1: true);
				m_rewardPreviewCtrl.UpdateItem(0, 0, m_battlePassId, m_curLevel, m_levelInfoList.get_Item(m_curRewardCheckLevel), _1: true);
				m_isPreviewHightLevel = false;
			}
			else
			{
				m_rewardPreviewCtrl.SetActiveSafely(_1: true);
				m_rewardPreviewCtrl.UpdateExtraReward(0, m_curLevel, m_maxLevel, m_battlePassId, m_battlePassInfo.ExtraNormalReward, m_battlePassInfo.ExtraAdvanceReward);
				m_rewardCheckBackGround.SetActiveSafely(_1: false);
				m_isPreviewHightLevel = true;
			}
		}
	}

	private int GetNextRewardCheckLevel(int _1, int _1)
	{
		if (_1 >= _1)
		{
			return int.MaxValue;
		}
		if (m_levelInfoList.Count > _1 && _1 > 0)
		{
			return m_levelInfoList.get_Item(_1).NextPreviewLevel;
		}
		return 0;
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		BattlePassOverviewRewardItemUIController battlePassOverviewRewardItemUIController = _1 as BattlePassOverviewRewardItemUIController;
		if (!(battlePassOverviewRewardItemUIController == null))
		{
			int index = battlePassOverviewRewardItemUIController.GetIndex();
			battlePassOverviewRewardItemUIController.UpdateItem(battlePassOverviewRewardItemUIController.GetIndex(), m_maxLevel, m_battlePassId, m_curLevel, m_levelInfoList.get_Item(index + 1));
		}
	}

	private void OnRewardIconClick(UIControllerBase _1)
	{
		if (EventOnRewardIconClick != null)
		{
			EventOnRewardIconClick(_1);
		}
	}
}
