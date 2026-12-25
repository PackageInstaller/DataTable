using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingGameAchievementUIController : UIControllerBase
{
	private GameObjectPool<CommonAchievementItemUIController> m_achievementCtrlPool = new GameObjectPool<CommonAchievementItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Detail/ScrollView/Viewport/Content/MissionItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_missionItem;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	public event Action<int> EventOnRewardBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CommonAchievementItemUIController>(m_missionItem).InitController();
		m_achievementCtrlPool.Setup(m_missionItem, m_content);
		m_missionItem.SetActiveSafely(p2: false);
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<ILBGamePlayerProcessingMissionBase> p1, List<ConfigDataMissionInfo> p2)
	{
		p1.Sort(Compare);
		m_achievementCtrlPool.Deactive();
		foreach (ILBGamePlayerProcessingMissionBase mission in p1)
		{
			CommonAchievementItemUIController commonAchievementItemUIController = m_achievementCtrlPool.Allocate();
			commonAchievementItemUIController.RemoveReceiveButtonListener();
			commonAchievementItemUIController.AddReceiveButtonListener(() =>
			{
				if (EventOnRewardBtnClicked != null)
				{
					EventOnRewardBtnClicked(mission._0024Hje());
				}
			});
			commonAchievementItemUIController.UpdateView(mission);
		}
		p2.Sort(Compare);
		foreach (ConfigDataMissionInfo missionCfg in p2)
		{
			CommonAchievementItemUIController commonAchievementItemUIController2 = m_achievementCtrlPool.Allocate();
			commonAchievementItemUIController2.RemoveReceiveButtonListener();
			commonAchievementItemUIController2.AddReceiveButtonListener(() =>
			{
				if (EventOnRewardBtnClicked != null)
				{
					EventOnRewardBtnClicked(missionCfg.ID);
				}
			});
			commonAchievementItemUIController2.UpdateView(missionCfg);
		}
	}

	private int Compare(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
		ConfigDataMissionInfo configDataMissionInfo2 = p2._0024Gje();
		bool flag = p1._0024ije();
		bool flag2 = p2._0024ije();
		if ((flag & flag2) || (!flag && !flag2))
		{
			return configDataMissionInfo.SortId - configDataMissionInfo2.SortId;
		}
		if (p1._0024ije())
		{
			return -1;
		}
		if (p2._0024ije())
		{
			return 1;
		}
		return 0;
	}

	private int Compare(ConfigDataMissionInfo p1, ConfigDataMissionInfo p2)
	{
		return p1.SortId - p2.SortId;
	}
}
