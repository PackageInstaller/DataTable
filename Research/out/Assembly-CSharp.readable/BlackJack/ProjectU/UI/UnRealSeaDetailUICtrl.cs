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

	public void Show(ConfigDataUnrealSeaInfo p1)
	{
		gameObject.SetActiveSafely(p2: true);
		m_itemPool.Deactive();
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
			m_storyItemCtrl.SetActiveSafely(p2: false);
			m_battleItemCtrl.SetActiveSafely(p2: false);
			bool flag = false;
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
				if (configDataUnrealSeaLevelInfo != null)
				{
					flag = projectUPlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID);
					m_storyItemCtrl.ShowItem(rootCtrl.m_belongtask.m_Cfg.ActivityID, configDataUnrealSeaBattleSectionInfo, configDataUnrealSeaLevelInfo, m_itemPool);
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
					if (configDataUnrealSeaLevelInfo2 != null)
					{
						m_battleItemCtrl.ShowItem(configDataUnrealSeaLevelInfo2, rootCtrl.m_belongtask.m_Cfg.ActivityID, PlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID), m_itemPool);
					}
				}
			}
			m_goTextHide.SetActiveSafely(!flag);
			m_goText.SetActiveSafely(flag);
			m_scrollRect.verticalNormalizedPosition = 1f;
			m_txtDesc.text = ConfigDataUtils._0024Shb(p1.ScenarioStrKey);
		}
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
		m_dlgCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDlgUICtrl>(m_goDlg);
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
