using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengePassTeamUIController : UIControllerBase
{
	private const string PassTeamItemPoolName = "RankItem";

	private object m_resultInfo;

	private RankingListType m_rankType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/Panels/Prefabs", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passTeamContent;

	[AutoBind("./Detail/Panels/Prefabs/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passTeamItem;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/RoundsValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFrameDummy;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/SeverText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_serverNameText;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/PlayerInfoGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_centerLevelTipText;

	[AutoBind("./Detail/Panels/LevelPreviewPanel/TextGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_barLevelTipText;

	private int ResultRound
	{
		get
		{
			if (m_resultInfo is BossChallengeExResultInfo bossChallengeExResultInfo)
			{
				return bossChallengeExResultInfo.ScoreInfo.RoundCount;
			}
			if (m_resultInfo is CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade)
			{
				return cliqueChallengeScoreInfoFacade.Summary.AccumulateRoundCount;
			}
			return 0;
		}
	}

	private int ResultLevelInfoCount
	{
		get
		{
			if (m_resultInfo is BossChallengeExResultInfo bossChallengeExResultInfo)
			{
				return bossChallengeExResultInfo.LevelInfos.Count;
			}
			if (m_resultInfo is CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade)
			{
				return cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.Count;
			}
			return 0;
		}
	}

	private string ResultLevelString
	{
		get
		{
			if (m_resultInfo is BossChallengeExResultInfo bossChallengeExResultInfo)
			{
				return bossChallengeExResultInfo.ScoreInfo.Difficulty.ToString();
			}
			if (m_resultInfo is CliqueChallengeScoreInfoFacade)
			{
				return string.Format(StringTableId.StringTableId_FaBaoRankTip1.GetString(), ResultLevelInfoCount);
			}
			if (m_rankType == RankingListType.RankingListType_BossChallengeExTotalScore)
			{
				return "-";
			}
			if (JianghuPracticeUtil.SwitchRankTypeToCliqueChallengeType(m_rankType) != 0)
			{
				return "--";
			}
			return string.Empty;
		}
	}

	public event Action<CharSimpleInfo> EventOnHeroItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_passTeamItem);
		GameObjectUtility.AddControllerToGameObject<BossChallengePassTeamItemUIController>(m_passTeamItem);
		m_easyObjectPool.GetPoolInfoByName("RankItem").prefab = m_passTeamItem;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_passTeamItem.SetActiveSafely(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("RankItem" != _1))
		{
			_1.GetComponent<BossChallengePassTeamItemUIController>().Init(OnRewardItemFill, OnHeroItemClick);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(UserSummary _1, object _1, RankingListType _1)
	{
		m_resultInfo = _1;
		m_rankType = _1;
		int currChannelIdFromUserId = CommonUtility.GetCurrChannelIdFromUserId(_1.UserId);
		foreach (LoginUIServerInfo.ServerInfo server in LoginUITask.ServerList)
		{
			if (server.m_bornChannelId == currChannelIdFromUserId)
			{
				m_serverNameText.text = server.m_serverName;
				break;
			}
		}
		UpdateLevelTip();
		m_nameText.text = _1.Name;
		UIUtility.SetPlayerHead(_1, m_charImage, m_rarityImage, m_headFrameDummy.transform, _1: false);
		m_roundText.text = ResultRound.ToString();
		m_scrollRect.totalCount = ResultLevelInfoCount;
		m_scrollRect.RefillCells();
	}

	private void UpdateLevelTip()
	{
		if (m_resultInfo is BossChallengeExResultInfo || m_rankType == RankingListType.RankingListType_BossChallengeExTotalScore)
		{
			m_levelText.SetActiveSafely(_1: true);
			m_levelText.text = ResultLevelString;
			m_centerLevelTipText.SetActiveSafely(_1: true);
			m_centerLevelTipText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanSwordDifficulty), string.Empty);
			m_barLevelTipText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanSwordDifficulty), string.Empty);
		}
		if (m_resultInfo is CliqueChallengeScoreInfoFacade || JianghuPracticeUtil.SwitchRankTypeToCliqueChallengeType(m_rankType) != 0)
		{
			m_levelText.SetActiveSafely(_1: false);
			m_centerLevelTipText.SetActiveSafely(_1: true);
			m_centerLevelTipText.text = ResultLevelString;
			m_barLevelTipText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JianghuRankPassTeamLevelTip));
		}
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		BossChallengePassTeamItemUIController bossChallengePassTeamItemUIController = _1 as BossChallengePassTeamItemUIController;
		if (!(bossChallengePassTeamItemUIController == null) && m_resultInfo != null)
		{
			bossChallengePassTeamItemUIController.UpdateItem(ResultLevelInfo(bossChallengePassTeamItemUIController.m_scrollCtrl.ItemIndex));
		}
	}

	private void OnHeroItemClick(CharSimpleInfo _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(_1);
		}
	}

	private object ResultLevelInfo(int _1)
	{
		if (m_resultInfo is BossChallengeExResultInfo bossChallengeExResultInfo)
		{
			return bossChallengeExResultInfo.LevelInfos.get_Item(_1);
		}
		if (m_resultInfo is CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade)
		{
			return cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.get_Item(_1);
		}
		return null;
	}
}
