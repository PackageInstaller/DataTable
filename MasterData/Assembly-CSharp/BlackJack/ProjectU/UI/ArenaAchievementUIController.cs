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
		m_showState.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_completedMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
	}

	public void UpdateView(List<ILBGamePlayerProcessingMissionBase> _1, List<int> _1, MissionType _1 = MissionType.MissionType_None)
	{
		m_completedMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in _1)
		{
			if (item._0024hBe() || !item._0024FBe().IsClientHide)
			{
				if (item._0024hBe())
				{
					m_completedMissions.Add(item);
				}
				else
				{
					m_processingMissions.Add(item);
				}
			}
		}
		foreach (int item2 in _1)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo != null && (_1 == MissionType.MissionType_None || configDataMissionInfo.MissionType == _1))
			{
				m_completedMissionInfos.Add(configDataMissionInfo);
			}
		}
		m_scrollView.totalCount = m_completedMissions.Count + m_processingMissions.Count + m_completedMissionInfos.Count;
		m_scrollView.RefillCells();
		m_showState.SetToUIStateExtra("Show", false, false);
	}

	private void OnItemPoolObjectCreated(string _1, GameObject _1)
	{
		ArenaAchievementItemUIController arenaAchievementItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaAchievementItemUIController>(_1);
		arenaAchievementItemUIController.Init();
		arenaAchievementItemUIController.RegisterItemNeedFillEvent(OnRankItemNeedFill);
		arenaAchievementItemUIController.RegisterItemClickEvent(EventOnGetReward);
	}

	private void OnRankItemNeedFill(UIControllerBase _1)
	{
		ArenaAchievementItemUIController arenaAchievementItemUIController = _1 as ArenaAchievementItemUIController;
		if (arenaAchievementItemUIController == null)
		{
			return;
		}
		int itemIndex = arenaAchievementItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_completedMissions.Count)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_completedMissions.get_Item(itemIndex);
			arenaAchievementItemUIController.UpdateView(iLBGamePlayerProcessingMissionBase);
			return;
		}
		if (itemIndex < m_completedMissions.Count + m_processingMissions.Count)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = m_processingMissions.get_Item(itemIndex - m_completedMissions.Count);
			arenaAchievementItemUIController.UpdateView(iLBGamePlayerProcessingMissionBase2);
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

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		m_showState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_showState.SetActiveSafely(_1: false);
		});
	}

	private void EventOnGetReward(int _1)
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(_1);
		}
	}
}
