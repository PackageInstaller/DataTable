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

public class BotGameSpendWealthRankUIController : UIControllerBase
{
	private RankingListInfo m_rankInfo;

	private const string ItemPoolName = "Item";

	[AutoBind("./Scroll2", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Scroll2", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Prefab/Item02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemObj;

	[AutoBind("./Scroll2/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemRoot;

	[AutoBind("./TitleGroup2/ForceText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreTitle;

	public event Action<UserSummary> EventOnPlayerStrongCharClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_rankItemObj);
		GameObjectUtility.AddControllerToGameObject<BotGameSpendWealthRankItemUIController>(m_rankItemObj);
		m_easyObjectPool.GetPoolInfoByName("Item").prefab = m_rankItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("Item" != p1))
		{
			BotGameSpendWealthRankItemUIController component = p2.GetComponent<BotGameSpendWealthRankItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnStrongCharBtnClick += OnUIItemStrongCharBtnClick;
		}
	}

	public void UpdatePanel(RankingListInfo p1, bool p2 = false)
	{
		m_rankInfo = p1;
		m_scrollView.totalCount = p1?.PlayerList.Count ?? 0;
		m_scrollView.RefillCells();
		m_scoreTitle.SetTextSafely(p2 ? StringTableId.StringTableId_BotaGameGotRewardTitle.GetString() : StringTableId.StringTableId_BotaGameExpectedRewardTitle.GetString());
	}

	protected virtual void OnItemNeedFill(UIControllerBase p1)
	{
		BotGameSpendWealthRankItemUIController botGameSpendWealthRankItemUIController = p1 as BotGameSpendWealthRankItemUIController;
		if (!(botGameSpendWealthRankItemUIController == null))
		{
			botGameSpendWealthRankItemUIController.UpdateItem(botGameSpendWealthRankItemUIController.ItemIndex, m_rankInfo.PlayerList.get_Item(botGameSpendWealthRankItemUIController.ItemIndex));
		}
	}

	protected void OnUIItemStrongCharBtnClick(UserSummary p1)
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(p1);
		}
	}
}
