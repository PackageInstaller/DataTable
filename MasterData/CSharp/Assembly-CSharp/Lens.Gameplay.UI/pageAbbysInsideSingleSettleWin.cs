using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysInsideSingleSettleWin")]
public class pageAbbysInsideSingleSettleWin : Page, IEscSystem, IUISystem
{
	private const string TXT_CURLEVEL_TIME = "txt_curLevelTime";

	private const string TXT_ALLLEVEL_TIME = "txt_allLevelTime";

	private const string LLIST_SLOT = "llist_slot";

	private const string BTN_EXIT_CLICK = "BtnExitClick";

	private const string BTN_RESTART_CLICK = "BtnRestartClick";

	private const string BTN_NEXT_CLICK = "BtnNextClick";

	private LListBinderModuleWrap<cellAbbysSettlementRole> m_llistSlot;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurLevelTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtAllLevelTime;

	private LButtonBinderWrap<UnityAction> m_btnExitClick;

	private LButtonBinderWrap<UnityAction> m_btnRestartClick;

	private LButtonBinderWrap<UnityAction> m_btnNextClick;

	private AbbysInsideSingleSettleOption m_abbysOption;

	private List<AbyssHeroUnitHP> m_list_heros;

	private AbbysStore m_abbysStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_llistSlot = new LListBinderModuleWrap<cellAbbysSettlementRole>("llist_slot", bind, this);
		m_txtCurLevelTime = new LTextMeshProUGUIBinderWrap<string>("txt_curLevelTime", bind);
		m_txtAllLevelTime = new LTextMeshProUGUIBinderWrap<string>("txt_allLevelTime", bind);
		m_btnExitClick = new LButtonBinderWrap<UnityAction>("BtnExitClick", bind);
		m_btnRestartClick = new LButtonBinderWrap<UnityAction>("BtnRestartClick", bind);
		m_btnNextClick = new LButtonBinderWrap<UnityAction>("BtnNextClick", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_llistSlot.Dispose();
	}

	public override void Created()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_abbysOption = options as AbbysInsideSingleSettleOption;
		if (m_abbysOption == null)
		{
			return;
		}
		m_list_heros = new List<AbyssHeroUnitHP>();
		foreach (AbyssHeroUnitHP list_hero in m_abbysOption.m_list_heros)
		{
			if (list_hero.hero.heroGuid != 0)
			{
				m_list_heros.Add(list_hero);
			}
		}
		m_txtCurLevelTime.Value = m_abbysStore.SecondsToMinuteSecondString(m_abbysOption.m_Dungeon_CurLevelTime);
		m_txtAllLevelTime.Value = m_abbysStore.SecondsToMinuteSecondString(m_abbysOption.m_Dungeon_AllLevelTime);
		m_llistSlot.SetOnAddAction(RefreshCell);
		m_btnExitClick.Add = OnExitClick;
		m_btnRestartClick.Add = OnRestartClick;
		m_btnNextClick.Add = OnNextClick;
	}

	private void OnExitClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		AbbysStore store = StoreManager.GetStore<AbbysStore>();
		store.PrepareAbyssQuitUIRestoreData(forceMain: true);
		store.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
		});
	}

	private void OnRestartClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		StoreManager.GetStore<AbbysStore>().ReqAbyssChallengeRetry((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
			AzurWorld.playerMgr.myPlayerUnitAdapter.RevivePlayerUnit();
		});
	}

	private void OnNextClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		StoreManager.GetStore<AbbysStore>().ReqAbyssChallengeNext((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
		});
	}

	private void QuitAbyssChallengeForRotationUpdate()
	{
		m_abbysStore.PrepareAbyssQuitUIRestoreData(forceMain: true, showRotationResetNotice: true);
		m_abbysStore.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			if (errorCode <= 0)
			{
				UIManager.Close(name);
			}
		});
	}

	private void RefreshCell(GameObject obj, int index, bool flag, cellAbbysSettlementRole cell)
	{
		if (m_list_heros.Count > index)
		{
			cell.RefreshUI(m_list_heros.get_Item(index));
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_llistSlot.Count = m_list_heros.Count;
	}

	public void OnEsc()
	{
		OnExitClick();
	}
}
