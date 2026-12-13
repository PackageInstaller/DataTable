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

	public void SetRootControl(UnRealSeaUIController_V4 _1)
	{
		rootCtrl = _1;
	}

	public void Show(ConfigDataUnrealSeaInfo _1, ConfigDataUnrealSeaSetting _1)
	{
		m_Cfg = _1;
		gameObject.SetActiveSafely(_1: true);
		m_itemPool.Deactive();
		m_storyItemsCtrl.ClearItem();
		m_nostoryItemsCtrl.ClearItem();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1.ActivityID);
		bool flag = false;
		if (activityInfo != null)
		{
			DateTime currServerTime = PlayerContext.GetCurrServerTime();
			if (!activityInfo._0024VIe(currServerTime) || activityInfo._0024uIe(currServerTime))
			{
				flag = true;
			}
		}
		m_battleItemCtrl.SetActiveSafely(_1: false);
		m_battleRepeatItemCtrl.SetActiveSafely(_1: false);
		m_goNoneStory.SetActiveSafely(_1: false);
		m_goNoneChallenge.SetActiveSafely(_1: false);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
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
						m_storyItemsCtrl.CreateItem().ShowItem(_1.ActivityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo, m_itemPool, flag);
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
				if (flag5)
				{
					flag3 = false;
					if (flag2)
					{
						m_battleItemCtrl.SetActiveSafely(_1: true);
						m_battleItemCtrl.ShowItem(configDataUnrealSeaLevelInfo, _1.ActivityID, _1: true, m_itemPool, flag);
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
					m_battleRepeatItemCtrl.ShowItem(configDataUnrealSeaLevelInfo, _1.ActivityID, _1: true, m_itemPool, flag);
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
			flag2 = projectUPlayerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID);
		}
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storyItemsCtrl.Create(m_goStoryRoot, m_goStoryRoot.transform, m_goStory, 3);
		m_nostoryItemsCtrl.Create(m_goStoryRoot, m_goStoryRoot.transform, m_goNoneStory, 3, true);
		m_battleItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBattleLevelItemUICtrl>(m_goBattle);
		m_battleRepeatItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaRepeatBattleLevelItemUICtrl>(m_goRepeat);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, gameObject);
	}

	public static bool HasNewBattle(int _1)
	{
		return !(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSeaBattle, _1);
	}

	public static void ClearNew(int _1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_UnrealSeaBattle, _1);
	}
}
