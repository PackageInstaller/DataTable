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

public class RankingListUIController : UIControllerBase
{
	public int m_curRankCharId;

	public Action<RankingListPlayerInfo> EventOnPlayerStrongCharClick;

	protected RankingListInfo m_rankingListInfo;

	protected RankingListItemController m_selfItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController RankStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx CloseBtn;

	[AutoBind("./Detail/Rank/TextGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text RankCharImageTxt;

	[AutoBind("./Detail/Rank/TextGroup/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text RankCharNameTxt;

	[AutoBind("./Detail/Rank/TextGroup/Text (3)", AutoBindAttribute.InitState.NotInit, false)]
	public Text LeadboardName;

	[AutoBind("./Detail/Rank/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect ScrollView;

	[AutoBind("./Detail/Rank/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool ScrollPool;

	[AutoBind("./Detail/Rank/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform ScrollContent;

	[AutoBind("./SelfRankPanel/BGImgaes/Image/ArrowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController SelfArrowState;

	[AutoBind("./SelfRankPanel/BGImgaes/Image/TextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController SelfTextState;

	[AutoBind("./SelfRankPanel/BGImgaes/Image/TextState/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text SelfText;

	[AutoBind("./SelfRankPanel/Item/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject SelfItem;

	public event Action<int> EventOnPlayerItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitOnBindFieldsCompleted();
	}

	protected virtual void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<RankingListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<RankingListItemController>(SelfItem);
	}

	public void ShowRankingList(RankingListInfo p1, RankingListType p2)
	{
		m_rankingListInfo = p1;
		LeadboardName.text = RankingListUIUtil.RankingListType2Str(p2, p1?.P1 ?? 0);
		RankCharImageTxt.text = RankingListUIUtil.RankingListType2CharImageTxt(p2);
		RankCharNameTxt.text = RankingListUIUtil.RankingListType2CharNameTxt(p2);
		int rankingListCount = RankingListUIUtil.GetRankingListCount(m_rankingListInfo);
		RankingListUIUtil.ModifyMyRank(m_rankingListInfo);
		ScrollView.totalCount = rankingListCount;
		ScrollView.RefillCells();
		RankStateCtrl.SetToUIStateExtra(RankingListUIUtil.HaveRank(p1) ? "Rank" : "Nothing");
		m_selfItemCtrl.m_curRankCharId = m_curRankCharId;
		m_selfItemCtrl.ShowSelfInfo(p2, p1);
		bool flag = RankingListUIUtil.HaveRank(p1) && RankingListUIUtil.IsMeInRank(p1);
		Text selfText = SelfText;
		string text;
		if (flag)
		{
			text = (RankingListUIUtil.IsMeFirstInRank(p1) ? "0" : Mathf.Abs(p1.CurrRank - p1.LastRank).ToString());
		}
		else
		{
			text = string.Empty;
		}
		selfText.text = text;
		if (flag)
		{
			SelfArrowState.SetToUIStateExtra((!RankingListUIUtil.IsMeFirstInRank(p1) && p1.CurrRank > p1.LastRank) ? "Down" : "Up");
			SelfTextState.SetToUIStateExtra((!RankingListUIUtil.IsMeFirstInRank(p1) && p1.CurrRank > p1.LastRank) ? "Red" : "Yello");
		}
		SelfArrowState.SetActiveSafely(flag);
		SelfTextState.SetActiveSafely(flag);
	}

	public void ShowView()
	{
		StateCtrl.SetToUIStateExtra("Open");
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(StateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ResetScrollPos()
	{
		ScrollContent.anchoredPosition = new Vector2(ScrollContent.anchoredPosition.x, 0f);
	}

	protected virtual void OnPoolObjectCreated(string p1, GameObject p2)
	{
		RankingListItemController component = p2.GetComponent<RankingListItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnUIItemNeedFill;
		component.EventOnUIItemClick = OnUIItemClick;
		component.EventOnPlayerStrongCharClick = OnUIItemStrongCharBtnClick;
	}

	protected virtual void OnUIItemNeedFill(UIControllerBase p1)
	{
		RankingListItemController obj = p1 as RankingListItemController;
		obj.m_curRankCharId = m_curRankCharId;
		obj.ShowPlayerInfo(m_rankingListInfo);
	}

	protected void OnUIItemClick(UIControllerBase p1)
	{
		RankingListItemController rankingListItemController = p1 as RankingListItemController;
		if (EventOnPlayerItemClick != null)
		{
			EventOnPlayerItemClick(rankingListItemController.ItemIndex);
		}
	}

	protected void OnUIItemStrongCharBtnClick(UIControllerBase p1)
	{
		RankingListItemController rankingListItemController = p1 as RankingListItemController;
		RankingListPlayerInfo obj = ((m_rankingListInfo != null && m_rankingListInfo.PlayerList.Count > rankingListItemController.ItemIndex) ? m_rankingListInfo.PlayerList.get_Item(rankingListItemController.ItemIndex) : null);
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(obj);
		}
	}
}
