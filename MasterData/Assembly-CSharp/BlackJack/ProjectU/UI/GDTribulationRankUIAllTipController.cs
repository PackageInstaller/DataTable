using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankUIAllTipController : UIControllerBase
{
	private GameObjectPool<GDTribulationRankUIBossTipController> m_bossPool = new GameObjectPool<GDTribulationRankUIBossTipController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/SeverText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_serverTxt;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreTxt;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image CharImage;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image RarityImage;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform FrameImage;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentGroupRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/Panels/Prefabs", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./Detail/Panels/Prefabs/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bossPool.Setup(m_prefab, m_contentGroupRoot);
		m_backButton.onClick.AddListener(() =>
		{
			ShowOrHidePanel(p1: false, p2: false);
		});
		m_closeButton.onClick.AddListener(() =>
		{
			ShowOrHidePanel(p1: false, p2: false);
		});
	}

	public void ShowOrHidePanel(bool p1, bool p2)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2);
	}

	public void UpdatePanel(GDTribulationBossBattleCompletedInfo p1, RankingListPlayerInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		UIUtility.SetPlayerHead(p2.UserSummary, CharImage, RarityImage, FrameImage, p5: false);
		m_serverTxt.text = FriendUtils.GetServerNameByUserId(p2.UserSummary.UserId);
		m_nameTxt.text = p2.UserSummary.Name;
		m_scoreTxt.text = p2.Score.ToString();
		int p3 = 0;
		foreach (KeyValuePair<int, List<GDTribulationBattleRecordInfo>> levelRecordInfo in p1.LevelRecordInfos)
		{
			foreach (GDTribulationBattleRecordInfo item in levelRecordInfo.Value)
			{
				if (item != null)
				{
					m_bossPool.Refresh(p3++, out var _).UpdatePanel(p1.EntryId, levelRecordInfo.Key, item);
				}
			}
		}
		m_bossPool.DeactiveFrom(p3);
	}
}
