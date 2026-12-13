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

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("Item" != _1))
		{
			BotGameSpendWealthRankItemUIController component = _1.GetComponent<BotGameSpendWealthRankItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnStrongCharBtnClick += OnUIItemStrongCharBtnClick;
		}
	}

	public void UpdatePanel(RankingListInfo _1, bool _1 = false)
	{
		m_rankInfo = _1;
		m_scrollView.totalCount = _1?.PlayerList.Count ?? 0;
		m_scrollView.RefillCells();
		m_scoreTitle.SetTextSafely(_1 ? StringTableId.StringTableId_BotaGameGotRewardTitle.GetString() : StringTableId.StringTableId_BotaGameExpectedRewardTitle.GetString());
	}

	protected virtual void OnItemNeedFill(UIControllerBase _1)
	{
		BotGameSpendWealthRankItemUIController botGameSpendWealthRankItemUIController = _1 as BotGameSpendWealthRankItemUIController;
		if (!(botGameSpendWealthRankItemUIController == null))
		{
			botGameSpendWealthRankItemUIController.UpdateItem(botGameSpendWealthRankItemUIController.ItemIndex, m_rankInfo.PlayerList.get_Item(botGameSpendWealthRankItemUIController.ItemIndex));
		}
	}

	protected void OnUIItemStrongCharBtnClick(UserSummary _1)
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(_1);
		}
	}
}
