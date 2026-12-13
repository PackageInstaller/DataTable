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
		m_missionItem.SetActiveSafely(_1: false);
	}

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<ILBGamePlayerProcessingMissionBase> _1, List<ConfigDataMissionInfo> _1)
	{
		_1.Sort(Compare);
		m_achievementCtrlPool.Deactive();
		foreach (ILBGamePlayerProcessingMissionBase mission in _1)
		{
			CommonAchievementItemUIController commonAchievementItemUIController = m_achievementCtrlPool.Allocate();
			commonAchievementItemUIController.RemoveReceiveButtonListener();
			commonAchievementItemUIController.AddReceiveButtonListener(() =>
			{
				if (EventOnRewardBtnClicked != null)
				{
					EventOnRewardBtnClicked(mission._0024SHe());
				}
			});
			commonAchievementItemUIController.UpdateView(mission);
		}
		_1.Sort(Compare);
		foreach (ConfigDataMissionInfo missionCfg in _1)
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

	private int Compare(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		ConfigDataMissionInfo configDataMissionInfo = _1._0024RHe();
		ConfigDataMissionInfo configDataMissionInfo2 = _1._0024RHe();
		bool flag = _1._0024tHe();
		bool flag2 = _1._0024tHe();
		if ((flag & flag2) || (!flag && !flag2))
		{
			return configDataMissionInfo.SortId - configDataMissionInfo2.SortId;
		}
		if (_1._0024tHe())
		{
			return -1;
		}
		if (_1._0024tHe())
		{
			return 1;
		}
		return 0;
	}

	private int Compare(ConfigDataMissionInfo _1, ConfigDataMissionInfo _1)
	{
		return _1.SortId - _1.SortId;
	}
}
