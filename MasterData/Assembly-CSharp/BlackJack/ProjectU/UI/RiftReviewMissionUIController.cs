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
		m_missionItem.SetActiveSafely(p2: false);
		m_onceTakeButton.SetActiveSafely(p2: false);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<ConfigDataMissionInfo> p1, MissionType p2 = MissionType.MissionType_RiftReview)
	{
		MissionType = p2;
		p1.Sort(Compare);
		m_achievementCtrlPool.Deactive();
		foreach (ConfigDataMissionInfo item in p1)
		{
			RiftReviewMissionItemUIController riftReviewMissionItemUIController = m_achievementCtrlPool.Allocate();
			riftReviewMissionItemUIController.UpdateView(item);
			riftReviewMissionItemUIController.SetButtonClickListener("m_receiveButton", OnRewardButtonClick);
		}
	}

	public void ShowOnceTakeButton(bool p1 = true)
	{
		m_onceTakeButton.SetActiveSafely(p1);
	}

	private int Compare(ConfigDataMissionInfo p1, ConfigDataMissionInfo p2)
	{
		if (p1.m_missionState == p2.m_missionState)
		{
			return p1.SortId - p2.SortId;
		}
		return p1.m_missionState - p2.m_missionState;
	}

	private void OnRewardButtonClick(UIControllerBase p1)
	{
		RiftReviewMissionItemUIController riftReviewMissionItemUIController = p1 as RiftReviewMissionItemUIController;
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
