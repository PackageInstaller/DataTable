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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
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

	public void UpdateTabView(ConfigDataSixXuanXuEntryInfo _1)
	{
		m_toggleGroupRoot.SetActiveSafely(_1: false);
		m_toggleGrayGroupRoot.SetActiveSafely(_1: false);
		m_limitedRedPoint.SetActiveSafely(_1: false);
		m_permanentRedPoint.SetActiveSafely(_1: false);
		m_limitTimeRoot.SetActiveSafely(_1: false);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1.ActivityId);
		if (activityInfo != null)
		{
			m_limitTimeRoot.SetActiveSafely(_1: true);
			TimeSpan timeSpan = activityInfo._0024SIe() - GameStaticVar.playerContext.GetCurrServerTime();
			string text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OperationalActivityRemainTime), UIUtility.TimeSpanToString3(timeSpan, "0"));
			m_limitTimeText.SetTextSafely(text);
		}
	}

	public void UpdateMissionList(List<ILBGamePlayerProcessingMissionBase> _1, List<ConfigDataMissionInfo> _1, bool _1)
	{
		m_processingMissionList = _1 ?? m_emptyProcessingMissionList;
		m_completedMissionList = _1 ?? m_emptyCompletedMissionList;
		int totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.totalCount = totalCount;
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
	}

	private void InitMissionItemPool()
	{
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_easyObjectPool.poolInfo[0].prefab.SetActiveSafely(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(_1);
		CommonActivityAchievementItemUIController commonActivityAchievementItemUIController = GameObjectUtility.AddControllerToGameObject<CommonActivityAchievementItemUIController>(_1);
		commonActivityAchievementItemUIController.Init(_1: false);
		commonActivityAchievementItemUIController.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
		commonActivityAchievementItemUIController.RegisterItemNeedFillEvent(OnMissionItemFill);
	}

	private void OnMissionItemFill(UIControllerBase _1)
	{
		CommonActivityAchievementItemUIController commonActivityAchievementItemUIController = _1 as CommonActivityAchievementItemUIController;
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

	private void SetToggleOn(ToggleEx _1, bool _1)
	{
		_1.SetIsOn(_1);
		_1.isOn = _1;
	}

	private void OnLimitedToggleValueChanged(bool _1)
	{
		if (!m_isUpdatingToggle && _1 && EventOnTabChanged != null)
		{
			EventOnTabChanged(SixXuanXuTaskTabType.Limited);
		}
	}

	private void OnPermanentToggleValueChanged(bool _1)
	{
		if (!m_isUpdatingToggle && _1 && EventOnTabChanged != null)
		{
			EventOnTabChanged(SixXuanXuTaskTabType.Permanent);
		}
	}

	private void OnGetRewardButtonClick(int _1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(_1);
		}
	}
}
