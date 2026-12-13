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

public sealed class UnRealSeaDetailUICtrl : UIControllerBase
{
	public const string s_strItemName = "RwdItem";

	public GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	public UnRealSeaUIController rootCtrl;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public UnRealSeaStoryLevelItemUICtrl m_storyItemCtrl;

	public UnRealSeaBattleLevelItemUICtrl m_battleItemCtrl;

	public UnRealSeaDlgUICtrl m_dlgCtrl;

	[AutoBind("./LevelGroup/StoryItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStory;

	[AutoBind("./LevelGroup/ChallengeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBattle;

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

	public void Show(ConfigDataUnrealSeaInfo _1)
	{
		gameObject.SetActiveSafely(_1: true);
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
			m_storyItemCtrl.SetActiveSafely(_1: false);
			m_battleItemCtrl.SetActiveSafely(_1: false);
			bool flag = false;
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
				if (configDataUnrealSeaLevelInfo != null)
				{
					flag = projectUPlayerContext.GamePlayer._0024WTD(configDataUnrealSeaLevelInfo.ID);
					m_storyItemCtrl.ShowItem(rootCtrl.m_belongtask.m_Cfg.ActivityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo, m_itemPool);
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
					if (configDataUnrealSeaLevelInfo2 != null)
					{
						m_battleItemCtrl.ShowItem(configDataUnrealSeaLevelInfo2, rootCtrl.m_belongtask.m_Cfg.ActivityID, PlayerContext.GamePlayer._0024WTD(configDataUnrealSeaLevelInfo.ID), m_itemPool);
					}
				}
			}
			m_goTextHide.SetActiveSafely(!flag);
			m_goText.SetActiveSafely(flag);
			m_scrollRect.verticalNormalizedPosition = 1f;
			m_txtDesc.text = ConfigDataUtils._0024kGb(_1.ScenarioStrKey);
		}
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
		m_dlgCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDlgUICtrl>(m_goDlg);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, gameObject);
	}

	public void SetRootControl(UnRealSeaUIController _1)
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
