using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Gameplay.UI;

[CSPage("PagePopperPartyAccount")]
public class PagePopperPartyAccount : Azur.Gameplay.UI.Page, IEscSystem, IUISystem
{
	protected const string LIST_ROLE = "list_role";

	protected const string BTN_EXIT = "btn_exit";

	protected const string TXT_SCORE_FULL = "txt_score_full";

	protected const string TEXT_COIN_FULL = "text_coin_full";

	protected const string IMG_ICON_FULL = "img_icon_full";

	protected const string GB_FULL_ACCOUNT = "gb_fullAccount";

	protected const string GB_FULL_SCORE = "gb_fullScore";

	protected const string GB_FULL_COIN = "gb_fullCoin";

	protected const string GB_SETTLEMENT = "gb_Settlement";

	protected const string GB_WIN = "gb_win";

	protected const string GB_OVER = "gb_over";

	protected const string GB_RANK = "gb_Rank";

	protected LGridViewBinderModuleWrap<AccountListItem> m_listRole;

	protected LButtonBinderWrap<UnityAction> m_btnExit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtScoreFull;

	protected LTextMeshProUGUIBinderWrap<string> m_textCoinFull;

	protected LImageBinderWrap<string> m_imgIconFull;

	protected GameObjectBinderWrapBool m_gbFullAccount;

	protected GameObjectBinderWrapBool m_gbFullScore;

	protected GameObjectBinderWrapBool m_gbFullCoin;

	protected GameObjectBinderWrapBool m_gbWin;

	protected GameObjectBinderWrapBool m_gbOver;

	protected GameObjectBinderWrapBool m_gbRank;

	protected const string REPORT_PLAYER = "reportPlayer";

	protected LButton m_reportPlayer;

	private PopperPartyStore m_store;

	private bool isExitClick;

	private GameObject m_gb_Settlement;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reportPlayer = bind.GetComponent<LButton>("reportPlayer");
		m_listRole = new LGridViewBinderModuleWrap<AccountListItem>("list_role", bind, this);
		m_btnExit = new LButtonBinderWrap<UnityAction>("btn_exit", bind);
		m_txtScoreFull = new LTextMeshProUGUIBinderWrap<string>("txt_score_full", bind);
		m_textCoinFull = new LTextMeshProUGUIBinderWrap<string>("text_coin_full", bind);
		m_imgIconFull = new LImageBinderWrap<string>("img_icon_full", bind);
		m_gbFullAccount = new GameObjectBinderWrapBool("gb_fullAccount", bind);
		m_gbFullScore = new GameObjectBinderWrapBool("gb_fullScore", bind);
		m_gbFullCoin = new GameObjectBinderWrapBool("gb_fullCoin", bind);
		m_gbWin = new GameObjectBinderWrapBool("gb_win", bind);
		m_gbOver = new GameObjectBinderWrapBool("gb_over", bind);
		m_gbRank = new GameObjectBinderWrapBool("gb_Rank", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRole.Dispose();
	}

	public override void Created()
	{
		m_store = StoreManager.GetStore<PopperPartyStore>();
		m_btnExit.Add = OnExitClick;
		m_listRole.SetOnAddAction(OnUpdateItem);
		m_gb_Settlement = bind.Get<RectTransform>("gb_Settlement").gameObject;
	}

	public override void OnShow()
	{
		base.OnShow();
		ShowEnd();
	}

	private void ShowEnd()
	{
		m_gbOver.Value = false;
		m_gbWin.Value = false;
		m_gbRank.Value = false;
		m_gb_Settlement.GetComponent<TimeDelay>().Call = ShowAccountList;
		m_gb_Settlement.SetActive(value: true);
		if (m_store.AccountInfo.playerLists.Find((PopperPartyPlayerPlayStateInfo a) => a.playerId == AzurWorld.playerMgr.myPlayerId).state == PopperPartyPlayerPlayState.PpppsWin)
		{
			m_gbWin.Value = true;
		}
		else
		{
			m_gbOver.Value = true;
		}
	}

	private void ShowAccountList()
	{
		m_gbRank.Value = true;
		isExitClick = false;
		bool scoreLimit = m_store.AccountInfo.scoreLimit;
		bool coinLimit = m_store.AccountInfo.coinLimit;
		m_gbFullCoin.Value = coinLimit;
		m_gbFullScore.Value = scoreLimit;
		int key = 0;
		foreach (KeyValuePair<int, TDGameEvents> item in TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance())
		{
			if (item.Value.systemId == m_store.CampaignInfo.dungeonId)
			{
				key = item.Value.ptCurrencyId;
				break;
			}
		}
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(key);
		m_txtScoreFull.Value = m_store.AccountInfo.score.ToString();
		m_textCoinFull.Value = m_store.AccountInfo.coin.ToString();
		if (data != null)
		{
			m_imgIconFull.Value = data.iconSmall[0];
		}
		m_listRole.Count = m_store.AccountRankList.Count;
	}

	private void OnExitClick()
	{
		if (!isExitClick)
		{
			isExitClick = true;
			UIManager.Close("PagePopperPartyAccount");
			AzurWorld.NestCoopMgr.QuitNestCoop();
		}
	}

	private void OnUpdateItem(GameObject cell, int index, bool isReload, AccountListItem item)
	{
		_ = cell.gameObject;
		item.SetData(m_store.AccountRankList.get_Item(index));
	}

	public void OnEsc()
	{
	}
}
