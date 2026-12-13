using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointCancelUIController : UIControllerBase
{
	private int m_addExp;

	private AppointInfo m_appointInfo;

	private ConfigDataAppointInfo m_appointConf;

	private DateTime m_endTime;

	private int m_totalRound;

	protected int m_originLv;

	protected int m_originExp;

	private GameObjectPool<AppointCancelRewardItemUICtrl> m_itemCtrls = new GameObjectPool<AppointCancelRewardItemUICtrl>();

	private List<AppointCancelRewardItemUICtrl> m_itemCtrlList = new List<AppointCancelRewardItemUICtrl>();

	public AppointTitleUIController m_currencyUICtrl;

	private List<BagItem> m_highReward = new List<BagItem>();

	private List<BagItem> m_norReward = new List<BagItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./ContentGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countsGroup;

	[AutoBind("./ContentGroup/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./ContentGroup/Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./ContentGroup/Detail/PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pasteButton;

	[AutoBind("./ContentGroup/Detail/ProgressGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./ContentGroup/Detail/ProgressGroup/WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_expProgressBar;

	[AutoBind("./ContentGroup/Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./ContentGroup/Detail/ProgressGroup/WinPointGroup/Text02 (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curProgeress;

	[AutoBind("./ContentGroup/Detail/ProgressGroup/WinPointGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalProgress;

	[AutoBind("./ContentGroup/Detail/ExperienceGroup/WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelProgress;

	[AutoBind("./ContentGroup/Detail/ExperienceGroup/WinPointGroup/Text02 (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvText;

	[AutoBind("./ContentGroup/Detail/ExperienceGroup/WinPointGroup/Text02 (3)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addExpTxt;

	[AutoBind("./ContentGroup/Detail/ScrollView/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_item;

	[AutoBind("./ContentGroup/Detail/SureButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sureButton;

	[AutoBind("./ContentGroup/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./ContentGroup/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./ContentGroup/Detail/ScrollView/EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_emptyGroup;

	[AutoBind("./ContentGroup/Detail/ProgressGroup/WinPointGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_winPointGroup;

	public ConfigDataAppointInfo ConfAppoint
	{
		get
		{
			if (m_appointConf == null || m_appointConf.ID != m_appointInfo.AppointInfoId)
			{
				m_appointConf = ConfigDataLoader.Instance.GetConfigDataAppointInfo(m_appointInfo.AppointInfoId);
			}
			return m_appointConf;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(AppointInfo _1)
	{
		m_appointInfo = _1;
		if (m_appointInfo == null || m_appointInfo.AppointInfoId == 0)
		{
			Debug.LogWarning("In UpdatePanel appoint is null or full ");
			return;
		}
		m_currencyUICtrl.ShowTitle();
		ShowTitle();
		InitReward();
		ShowReward();
		m_sureButton.SetActiveSafely(m_appointInfo.State == AppointState.Complete);
		m_pasteButton.SetActiveSafely(m_appointInfo.State != AppointState.Complete);
	}

	public void ShowFullPanel(List<BagItem> _1)
	{
		m_endTime = GameStaticVar.playerContext.GetCurrServerTime();
		ShowFullTitle();
		ShowReward();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyUICtrl = GameObjectUtility.AddControllerToGameObject<AppointTitleUIController>(m_countsGroup.gameObject);
		m_item.SetActiveSafely(_1: false);
		InitLoopScrollViewRect();
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AppointCancel);
		});
	}

	public void ShowReward(bool _1 = true)
	{
		m_loopScrollView.totalCount = m_highReward.Count + m_norReward.Count;
		m_loopScrollView.RefillCells();
		ResetScrollViewToTop();
	}

	private void InitReward()
	{
		m_highReward.Clear();
		m_norReward.Clear();
		foreach (AppointRewardInfo reward in m_appointInfo.RewardList)
		{
			if (reward.IsDailyReward)
			{
				m_highReward.AddRange(reward.Rewards);
				Debug.LogWarning("is high");
			}
			else
			{
				Debug.LogWarning("is normal ");
				m_norReward.AddRange(reward.Rewards);
			}
		}
		m_highReward = BagItemHelper._0024NKB(m_highReward);
		m_highReward.Sort(BagUtilty.BagItemRareCompare2);
		m_norReward = BagItemHelper._0024NKB(m_norReward);
		m_norReward.Sort(BagUtilty.BagItemRareCompare2);
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	private void InitLoopScrollViewRect()
	{
		m_listItemPool.GetPoolInfoByName("Item").prefab = m_item;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		AppointCancelRewardItemUICtrl appointCancelRewardItemUICtrl = GameObjectUtility.AddControllerToGameObject<AppointCancelRewardItemUICtrl>(_1);
		appointCancelRewardItemUICtrl.Init();
		appointCancelRewardItemUICtrl.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(appointCancelRewardItemUICtrl);
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		AppointCancelRewardItemUICtrl appointCancelRewardItemUICtrl = _1 as AppointCancelRewardItemUICtrl;
		if (appointCancelRewardItemUICtrl == null)
		{
			return;
		}
		int itemIndex = appointCancelRewardItemUICtrl.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_highReward.Count + m_norReward.Count)
		{
			BagItem valueSafely = m_highReward.GetValueSafely(itemIndex);
			if (valueSafely != null)
			{
				appointCancelRewardItemUICtrl.SetItemInfo(valueSafely, _1: true);
			}
			else if (m_norReward.GetValueSafely(itemIndex - m_highReward.Count) != null)
			{
				valueSafely = m_norReward.GetValueSafely(itemIndex - m_highReward.Count);
				appointCancelRewardItemUICtrl.SetItemInfo(valueSafely, _1: false);
			}
			appointCancelRewardItemUICtrl.SetActiveSafely(_1: true);
		}
		else
		{
			appointCancelRewardItemUICtrl.SetActiveSafely(_1: false);
		}
	}

	private void ShowTitle()
	{
		m_totalRound = m_appointInfo.TotalRound;
		m_originLv = m_appointInfo.OriginPlayerLevel;
		m_originExp = m_appointInfo.OriginPlayerExp;
		int completeRound = m_appointInfo.CompleteRound;
		float num = (float)completeRound / (float)m_appointInfo.TotalRound;
		if (m_appointInfo.State == AppointState.Complete)
		{
			num = (float)completeRound / (float)m_appointInfo.TotalRound;
		}
		Debug.LogError("leftRound is " + m_appointInfo.LeftRound + "  total round is " + m_appointInfo.TotalRound + "   m_appointInfo.complete Round is " + m_appointInfo.CompleteRound);
		m_expProgressBar.fillAmount = num;
		m_text1.text = ConfAppoint.Name;
		m_curProgeress.text = completeRound.ToString();
		m_totalProgress.text = "/" + m_appointInfo.TotalRound;
		m_lvText.text = GameStaticVar.gamePlayer._0024VdD().ToString();
		int num2 = m_appointConf.PlayerExp * completeRound;
		int differenceTotalExp = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, GameStaticVar.gamePlayer._0024wdD(), 0, m_appointInfo.OriginPlayerLevel, m_appointInfo.OriginPlayerExp);
		if (num2 > differenceTotalExp)
		{
			num2 = differenceTotalExp;
		}
		m_addExp = num2;
		m_addExpTxt.text = ((m_appointInfo.OriginPlayerLevel == 1) ? "0" : num2.ToString());
		m_levelProgress.fillAmount = (float)GameStaticVar.gamePlayer._0024WdD() / (float)GameStaticVar.gamePlayer._0024xdD();
		int num3 = m_appointInfo.LeftCompleteTimeSec + m_appointInfo.LeftRound * m_appointInfo.CompleteTimeSecPerRound;
		m_endTime = m_appointInfo.StartTime.AddSeconds(num3);
		m_emptyGroup.SetActiveSafely(_1: false);
		if (m_appointInfo.State == AppointState.Running && m_appointInfo.TotalRound - m_appointInfo.LeftRound == 1)
		{
			m_emptyGroup.SetActiveSafely(_1: true);
		}
		bool flag = GameStaticVar.gamePlayer._0024Wod().State == AppointState.Complete && num < 1f;
		m_winPointGroup.SetToUIStateExtra(flag ? "Stop" : "Common");
		ShowTimes();
	}

	public int ShowAddProgress(int _1, int _1)
	{
		m_lvText.text = GameStaticVar.gamePlayer._0024VdD().ToString();
		float num = (float)GameStaticVar.gamePlayer._0024WdD() / (float)GameStaticVar.gamePlayer._0024xdD();
		m_addExpTxt.text = m_addExp.ToString();
		if (m_addExp > 0)
		{
			int num2 = GameStaticVar.gamePlayer._0024VdD() - _1;
			StartCoroutine(UIUtility.AddProgressBar(m_levelProgress, m_levelProgress.fillAmount, num, num2, 0.2f));
			return num2;
		}
		return -1;
	}

	private void ShowFullTitle()
	{
		m_expProgressBar.fillAmount = 1f;
		m_lvText.text = GameStaticVar.gamePlayer._0024VdD().ToString();
		m_addExpTxt.text = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, GameStaticVar.gamePlayer._0024VdD(), GameStaticVar.gamePlayer._0024WdD(), m_originLv, m_originExp).ToString();
		m_levelProgress.fillAmount = (float)GameStaticVar.gamePlayer._0024WdD() / (float)GameStaticVar.gamePlayer._0024xdD();
		ShowTimes();
	}

	public void ShowTimes()
	{
		TimeSpan timeSpan = m_endTime - GameStaticVar.playerContext.GetCurrServerTime();
		if (timeSpan > TimeSpan.Zero)
		{
			m_timeText.text = UIUtility.TimeSpanToStringHMS(timeSpan);
		}
		else
		{
			m_timeText.text = UIUtility.TimeSpanToStringHMS(TimeSpan.Zero);
		}
	}
}
