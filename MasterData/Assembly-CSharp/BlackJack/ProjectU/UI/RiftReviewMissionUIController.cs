using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewMissionUIController : UIControllerBase
{
	private GameObjectPool<RiftReviewMissionItemUIController> m_achievementCtrlPool = new GameObjectPool<RiftReviewMissionItemUIController>();

	[Header("主UI状态控制器")]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Detail/ScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ScrollView/ViewPort/Content/MissionItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItem;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/GetAllRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_onceTakeButton;

	public MissionType MissionType { get; private set; }

	public event Action<int> EventOnRewardBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_achievementCtrlPool.Setup(m_missionItem, m_content.gameObject);
		m_missionItem.SetActiveSafely(_1: false);
		m_onceTakeButton.SetActiveSafely(_1: false);
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<ConfigDataMissionInfo> _1, MissionType _1 = MissionType.MissionType_RiftReview)
	{
		MissionType = _1;
		_1.Sort(Compare);
		m_achievementCtrlPool.Deactive();
		foreach (ConfigDataMissionInfo item in _1)
		{
			RiftReviewMissionItemUIController riftReviewMissionItemUIController = m_achievementCtrlPool.Allocate();
			riftReviewMissionItemUIController.UpdateView(item);
			riftReviewMissionItemUIController.SetButtonClickListener("m_receiveButton", OnRewardButtonClick);
		}
	}

	public void ShowOnceTakeButton(bool _1 = true)
	{
		m_onceTakeButton.SetActiveSafely(_1);
	}

	private int Compare(ConfigDataMissionInfo _1, ConfigDataMissionInfo _1)
	{
		if (_1.m_missionState == _1.m_missionState)
		{
			return _1.SortId - _1.SortId;
		}
		return _1.m_missionState - _1.m_missionState;
	}

	private void OnRewardButtonClick(UIControllerBase _1)
	{
		RiftReviewMissionItemUIController riftReviewMissionItemUIController = _1 as RiftReviewMissionItemUIController;
		if (riftReviewMissionItemUIController.GetMissionState() != MissionStateEnum.IsCompleted)
		{
			int missionID = riftReviewMissionItemUIController.GetMissionID();
			if (EventOnRewardBtnClicked != null)
			{
				EventOnRewardBtnClicked(missionID);
			}
		}
	}
}
