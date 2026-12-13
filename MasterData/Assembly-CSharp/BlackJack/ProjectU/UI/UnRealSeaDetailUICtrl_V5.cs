using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaDetailUICtrl_V5 : UIControllerBase
{
	public const string s_strItemName = "RwdItem";

	public GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	public UnRealSeaUIController_V5 rootCtrl;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public UnRealSeaStoryLevelItemUICtrl m_storyItemCtrl;

	public UnRealSeaBattleLevelItemUICtrl m_battleItemCtrl;

	public UnRealSeaRepeatBattleLevelItemUICtrl m_battleRepeatItemCtrl;

	public UnRealSeaDlgUICtrl_V5 m_dlgCtrl;

	private GameObjectPool<UnRealSeaStoryLevelItemUICtrl_V5> m_storyItemPool = new GameObjectPool<UnRealSeaStoryLevelItemUICtrl_V5>();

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

	public void Show(ConfigDataUnrealSeaInfo _1, ConfigDataUnrealSeaSetting _1)
	{
		base.gameObject.SetActiveSafely(_1: true);
		m_itemPool.Deactive();
		if (_1.DialogSectionId > 0)
		{
			m_goDlg.SetActiveSafely(_1: true);
			m_goLevel.SetActiveSafely(_1: false);
			m_dlgCtrl.Show(_1);
		}
		else
		{
			m_goLevel.SetActiveSafely(_1: true);
			m_goDlg.SetActiveSafely(_1: false);
			m_battleItemCtrl.SetActiveSafely(_1: false);
			m_battleRepeatItemCtrl.SetActiveSafely(_1: false);
			m_goNoneStory.SetActiveSafely(_1: false);
			m_goNoneChallenge.SetActiveSafely(_1: false);
			bool flag = false;
			_ = GameManager.Instance.PlayerContext;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
				flag = GameStaticVar.gamePlayer._0024WTD(configDataUnrealSeaLevelInfo.ID);
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
				m_storyItemPool.Deactive();
				m_battleItemPool.Deactive();
				m_battleRepeatItemPool.Deactive();
				m_noneItemPool.Deactive();
				while (configDataUnrealSeaLevelInfo2 != null)
				{
					if (configDataUnrealSeaLevelInfo2.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario)
					{
						configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo2.Next);
						continue;
					}
					if (configDataUnrealSeaLevelInfo2.PreLevel != null && !GameStaticVar.gamePlayer._0024WTD(configDataUnrealSeaLevelInfo2.PreLevel.ID))
					{
						GameObject gameObject = m_noneItemPool.Allocate(out var _);
						gameObject.SetActiveSafely(_1: true);
						gameObject.transform.SetAsLastSibling();
						Text componentInChildren = gameObject.GetComponentInChildren<Text>();
						if (componentInChildren != null)
						{
							if (configDataUnrealSeaLevelInfo2.PreLevel.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario)
							{
								componentInChildren.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_StoryLockTip);
							}
							else
							{
								componentInChildren.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelUpTip);
							}
						}
					}
					else if (configDataUnrealSeaLevelInfo2.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario)
					{
						UnRealSeaStoryLevelItemUICtrl_V5 unRealSeaStoryLevelItemUICtrl_V = m_storyItemPool.Allocate(out var _3);
						if (_3)
						{
							unRealSeaStoryLevelItemUICtrl_V.Init();
						}
						unRealSeaStoryLevelItemUICtrl_V.ShowItem(_1.ActivityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo2, m_itemPool);
						unRealSeaStoryLevelItemUICtrl_V.transform.SetAsLastSibling();
					}
					configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo2.Next);
				}
			}
			bool flag2 = !string.IsNullOrEmpty(_1.ScenarioStrKey);
			m_goTextHide.SetActiveSafely(!flag & flag2);
			m_goTextHide.transform.SetAsLastSibling();
			m_goText.SetActiveSafely(flag & flag2);
			m_goText.transform.SetAsLastSibling();
			m_scrollRect.verticalNormalizedPosition = 1f;
			m_txtDesc.text = ConfigDataUtils._0024kGb(_1.ScenarioStrKey);
		}
		Vector2 anchoredPosition = m_rectTransform.anchoredPosition;
		anchoredPosition.y = 0f;
		m_rectTransform.anchoredPosition = anchoredPosition;
		m_Cfg = _1;
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storyItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStoryLevelItemUICtrl>(m_goStory);
		m_battleItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBattleLevelItemUICtrl>(m_goBattle);
		m_battleRepeatItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaRepeatBattleLevelItemUICtrl>(m_goRepeat);
		m_dlgCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDlgUICtrl_V5>(m_goDlg);
		m_storyItemCtrl.SetActiveSafely(_1: false);
		m_battleItemCtrl.SetActiveSafely(_1: false);
		m_battleRepeatItemCtrl.SetActiveSafely(_1: false);
		m_goNoneStory.SetActiveSafely(_1: false);
		m_goNoneChallenge.SetActiveSafely(_1: false);
		m_storyItemPool.Setup(m_goStory, m_goLevel);
		m_battleItemPool.Setup(m_goBattle, m_goLevel);
		m_battleRepeatItemPool.Setup(m_goRepeat, m_goLevel);
		m_noneItemPool.Setup(m_goNoneStory, m_goLevel);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, gameObject);
	}

	public void SetRootControl(UnRealSeaUIController_V5 _1)
	{
		rootCtrl = _1;
		m_dlgCtrl.rootCtrl = rootCtrl;
	}

	public static bool HasNewBattle(int _1)
	{
		return !(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSeaBattle, _1);
	}

	public static void ClearNew(int _1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024NUd(GameFunctionType.GameFunctionType_UnrealSeaBattle, _1);
	}
}
