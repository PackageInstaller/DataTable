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

public sealed class UnRealSeaDetailUICtrl_V2 : UIControllerBase
{
	public const string s_strItemName = "RwdItem";

	public GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	public UnRealSeaUIController rootCtrl;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public UnRealSeaStoryLevelItemUICtrl m_storyItemCtrl;

	public UnRealSeaBattleLevelItemUICtrl m_battleItemCtrl;

	public UnRealSeaRepeatBattleLevelItemUICtrl m_battleRepeatItemCtrl;

	public UnRealSeaDlgUICtrl m_dlgCtrl;

	private GameObjectPool<UnRealSeaStoryLevelItemUICtrl> m_storyItemPool = new GameObjectPool<UnRealSeaStoryLevelItemUICtrl>();

	private GameObjectPool<UnRealSeaBattleLevelItemUICtrl> m_battleItemPool = new GameObjectPool<UnRealSeaBattleLevelItemUICtrl>();

	private GameObjectPool<UnRealSeaRepeatBattleLevelItemUICtrl> m_battleRepeatItemPool = new GameObjectPool<UnRealSeaRepeatBattleLevelItemUICtrl>();

	private GameObjectPoolIns m_noneItemPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rectTransform;

	[AutoBind("./LevelGroup/StoryItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStory;

	[AutoBind("./LevelGroup/ChallengeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBattle;

	[AutoBind("./LevelGroup/RepeatItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRepeat;

	[AutoBind("./LevelGroup/NoneItemStory", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNoneStory;

	[AutoBind("./LevelGroup/NoneItemChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNoneChallenge;

	[AutoBind("./GetInGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDlg;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goLevel;

	[AutoBind("./LevelGroup/TextScroll/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	[AutoBind("./LevelGroup/TextScroll", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goText;

	[AutoBind("./LevelGroup/TextScroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./LevelGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTextHide;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void Show(ConfigDataUnrealSeaInfo p1, ConfigDataUnrealSeaSetting p2)
	{
		base.gameObject.SetActiveSafely(p2: true);
		m_itemPool.Deactive();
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
		if (p1.DialogSectionId > 0)
		{
			m_goDlg.SetActiveSafely(p2: true);
			m_goLevel.SetActiveSafely(p2: false);
			m_dlgCtrl.Show(p1);
		}
		else
		{
			m_goLevel.SetActiveSafely(p2: true);
			m_goDlg.SetActiveSafely(p2: false);
			m_battleItemCtrl.SetActiveSafely(p2: false);
			m_battleRepeatItemCtrl.SetActiveSafely(p2: false);
			m_goNoneStory.SetActiveSafely(p2: false);
			m_goNoneChallenge.SetActiveSafely(p2: false);
			bool flag = false;
			_ = GameManager.Instance.PlayerContext;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
				flag = GameStaticVar.gamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID);
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
				m_storyItemPool.Deactive();
				m_battleItemPool.Deactive();
				m_battleRepeatItemPool.Deactive();
				m_noneItemPool.Deactive();
				while (configDataUnrealSeaLevelInfo2 != null)
				{
					if (configDataUnrealSeaLevelInfo2.PreLevel != null && !GameStaticVar.gamePlayer._0024qae(configDataUnrealSeaLevelInfo2.PreLevel.ID))
					{
						GameObject gameObject = m_noneItemPool.Allocate(out var _);
						gameObject.SetActiveSafely(p2: true);
						gameObject.transform.SetAsLastSibling();
						Text componentInChildren = gameObject.GetComponentInChildren<Text>();
						if (componentInChildren != null)
						{
							if (configDataUnrealSeaLevelInfo2.PreLevel.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario)
							{
								componentInChildren.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StoryLockTip);
							}
							else if (configDataUnrealSeaLevelInfo2.PreLevel.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Challlenge)
							{
								componentInChildren.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ChallengeLockTip);
							}
							else if (configDataUnrealSeaLevelInfo2.PreLevel.LoopStage)
							{
								componentInChildren.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_RepeatLockTip);
							}
							else
							{
								componentInChildren.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelUpTip);
							}
						}
					}
					else if (configDataUnrealSeaLevelInfo2.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario)
					{
						UnRealSeaStoryLevelItemUICtrl unRealSeaStoryLevelItemUICtrl = m_storyItemPool.Allocate(out var p5);
						if (p5)
						{
							unRealSeaStoryLevelItemUICtrl.Init();
						}
						unRealSeaStoryLevelItemUICtrl.ShowItem(p2.ActivityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo2, m_itemPool, p3);
						unRealSeaStoryLevelItemUICtrl.transform.SetAsLastSibling();
					}
					else if (configDataUnrealSeaLevelInfo2.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Challlenge)
					{
						UnRealSeaBattleLevelItemUICtrl unRealSeaBattleLevelItemUICtrl = m_battleItemPool.Allocate(out var p6);
						if (p6)
						{
							unRealSeaBattleLevelItemUICtrl.Init();
						}
						unRealSeaBattleLevelItemUICtrl.ShowItem(configDataUnrealSeaLevelInfo2, p2.ActivityID, flag, m_itemPool, p3);
						unRealSeaBattleLevelItemUICtrl.transform.SetAsLastSibling();
					}
					else if (configDataUnrealSeaLevelInfo2.LoopStage)
					{
						UnRealSeaRepeatBattleLevelItemUICtrl unRealSeaRepeatBattleLevelItemUICtrl = m_battleRepeatItemPool.Allocate(out var p7);
						if (p7)
						{
							unRealSeaRepeatBattleLevelItemUICtrl.Init();
						}
						unRealSeaRepeatBattleLevelItemUICtrl.ShowItem(configDataUnrealSeaLevelInfo2, p2.ActivityID, flag, m_itemPool, p3);
						unRealSeaRepeatBattleLevelItemUICtrl.transform.SetAsLastSibling();
					}
					configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo2.Next);
				}
			}
			bool flag2 = !string.IsNullOrEmpty(p1.ScenarioStrKey);
			m_goTextHide.SetActiveSafely(!flag & flag2);
			m_goTextHide.transform.SetAsLastSibling();
			m_goText.SetActiveSafely(flag & flag2);
			m_goText.transform.SetAsLastSibling();
			m_scrollRect.verticalNormalizedPosition = 1f;
			m_txtDesc.text = ConfigDataUtils._0024Shb(p1.ScenarioStrKey);
		}
		Vector2 anchoredPosition = m_rectTransform.anchoredPosition;
		anchoredPosition.y = 0f;
		m_rectTransform.anchoredPosition = anchoredPosition;
		m_Cfg = p1;
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storyItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStoryLevelItemUICtrl>(m_goStory);
		m_battleItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBattleLevelItemUICtrl>(m_goBattle);
		m_battleRepeatItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaRepeatBattleLevelItemUICtrl>(m_goRepeat);
		m_dlgCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDlgUICtrl>(m_goDlg);
		m_storyItemCtrl.SetActiveSafely(p2: false);
		m_battleItemCtrl.SetActiveSafely(p2: false);
		m_battleRepeatItemCtrl.SetActiveSafely(p2: false);
		m_goNoneStory.SetActiveSafely(p2: false);
		m_goNoneChallenge.SetActiveSafely(p2: false);
		m_storyItemPool.Setup(m_goStory, m_goLevel);
		m_battleItemPool.Setup(m_goBattle, m_goLevel);
		m_battleRepeatItemPool.Setup(m_goRepeat, m_goLevel);
		m_noneItemPool.Setup(m_goNoneStory, m_goLevel);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, gameObject);
	}

	public void SetRootControl(UnRealSeaUIController p1)
	{
		rootCtrl = p1;
		m_dlgCtrl.rootCtrl = rootCtrl;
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
