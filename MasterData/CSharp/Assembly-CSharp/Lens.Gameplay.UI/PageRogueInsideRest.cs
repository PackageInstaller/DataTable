using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideRest")]
public class PageRogueInsideRest : Page, IEscSystem, IUISystem
{
	private const string BTN_CLOSE = "btn_Close";

	private const string MODULE_REST = "moduleRogueCostBtn";

	private const string RECT_TIP = "rect_Tip";

	private const string RECT_NOSELECT = "rect_NoSelect";

	private const string MODULE_CURRENCY = "moduleCurrency";

	private const string LIST_HEROS = "list_heros";

	private const string RECT_NOHEROTIP = "rect_noHeroTip";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LList m_listHeros;

	public const string PageName = "PageRogueInsideRest";

	private ModuleCurrency m_moduleCurrency;

	private ModuleCostBtn m_moduleCostBtn;

	private TableComponent<CellRogueInsideHeroItem> m_heroCellList;

	private ulong m_selectedHeroGuid;

	private CellRogueInsideHeroItem m_selectedHeroItem;

	private RectTransform m_rectTip;

	private RectTransform m_rectNoSelect;

	private RectTransform m_nullHeroCanSelectRect;

	private float m_hpRepairRatio = 2000f;

	private float m_riseRepairRatio = 500f;

	private List<ulong> m_showHeroGuidList = new List<ulong>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_Close", bind);
		m_moduleCurrency = AddModule<ModuleCurrency, GameObject>(this, bind.GetComponent<UIBinding>("moduleCurrency").gameObject);
		m_moduleCostBtn = AddModule<ModuleCostBtn, GameObject>(this, bind.GetComponent<UIBinding>("moduleRogueCostBtn").gameObject);
		m_heroCellList = AddComponent<TableComponent<CellRogueInsideHeroItem>>();
		m_nullHeroCanSelectRect = bind.GetComponent<RectTransform>("rect_noHeroTip");
		m_rectTip = bind.GetComponent<RectTransform>("rect_Tip");
		m_rectNoSelect = bind.GetComponent<RectTransform>("rect_NoSelect");
		m_listHeros = bind.GetComponent<LList>("list_heros");
	}

	public override void Created()
	{
		m_btnClose.Add = OnClickClose;
		m_listHeros.onAddHandler = OnHeroListAddCell;
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshPage();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClose.Remove = OnClickClose;
		LList listHeros = m_listHeros;
		listHeros.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listHeros.onAddHandler, new Action<GameObject, int, bool>(OnHeroListAddCell));
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
		m_selectedHeroItem = null;
		m_selectedHeroGuid = 0uL;
	}

	private void RefreshPage()
	{
		if (options is PageRogueInsideRestUIOptions pageRogueInsideRestUIOptions)
		{
			m_hpRepairRatio = pageRogueInsideRestUIOptions.hpRepairRatio;
			m_riseRepairRatio = pageRogueInsideRestUIOptions.riseRepairRatio;
		}
		RefreshCurrency();
		m_showHeroGuidList.Clear();
		Formation formation = AzurWorld.formationMgr.GetFormation(AzurWorld.formationMgr.GetCurFormationType());
		if (formation != null)
		{
			foreach (ulong posDatum in formation.posData)
			{
				GetHeroHpInfo(posDatum, out var hp, out var hpMax);
				if (hp != hpMax)
				{
					m_showHeroGuidList.Add(posDatum);
				}
			}
			m_listHeros.totalCount = m_showHeroGuidList.Count;
			m_listHeros.ReloadData();
			m_nullHeroCanSelectRect.gameObject.SetActive(m_showHeroGuidList.Count == 0);
		}
		RefreshButtonShow();
	}

	private void RefreshCurrency(ERogueEvent id, VarList args)
	{
		RefreshCurrency();
	}

	private void RefreshCurrency()
	{
		int rogueCurrencyId = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyId;
		int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
		if (rogueCurrencyId != 0 && TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(rogueCurrencyId) != null)
		{
			m_moduleCurrency.AddCurrency(rogueCurrencyId, rogueCurrencyNum, isRogueInside: true);
		}
	}

	public void OnEsc()
	{
		OnClickClose();
	}

	private void GetHeroHpInfo(ulong heroGuid, out int hp, out int hpMax)
	{
		hp = 0;
		hpMax = 0;
		HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(heroGuid)?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			hp = Mathf.FloorToInt(heroEntity.data.aliveProperty.hp);
			hpMax = Mathf.FloorToInt(heroEntity.data.aliveProperty.maxHp);
		}
		hpMax = Math.Max(hp, hpMax);
	}

	private void OnHeroListAddCell(GameObject go, int index, bool isAnim)
	{
		CellRogueInsideHeroItem cellRogueInsideHeroItem = m_heroCellList.Spawn(go, index);
		if (m_showHeroGuidList.Count > index)
		{
			cellRogueInsideHeroItem.SetHeroGuid(m_showHeroGuidList.get_Item(index));
			cellRogueInsideHeroItem.OnClickCallBack = OnHeroItemClick;
		}
	}

	private void OnHeroItemClick(CellRogueInsideHeroItem heroItem)
	{
		if (heroItem != null && heroItem.heroGuid != m_selectedHeroGuid)
		{
			if (m_selectedHeroItem != null)
			{
				m_selectedHeroItem.SetSelectedStatus(selected: false);
			}
			m_selectedHeroItem = heroItem;
			m_selectedHeroItem.SetSelectedStatus(selected: true);
			m_selectedHeroGuid = heroItem.heroGuid;
			RefreshButtonShow();
		}
	}

	private void RefreshButtonShow()
	{
		int rogueCurrencyId = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyId;
		int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
		int num = CheckHeroRestCost(m_selectedHeroGuid);
		if (m_selectedHeroGuid != 0)
		{
			m_rectNoSelect?.gameObject?.SetActive(value: false);
			m_rectTip?.gameObject.SetActive(value: false);
			m_moduleCostBtn?.SetActive(isActive: true);
			m_moduleCostBtn?.RefreshCostBtn(rogueCurrencyId, CheckHeroRestCost(m_selectedHeroGuid), OnClickRestHero, num > rogueCurrencyNum);
			GetHeroHpInfo(m_selectedHeroGuid, out var hp, out var hpMax);
			if (hp == hpMax)
			{
				m_moduleCostBtn?.SetActive(isActive: false);
				m_rectTip?.gameObject.SetActive(value: true);
			}
		}
		else
		{
			m_moduleCostBtn?.SetActive(isActive: false);
			m_rectNoSelect?.gameObject.SetActive(value: true);
			m_rectTip?.gameObject.SetActive(value: false);
		}
	}

	private int CheckHeroRestCost(ulong heroGuid)
	{
		if (heroGuid == 0L)
		{
			return 0;
		}
		GetHeroHpInfo(m_selectedHeroGuid, out var hp, out var hpMax);
		if (hp == 0)
		{
			return Math.Max(0, (int)(m_hpRepairRatio + m_riseRepairRatio));
		}
		float num = Mathf.Floor((1f - 1f * (float)hp / (float)hpMax) * 100f) / 100f;
		return Math.Max(0, (int)Mathf.Ceil(num * m_hpRepairRatio));
	}

	private void OnClickRestHero()
	{
		int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
		int num = CheckHeroRestCost(m_selectedHeroGuid);
		if (rogueCurrencyNum >= num && m_selectedHeroItem != null)
		{
			ulong selectedHeroGuid = m_selectedHeroGuid;
			ClearSelectedHero();
			ReqRestHero(selectedHeroGuid);
		}
		else
		{
			string value = TDWordsTable.GetValue("tips_rogue_coin_lack");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}

	private void ReqRestHero(ulong heroGuid)
	{
		CSRogueLikeRecoverHero cSRogueLikeRecoverHero = ProtoFactory.Get<CSRogueLikeRecoverHero>();
		cSRogueLikeRecoverHero.heroGuid = heroGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoRogueLikeRecoverHeroReq, cSRogueLikeRecoverHero, (int errorCode, object msgData) =>
		{
		});
	}

	private void ClearSelectedHero()
	{
		if (m_selectedHeroItem != null)
		{
			m_selectedHeroItem.SetSelectedStatus(selected: false);
		}
		m_selectedHeroGuid = 0uL;
		m_selectedHeroItem = null;
		RefreshButtonShow();
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}
}
