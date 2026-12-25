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

public class SixXuanXuTaskUIController : UIControllerBase
{
	private bool m_isUpdatingToggle;

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissionList = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private readonly List<ILBGamePlayerProcessingMissionBase> m_emptyProcessingMissionList = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ConfigDataMissionInfo> m_emptyCompletedMissionList = new List<ConfigDataMissionInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/BGImages/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleGroupRoot;

	[AutoBind("./Detail/BGImages/ToggleGrayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleGrayGroupRoot;

	[AutoBind("./Detail/BGImages/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_limitedToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/Item1/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitedRedPoint;

	[AutoBind("./Detail/BGImages/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_permanentToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/Item2/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_permanentRedPoint;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/Desc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitTimeRoot;

	[AutoBind("./Detail/Desc/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitTimeText;

	public event Action<SixXuanXuTaskTabType> EventOnTabChanged;

	public event Action<int> EventOnGetRewardButtonClick;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitMissionItemPool();
		m_limitedToggle.onValueChanged.AddListener(OnLimitedToggleValueChanged);
		m_permanentToggle.onValueChanged.AddListener(OnPermanentToggleValueChanged);
	}

	public override void Clear()
	{
		m_limitedToggle.onValueChanged.RemoveListener(OnLimitedToggleValueChanged);
		m_permanentToggle.onValueChanged.RemoveListener(OnPermanentToggleValueChanged);
		if (m_easyObjectPool != null)
		{
			m_easyObjectPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
		}
		EventOnTabChanged = null;
		EventOnGetRewardButtonClick = null;
		base.Clear();
	}

	public void UpdateTabView(ConfigDataSixXuanXuEntryInfo p1)
	{
		m_toggleGroupRoot.SetActiveSafely(p2: false);
		m_toggleGrayGroupRoot.SetActiveSafely(p2: false);
		m_limitedRedPoint.SetActiveSafely(p2: false);
		m_permanentRedPoint.SetActiveSafely(p2: false);
		m_limitTimeRoot.SetActiveSafely(p2: false);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1.ActivityId);
		if (activityInfo != null)
		{
			m_limitTimeRoot.SetActiveSafely(p2: true);
			TimeSpan p2 = activityInfo._0024Hke() - GameStaticVar.playerContext.GetCurrServerTime();
			string p3 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalActivityRemainTime), UIUtility.TimeSpanToString3(p2, "0"));
			m_limitTimeText.SetTextSafely(p3);
		}
	}

	public void UpdateMissionList(List<ILBGamePlayerProcessingMissionBase> p1, List<ConfigDataMissionInfo> p2, bool p3)
	{
		m_processingMissionList = p1 ?? m_emptyProcessingMissionList;
		m_completedMissionList = p2 ?? m_emptyCompletedMissionList;
		int totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.totalCount = totalCount;
		m_scrollRect.RefillCells((!p3) ? m_scrollRect.StartItemIndex : 0, p3);
	}

	private void InitMissionItemPool()
	{
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_easyObjectPool.poolInfo[0].prefab.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(p2);
		CommonActivityAchievementItemUIController commonActivityAchievementItemUIController = GameObjectUtility.AddControllerToGameObject<CommonActivityAchievementItemUIController>(p2);
		commonActivityAchievementItemUIController.Init(p1: false);
		commonActivityAchievementItemUIController.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
		commonActivityAchievementItemUIController.RegisterItemNeedFillEvent(OnMissionItemFill);
	}

	private void OnMissionItemFill(UIControllerBase p1)
	{
		CommonActivityAchievementItemUIController commonActivityAchievementItemUIController = p1 as CommonActivityAchievementItemUIController;
		if (commonActivityAchievementItemUIController == null)
		{
			return;
		}
		int index = commonActivityAchievementItemUIController.GetIndex();
		int count = m_processingMissionList.Count;
		if (index < count)
		{
			commonActivityAchievementItemUIController.UpdateItem(m_processingMissionList.get_Item(index));
			return;
		}
		int num = index - count;
		if (num >= 0 && num < m_completedMissionList.Count)
		{
			commonActivityAchievementItemUIController.UpdateItem(m_completedMissionList.get_Item(num));
		}
	}

	private void SetToggleOn(ToggleEx p1, bool p2)
	{
		p1.SetIsOn(p2);
		p1.isOn = p2;
	}

	private void OnLimitedToggleValueChanged(bool p1)
	{
		if (!m_isUpdatingToggle && p1 && EventOnTabChanged != null)
		{
			EventOnTabChanged(SixXuanXuTaskTabType.Limited);
		}
	}

	private void OnPermanentToggleValueChanged(bool p1)
	{
		if (!m_isUpdatingToggle && p1 && EventOnTabChanged != null)
		{
			EventOnTabChanged(SixXuanXuTaskTabType.Permanent);
		}
	}

	private void OnGetRewardButtonClick(int p1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(p1);
		}
	}
}
