using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaAchievementUIController : UIControllerBase
{
	private readonly List<ILBGamePlayerProcessingMissionBase> m_completedMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ConfigDataMissionInfo> m_completedMissionInfos = new List<ConfigDataMissionInfo>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_showState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_pool;

	[AutoBind("./Detail/Prefab/AchievementItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_achievementItem;

	public event Action<int> EventOnGetMissionReward;

	public event Action EventOnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_blackBGButton", OnCloseButtonClick);
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		m_pool.EventOnPoolObjectCreated += OnItemPoolObjectCreated;
		m_pool.CreatePools();
		m_showState.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_completedMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
	}

	public void UpdateView(List<ILBGamePlayerProcessingMissionBase> p1, List<int> p2, MissionType p3 = MissionType.MissionType_None)
	{
		m_completedMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in p1)
		{
			if (item._0024ije() || !item._0024Gje().IsClientHide)
			{
				if (item._0024ije())
				{
					m_completedMissions.Add(item);
				}
				else
				{
					m_processingMissions.Add(item);
				}
			}
		}
		foreach (int item2 in p2)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo != null && (p3 == MissionType.MissionType_None || configDataMissionInfo.MissionType == p3))
			{
				m_completedMissionInfos.Add(configDataMissionInfo);
			}
		}
		m_scrollView.totalCount = m_completedMissions.Count + m_processingMissions.Count + m_completedMissionInfos.Count;
		m_scrollView.RefillCells();
		m_showState.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	private void OnItemPoolObjectCreated(string p1, GameObject p2)
	{
		ArenaAchievementItemUIController arenaAchievementItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaAchievementItemUIController>(p2);
		arenaAchievementItemUIController.Init();
		arenaAchievementItemUIController.RegisterItemNeedFillEvent(OnRankItemNeedFill);
		arenaAchievementItemUIController.RegisterItemClickEvent(EventOnGetReward);
	}

	private void OnRankItemNeedFill(UIControllerBase p1)
	{
		ArenaAchievementItemUIController arenaAchievementItemUIController = p1 as ArenaAchievementItemUIController;
		if (arenaAchievementItemUIController == null)
		{
			return;
		}
		int itemIndex = arenaAchievementItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_completedMissions.Count)
		{
			ILBGamePlayerProcessingMissionBase p2 = m_completedMissions.get_Item(itemIndex);
			arenaAchievementItemUIController.UpdateView(p2);
			return;
		}
		if (itemIndex < m_completedMissions.Count + m_processingMissions.Count)
		{
			ILBGamePlayerProcessingMissionBase p3 = m_processingMissions.get_Item(itemIndex - m_completedMissions.Count);
			arenaAchievementItemUIController.UpdateView(p3);
			return;
		}
		if (itemIndex < m_completedMissions.Count + m_processingMissions.Count + m_completedMissionInfos.Count)
		{
			int index = itemIndex - m_completedMissions.Count - m_processingMissions.Count;
			arenaAchievementItemUIController.UpdateView(m_completedMissionInfos.get_Item(index));
			return;
		}
		throw new IndexOutOfRangeException("任务列表下标溢出！");
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		m_showState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_showState.SetActiveSafely(p2: false);
		});
	}

	private void EventOnGetReward(int p1)
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(p1);
		}
	}
}
