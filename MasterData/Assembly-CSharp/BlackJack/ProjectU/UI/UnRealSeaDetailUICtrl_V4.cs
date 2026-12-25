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

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaDetailUICtrl_V4 : UIControllerBase
{
	public const string s_strItemName = "RwdItem";

	public GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	public UnRealSeaUIController_V4 rootCtrl;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public UnRealSeaBattleLevelItemUICtrl m_battleItemCtrl;

	public UnRealSeaRepeatBattleLevelItemUICtrl m_battleRepeatItemCtrl;

	public UIItemList<UnRealSeaStoryLevelItemUICtrl> m_storyItemsCtrl = new UIItemList<UnRealSeaStoryLevelItemUICtrl>();

	public UIItemList<UIControllerBase> m_nostoryItemsCtrl = new UIItemList<UIControllerBase>();

	[AutoBind("./ListScrollView/Viewport/LevelGroup/StoryItemGroup/StoryItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStory;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/StoryItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStoryRoot;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/ChallengeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBattle;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/RepeatItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRepeat;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/NoneItemStory", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNoneStory;

	[AutoBind("./ListScrollView/Viewport/LevelGroup/NoneItemChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNoneChallenge;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void SetRootControl(UnRealSeaUIController_V4 p1)
	{
		rootCtrl = p1;
	}

	public void Show(ConfigDataUnrealSeaInfo p1, ConfigDataUnrealSeaSetting p2)
	{
		m_Cfg = p1;
		gameObject.SetActiveSafely(p2: true);
		m_itemPool.Deactive();
		m_storyItemsCtrl.ClearItem();
		m_nostoryItemsCtrl.ClearItem();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p2.ActivityID);
		bool p3 = false;
		if (activityInfo != null)
		{
			DateTime currServerTime = PlayerContext.GetCurrServerTime();
			if (!activityInfo._0024Kke(currServerTime) || activityInfo._0024jke(currServerTime))
			{
				p3 = true;
			}
		}
		m_battleItemCtrl.SetActiveSafely(p2: false);
		m_battleRepeatItemCtrl.SetActiveSafely(p2: false);
		m_goNoneStory.SetActiveSafely(p2: false);
		m_goNoneChallenge.SetActiveSafely(p2: false);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		bool flag = true;
		int num = 0;
		bool flag2 = true;
		for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next) : null))
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo == null)
			{
				break;
			}
			bool flag3 = configDataBattleSceneInfo.BattleAchievementIds.Count == 0 && !configDataUnrealSeaLevelInfo.LoopStage;
			bool flag4 = configDataBattleSceneInfo.BattleAchievementIds.Count > 0 && !configDataUnrealSeaLevelInfo.LoopStage;
			if (num == 0)
			{
				if (flag3)
				{
					flag2 = true;
					if (flag)
					{
						m_storyItemsCtrl.CreateItem().ShowItem(p2.ActivityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo, m_itemPool, p3);
					}
					else
					{
						m_nostoryItemsCtrl.CreateItem();
					}
				}
				else
				{
					num++;
				}
			}
			if (num == 1)
			{
				if (flag4)
				{
					flag2 = false;
					if (flag)
					{
						m_battleItemCtrl.SetActiveSafely(p2: true);
						m_battleItemCtrl.ShowItem(configDataUnrealSeaLevelInfo, p2.ActivityID, p3: true, m_itemPool, p3);
					}
					else
					{
						m_goNoneStory.SetActiveSafely(p2: true);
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
				if (flag)
				{
					m_battleRepeatItemCtrl.SetActiveSafely(p2: true);
					m_battleRepeatItemCtrl.ShowItem(configDataUnrealSeaLevelInfo, p2.ActivityID, p3: true, m_itemPool, p3);
				}
				else
				{
					if (!flag2)
					{
						m_goNoneChallenge.SetActiveSafely(p2: true);
					}
					else
					{
						m_goNoneStory.SetActiveSafely(p2: true);
					}
					m_goNoneChallenge.transform.SetAsLastSibling();
				}
			}
			flag = projectUPlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID);
		}
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storyItemsCtrl.Create(m_goStoryRoot, m_goStoryRoot.transform, m_goStory, 3);
		m_nostoryItemsCtrl.Create(m_goStoryRoot, m_goStoryRoot.transform, m_goNoneStory, 3, p5: true);
		m_battleItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBattleLevelItemUICtrl>(m_goBattle);
		m_battleRepeatItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaRepeatBattleLevelItemUICtrl>(m_goRepeat);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, gameObject);
	}

	public static bool HasNewBattle(int p1)
	{
		return !(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaBattle, p1);
	}

	public static void ClearNew(int p1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSeaBattle, p1);
	}
}
