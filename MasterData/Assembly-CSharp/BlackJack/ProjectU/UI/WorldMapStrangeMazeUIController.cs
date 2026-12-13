using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMapStrangeMazeUIController : UIControllerBase
{
	public List<CurrencyItemUIController> m_itemList = new List<CurrencyItemUIController>();

	private CommonCurrencyItemsUIController m_currencyCtrl;

	private StrangeMazeMissonUIController m_missonUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./BossGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./ChestGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chestGroup;

	[AutoBind("./ChestGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chestText;

	[AutoBind("./Margin/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shopButton;

	[AutoBind("./Margin/BossButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossButton;

	[AutoBind("./Margin/BossButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_bossRedPoint;

	[AutoBind("./Margin/ShopButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_shopRedMark;

	[AutoBind("./Margin/TipsGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bossGroup;

	[AutoBind("./Margin/TipsGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipsGroup2;

	[AutoBind("./Margin/TipsGroup1/BossRefreshText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossRefreshText;

	[AutoBind("./Margin/TipsGroup2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Margin/MissionButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_missionButton;

	[AutoBind("./MissionPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionPanel;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_currencyGroup;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public ConfigDataWorldMapInfo WorldMapInfo { get; private set; }

	public event Action EventOnShop;

	public event Action EventOnBack;

	public event Action EventOnBoss;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataWorldMapInfo _1)
	{
		WorldMapInfo = _1;
		UpdateMonsterAndBoxNum();
		UpdateEvent();
		StrangeMazeUtil.UpdateStrangeMazeMission();
		UpdateRedPoint();
		m_missonUICtrl.Hide();
		m_currencyCtrl.Refresh();
	}

	public void ShowOrHidePanel(bool _1)
	{
		m_panelState.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackCb);
		m_shopButton.onClick.AddListener(OnShopCb);
		m_missionButton.onClick.AddListener(OnMissionCb);
		m_bossButton.onClick.AddListener(OnBossCb);
		m_missonUICtrl = GameObjectUtility.AddControllerToGameObject<StrangeMazeMissonUIController>(m_missionPanel);
		ConfigDataStrangeMazeInfo strangeMazeConf = StrangeMazeUtil.GetStrangeMazeConf();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyGroup.gameObject);
		m_currencyCtrl.Init(4, strangeMazeConf.ShowItems);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void SetBelongUITask(UITaskBase _1)
	{
	}

	public void UpdateMonsterAndBoxNum()
	{
		int  = 0;
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		WorldMapUtil.GetMapGroupEventAndMonsterCount(WorldMapInfo.ID, ref , ref _2, ref _3, ref _4);
		string text = _2 + "/" + ;
		string text2 = _4 + "/" + _3;
		Color color = new Color(0.4666f, 0.949f, 0.675f);
		m_bossText.text = UIUtility.AddColorTag(text.ToString(), ( == _2) ? color : Color.white);
		m_chestText.text = UIUtility.AddColorTag(text2.ToString(), (_3 == _4) ? color : Color.white);
	}

	public void UpdateEvent()
	{
		m_bossGroup.SetActiveSafely(_1: false);
		m_tipsGroup2.SetActiveSafely(_1: false);
		ConfigDataStrangeMazeInfo strangeMazeConf = StrangeMazeUtil.GetStrangeMazeConf();
		RepeatedField<IntPair> unLockedEvents = strangeMazeConf.UnLockedEvents;
		int num = 0;
		foreach (IntPair item in unLockedEvents)
		{
			if (m_playerContext.GamePlayer._0024LrD(item.Key, item.Value))
			{
				num++;
			}
		}
		m_valueText.text = num + "/" + unLockedEvents.Count;
		DateTime dateTime = m_playerContext.GamePlayer._0024Jpd();
		int bossEventGroupId = strangeMazeConf.BossEventGroupId;
		ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventGroupInfo(bossEventGroupId);
		if (configDataWayPointEventGroupInfo == null)
		{
			return;
		}
		foreach (WayAndEventId item2 in strangeMazeConf.BossNormalEventInfo)
		{
			IPointNode pointNode = m_playerContext.GamePlayer._0024RrD(item2.WayPointId);
			if (pointNode != null && pointNode._0024gFE(item2.EventId) != null)
			{
				pointNode._0024gFE(item2.EventId)._0024TfE(0);
			}
		}
		int num2 = m_playerContext.GamePlayer._0024TYd(bossEventGroupId);
		_ = 0;
		m_bossRefreshText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_StriangeMazeTip1), num2 + "/" + configDataWayPointEventGroupInfo.DailyTimesLimit);
		ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024eTD(strangeMazeConf.ActivityId);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024iCe(dateTime) && !iLBOperationalActivityBase._0024ICe(dateTime))
		{
			m_tipsGroup2.SetActiveSafely(_1: false);
			m_bossRefreshText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_EventReviewTip3);
		}
	}

	private void UpdateRedPoint()
	{
		ConfigDataStrangeMazeInfo strangeMazeConf = StrangeMazeUtil.GetStrangeMazeConf();
		if (strangeMazeConf != null)
		{
			m_shopRedMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(strangeMazeConf.ActivityId));
		}
		else
		{
			m_shopRedMark.SetActiveSafely(_1: false);
		}
		XianJianChallengeUtils.UpdateChallengeRedPoint();
		m_bossRedPoint._0024cpb();
	}

	private void OnBackCb()
	{
		if (EventOnBack != null)
		{
			EventOnBack();
		}
	}

	private void OnShopCb()
	{
		if (EventOnShop != null)
		{
			EventOnShop();
		}
	}

	private void OnMissionCb()
	{
		if (!StrangeMazeUtil.IsNewYearOpen())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else
		{
			m_missonUICtrl.UpdateView();
		}
	}

	private void OnBossCb()
	{
		if (EventOnBoss != null)
		{
			EventOnBoss();
		}
	}
}
