using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaDetailUICtrl_ZhongQiuOB33 : UIControllerBase
{
	public GameObjectPool<CommonItemIconUIController> m_bagItemPool = new GameObjectPool<CommonItemIconUIController>();

	public UnRealSeaUICtrl_ZhongQiuOB33 m_RootCtrl;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public UnRealSeaBattleLevelItemUICtrl m_battleItemCtrl;

	public UnRealSeaRepeatBattleLevelItemUICtrl m_battleRepeatItemCtrl;

	public UIItemList<UnRealSeaStoryLevelItemUICtrl> m_storyItemsCtrl = new UIItemList<UnRealSeaStoryLevelItemUICtrl>();

	public UIItemList<UIControllerBase> m_noStoryItemsCtrl = new UIItemList<UIControllerBase>();

	[AutoBind("./ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./ListScrollView/Viewport/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layout;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/StoryItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_goStoryRoot;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/StoryItemGroup/StoryItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStory;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/ChallengeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goChallenge;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/RepeatItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRepeat;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/NoneItemStory", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNoneStory;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/NoneItemChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNoneChallenge;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storyItemsCtrl.Create(m_goStoryRoot.gameObject, m_goStoryRoot.transform, m_goStory, 3);
		m_noStoryItemsCtrl.Create(m_goStoryRoot.gameObject, m_goStoryRoot.transform, m_goNoneStory, 3, true);
		m_battleItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBattleLevelItemUICtrl>(m_goChallenge);
		m_battleRepeatItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaRepeatBattleLevelItemUICtrl>(m_goRepeat);
		m_bagItemPool.Setup(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), gameObject);
	}

	public void SetRootControl(UnRealSeaUICtrl_ZhongQiuOB33 _1)
	{
		m_RootCtrl = _1;
	}

	public void Show(ConfigDataUnrealSeaInfo _1, ConfigDataUnrealSeaSetting _1)
	{
		m_Cfg = _1;
		gameObject.SetActiveSafely(_1: true);
		m_bagItemPool.Deactive();
		m_storyItemsCtrl.ClearItem();
		m_noStoryItemsCtrl.ClearItem();
		int activityID = _1.ActivityID;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(activityID);
		bool flag = false;
		if (activityInfo != null)
		{
			DateTime currServerTime = PlayerContext.GetCurrServerTime();
			if (!activityInfo._0024JCe(currServerTime) || activityInfo._0024iCe(currServerTime))
			{
				flag = true;
			}
		}
		m_battleItemCtrl.SetActiveSafely(_1: false);
		m_battleRepeatItemCtrl.SetActiveSafely(_1: false);
		m_goNoneStory.SetActiveSafely(_1: false);
		m_goNoneChallenge.SetActiveSafely(_1: false);
		int battleSectionId = _1.BattleSectionId;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(battleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		bool flag2 = true;
		int num = 0;
		bool flag3 = true;
		for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next) : null))
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo == null)
			{
				break;
			}
			bool flag4 = configDataBattleSceneInfo.BattleAchievementIds.Count == 0 && !configDataUnrealSeaLevelInfo.LoopStage;
			bool flag5 = configDataBattleSceneInfo.BattleAchievementIds.Count > 0 && !configDataUnrealSeaLevelInfo.LoopStage;
			if (num == 0)
			{
				if (flag4)
				{
					flag3 = true;
					if (flag2)
					{
						m_storyItemsCtrl.CreateItem().ShowItem(activityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo, m_bagItemPool, flag);
					}
					else
					{
						m_noStoryItemsCtrl.CreateItem();
					}
				}
				else
				{
					num++;
				}
			}
			if (num == 1)
			{
				if (flag5)
				{
					flag3 = false;
					if (flag2)
					{
						m_battleItemCtrl.SetActiveSafely(_1: true);
						m_battleItemCtrl.ShowItem(configDataUnrealSeaLevelInfo, activityID, _1: true, m_bagItemPool, flag);
					}
					else
					{
						m_goNoneStory.SetActiveSafely(_1: true);
					}
				}
				else
				{
					num++;
				}
			}
			if (num == 2)
			{
				if (!configDataUnrealSeaLevelInfo.LoopStage)
				{
					break;
				}
				if (flag2)
				{
					m_battleRepeatItemCtrl.SetActiveSafely(_1: true);
					m_battleRepeatItemCtrl.ShowItem(configDataUnrealSeaLevelInfo, activityID, _1: true, m_bagItemPool, flag);
				}
				else
				{
					if (!flag3)
					{
						m_goNoneChallenge.SetActiveSafely(_1: true);
					}
					else
					{
						m_goNoneStory.SetActiveSafely(_1: true);
					}
					m_goNoneChallenge.transform.SetAsLastSibling();
				}
			}
			flag2 = PlayerContext.GamePlayer._0024WTD(configDataUnrealSeaLevelInfo.ID);
		}
	}
}
