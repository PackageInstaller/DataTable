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

public class MLActivityLevelDesUICtrl : UIControllerBase
{
	public const string s_strItemName = "RwdItem";

	public GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	public ConfigDataUnrealSeaInfo m_Cfg;

	public UnRealSeaStoryLevelItemUICtrl m_storyItemCtrl;

	public UnRealSeaBattleLevelItemUICtrl m_battleItemCtrl;

	public UnRealSeaRepeatBattleLevelItemUICtrl m_battleRepeatItemCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/StoryItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStory;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ChallengeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBattle;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/RepeatItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRepeatBattle;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/TextGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiTxtState;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void Show(ConfigDataUnrealSeaInfo p1, ConfigDataUnrealSeaSetting p2)
	{
		m_uiState.SetToUIStateExtra("Show");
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
		m_txtTitle.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		m_storyItemCtrl.SetActiveSafely(p2: false);
		m_battleItemCtrl.SetActiveSafely(p2: false);
		m_battleRepeatItemCtrl.SetActiveSafely(p2: false);
		bool flag = false;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo != null)
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			if (configDataUnrealSeaLevelInfo != null)
			{
				flag = projectUPlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID);
				m_storyItemCtrl.ShowItem(p2.ActivityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo, m_itemPool, p3);
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
				if (configDataUnrealSeaLevelInfo2 != null)
				{
					if (configDataUnrealSeaLevelInfo2.LoopStage)
					{
						m_battleRepeatItemCtrl.ShowItem(configDataUnrealSeaLevelInfo2, p2.ActivityID, flag, m_itemPool, p3);
					}
					else
					{
						m_battleItemCtrl.ShowItem(configDataUnrealSeaLevelInfo2, p2.ActivityID, flag, m_itemPool, p3);
						ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo2.Next);
						if (configDataUnrealSeaLevelInfo3 != null && configDataUnrealSeaLevelInfo3.LoopStage)
						{
							m_battleRepeatItemCtrl.ShowItem(configDataUnrealSeaLevelInfo3, p2.ActivityID, PlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo2.ID), m_itemPool, p3);
						}
					}
				}
			}
		}
		m_uiTxtState.SetToUIStateExtra(flag ? "Normal" : "None");
		m_txtDesc.text = ConfigDataUtils._0024Shb(p1.ScenarioStrKey);
		m_Cfg = p1;
	}

	public void Hide()
	{
		m_uiState.SetToUIStateExtra("Close");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storyItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStoryLevelItemUICtrl>(m_goStory);
		m_battleItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBattleLevelItemUICtrl>(m_goBattle);
		m_battleRepeatItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaRepeatBattleLevelItemUICtrl>(m_goRepeatBattle);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, gameObject);
		m_btnBack.onClick.AddListener(Hide);
	}
}
