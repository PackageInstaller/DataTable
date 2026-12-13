using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJiangHuFastRankPanelUIController : UIControllerBase
{
	private ConfigDataCliqueChallengeSMatchInfo m_matchInfo;

	private RankingListType m_rankType;

	private int m_param;

	private RankingListInfo m_rankingListInfo;

	private static string m_itemPoolName = "ItemPool";

	[AutoBind("./ListGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./ListGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_scrollPool;

	[AutoBind("./ListGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_scrollContent;

	[AutoBind("./ListGroup/ScrollView/Viewport/Prefab/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemObj;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollPool.GetPoolInfoByName(m_itemPoolName).prefab = m_rankItemObj;
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_rankItemObj);
		GameObjectUtility.AddControllerToGameObject<OPATJiangHuFastRankPanelItemUIController>(m_rankItemObj);
		m_scrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_scrollPool.CreatePools();
		m_rankItemObj.transform.parent.SetActiveSafely(_1: false);
	}

	protected virtual void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!(m_itemPoolName != _1))
		{
			OPATJiangHuFastRankPanelItemUIController component = _1.GetComponent<OPATJiangHuFastRankPanelItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnUIItemNeedFill);
			component.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
		}
	}

	protected virtual void OnUIItemNeedFill(UIControllerBase _1)
	{
		OPATJiangHuFastRankPanelItemUIController oPATJiangHuFastRankPanelItemUIController = _1 as OPATJiangHuFastRankPanelItemUIController;
		if (!(oPATJiangHuFastRankPanelItemUIController == null))
		{
			oPATJiangHuFastRankPanelItemUIController.UpdatePanel((m_rankingListInfo.PlayerList.Count > oPATJiangHuFastRankPanelItemUIController.ItemIndex) ? m_rankingListInfo.PlayerList.get_Item(oPATJiangHuFastRankPanelItemUIController.ItemIndex) : null, oPATJiangHuFastRankPanelItemUIController.ItemIndex);
		}
	}

	public void UpdatePanel(ConfigDataCliqueChallengeSMatchInfo _1, RankingListType _1, int _1)
	{
		m_matchInfo = _1;
		m_rankType = _1;
		m_param = _1;
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)_1.RacingCliqueType);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		m_titleText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OPATJianghuFastRankTip), configDataCliqueChallengeLevelInfo.Name));
		m_titleText2.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OPATJianghuRaceRankDescTip), configDataCliqueChallengeCliqueInfo.Name));
		string text = RankingListHelper._0024vkb(_1, _1);
		if (GameStaticVar.gamePlayer._0024BUd(text) != null)
		{
			UpdateInfo();
			return;
		}
		m_scrollView.totalCount = 0;
		m_scrollView.RefillCells();
		CommonActivityRankUITask.SendRankingListReq(m_rankType, m_param, (bool flag) =>
		{
			if (flag)
			{
				UpdateInfo();
			}
		});
	}

	private void UpdateInfo()
	{
		RankingListInfo rankingListInfo = null;
		string text = RankingListHelper._0024vkb(m_rankType, m_param);
		rankingListInfo = (m_rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text));
		if (rankingListInfo != null)
		{
			m_scrollView.totalCount = Mathf.Min(rankingListInfo.PlayerList.Count, m_matchInfo.RankListNum);
			m_scrollView.RefillCells();
		}
		else
		{
			m_scrollView.totalCount = 0;
			m_scrollView.RefillCells();
		}
	}

	private void OnPlayerStrongCharClickCb(UserSummary _1)
	{
		if (EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(_1);
		}
	}
}
