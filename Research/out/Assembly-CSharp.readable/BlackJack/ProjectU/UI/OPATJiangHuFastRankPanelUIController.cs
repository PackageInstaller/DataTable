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
		m_rankItemObj.transform.parent.SetActiveSafely(p2: false);
	}

	protected virtual void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!(m_itemPoolName != p1))
		{
			OPATJiangHuFastRankPanelItemUIController component = p2.GetComponent<OPATJiangHuFastRankPanelItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnUIItemNeedFill);
			component.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
		}
	}

	protected virtual void OnUIItemNeedFill(UIControllerBase p1)
	{
		OPATJiangHuFastRankPanelItemUIController oPATJiangHuFastRankPanelItemUIController = p1 as OPATJiangHuFastRankPanelItemUIController;
		if (!(oPATJiangHuFastRankPanelItemUIController == null))
		{
			oPATJiangHuFastRankPanelItemUIController.UpdatePanel((m_rankingListInfo.PlayerList.Count > oPATJiangHuFastRankPanelItemUIController.ItemIndex) ? m_rankingListInfo.PlayerList.get_Item(oPATJiangHuFastRankPanelItemUIController.ItemIndex) : null, oPATJiangHuFastRankPanelItemUIController.ItemIndex);
		}
	}

	public void UpdatePanel(ConfigDataCliqueChallengeSMatchInfo p1, RankingListType p2, int p3)
	{
		m_matchInfo = p1;
		m_rankType = p2;
		m_param = p3;
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)p1.RacingCliqueType);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p3);
		m_titleText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OPATJianghuFastRankTip), configDataCliqueChallengeLevelInfo.Name));
		m_titleText2.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OPATJianghuRaceRankDescTip), configDataCliqueChallengeCliqueInfo.Name));
		string p4 = RankingListHelper._0024Elb(p2, p3);
		if (GameStaticVar.gamePlayer._0024NaD(p4) != null)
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
		string p = RankingListHelper._0024Elb(m_rankType, m_param);
		rankingListInfo = (m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p));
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

	private void OnPlayerStrongCharClickCb(UserSummary p1)
	{
		if (EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(p1);
		}
	}
}
