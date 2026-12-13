using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaDetailDataUICtrl : UIControllerBase
{
	private enum TeamTab
	{
		Self,
		Enemy
	}

	private BattleResultDataCollection m_collection;

	private TeamTab m_curTab;

	private readonly List<PeakArenaDetailDataActorItemUICtrl> m_actorItemCtrls = new List<PeakArenaDetailDataActorItemUICtrl>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Detail/Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Detail/Root/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemTemplate;

	[AutoBind("./Detail/Root/SelfTabButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_selfTabButton;

	[AutoBind("./Detail/Root/SelfTabButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_selfTabBtnState;

	[AutoBind("./Detail/Root/EnemyTabButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_enemyTabButton;

	[AutoBind("./Detail/Root/EnemyTabButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_enemyTabBtnState;

	[AutoBind("./Detail/Root/BGImages/WinImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_winImage;

	[AutoBind("./Detail/Root/BGImages/LoseImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_loseImage;

	[AutoBind("./BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBGButton;

	[AutoBind("./Detail/Root/PlayerGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerGroup;

	[AutoBind("./Detail/Root/PlayerGroup/CourseNameCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_namePlateDummy;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_playerRarityImage;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_playerCharImage;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_playerHeadFrameDummy;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_playerLevelText;

	[AutoBind("./Detail/Root/PlayerGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_playerNameText;

	[AutoBind("./Detail/Root/PlayerGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_modeNameText;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_collection = _1;
		UpdateTeamTabState();
		RefreshActorList();
		RefreshPlayerInfo();
	}

	private void RefreshActorList()
	{
		List<PeakArenaSideCharInfo> curTeamActorList = GetCurTeamActorList();
		if (curTeamActorList != null)
		{
			int num = ((curTeamActorList.Count > 0) ? curTeamActorList.Max((PeakArenaSideCharInfo peakArenaSideCharInfo2) => peakArenaSideCharInfo2.Damage) : 0);
			int num2 = ((curTeamActorList.Count > 0) ? curTeamActorList.Max((PeakArenaSideCharInfo peakArenaSideCharInfo2) => peakArenaSideCharInfo2.DefendDamage) : 0);
			int num3 = ((curTeamActorList.Count > 0) ? curTeamActorList.Max((PeakArenaSideCharInfo peakArenaSideCharInfo2) => peakArenaSideCharInfo2.Heal) : 0);
			for (int num4 = 0; num4 < m_actorItemCtrls.Count; num4++)
			{
				PeakArenaSideCharInfo peakArenaSideCharInfo = ((num4 < curTeamActorList.Count) ? curTeamActorList.get_Item(num4) : null);
				m_actorItemCtrls.get_Item(num4).UpdateView(peakArenaSideCharInfo, num, num2, num3);
			}
		}
	}

	private void RefreshPlayerInfo()
	{
		PeakArenaSideDetailInfo curTeamSideInfo = GetCurTeamSideInfo();
		if (curTeamSideInfo == null)
		{
			m_playerGroup?.SetActive(value: false);
			return;
		}
		m_playerGroup?.SetActive(value: true);
		UIUtility.SetPlayerHeadIcon(curTeamSideInfo.HeadIcon, m_playerCharImage, m_playerRarityImage, m_playerHeadFrameDummy);
		UIUtility.SetPlayerNameplate(m_namePlateDummy, curTeamSideInfo.Nameplate);
		m_playerLevelText.SetTextSafely(curTeamSideInfo.Level);
		m_playerNameText.SetTextSafely(curTeamSideInfo.UserName);
		m_modeNameText.SetTextSafely(PeakArenaUtils.GetBattleModeName(m_collection.battleType));
		UpdateWinLoseState();
	}

	private List<PeakArenaSideCharInfo> GetCurTeamActorList()
	{
		List<PeakArenaSideDetailInfo> list = m_collection?.peakArenaResultFeatureData.peakArenaSideDetailInfos;
		if (list == null || list.Count == 0)
		{
			return null;
		}
		string text = GameStaticVar.gamePlayer._0024PeD();
		string text2 = ((m_curTab == TeamTab.Self) ? text : null);
		foreach (PeakArenaSideDetailInfo item in list)
		{
			if (m_curTab == TeamTab.Self)
			{
				if (item.UserId == text2)
				{
					return item.CharInfos;
				}
			}
			else if (item.UserId != text)
			{
				return item.CharInfos;
			}
		}
		return null;
	}

	private PeakArenaSideDetailInfo GetCurTeamSideInfo()
	{
		List<PeakArenaSideDetailInfo> list = m_collection?.peakArenaResultFeatureData.peakArenaSideDetailInfos;
		if (list == null || list.Count == 0)
		{
			return null;
		}
		string text = GameStaticVar.gamePlayer._0024PeD();
		foreach (PeakArenaSideDetailInfo item in list)
		{
			if (m_curTab == TeamTab.Self)
			{
				if (item.UserId == text)
				{
					return item;
				}
			}
			else if (item.UserId != text)
			{
				return item;
			}
		}
		return null;
	}

	private void OnSelfTabClick()
	{
		if (m_curTab != TeamTab.Self)
		{
			m_curTab = TeamTab.Self;
			UpdateTeamTabState();
			RefreshActorList();
			RefreshPlayerInfo();
		}
	}

	private void OnEnemyTabClick()
	{
		if (m_curTab != TeamTab.Enemy)
		{
			m_curTab = TeamTab.Enemy;
			UpdateTeamTabState();
			RefreshActorList();
			RefreshPlayerInfo();
		}
	}

	private void UpdateTeamTabState()
	{
		m_selfTabBtnState.SetToUIStateExtra((m_curTab == TeamTab.Self) ? "Select" : "Unselect");
		m_enemyTabBtnState.SetToUIStateExtra((m_curTab == TeamTab.Enemy) ? "Select" : "Unselect");
	}

	private void UpdateWinLoseState()
	{
		Debug.Log("");
		bool flag = ((m_curTab == TeamTab.Self) ? m_collection.isWin : (!m_collection.isWin));
		Debug.Log($"siwin:{flag}");
		m_winImage?.SetActive(flag);
		m_loseImage?.SetActive(!flag);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_selfTabButton != null)
		{
			m_selfTabButton.onClick.RemoveAllListeners();
			m_selfTabButton.onClick.AddListener(OnSelfTabClick);
		}
		if (m_enemyTabButton != null)
		{
			m_enemyTabButton.onClick.RemoveAllListeners();
			m_enemyTabButton.onClick.AddListener(OnEnemyTabClick);
		}
		Transform parent = m_itemTemplate.transform.parent;
		for (int i = 0; i < 5; i++)
		{
			PeakArenaDetailDataActorItemUICtrl item = GameObjectInstanteUtil.Instantiate(m_itemTemplate, parent).AddPrefabController<PeakArenaDetailDataActorItemUICtrl>();
			m_actorItemCtrls.Add(item);
		}
	}
}
