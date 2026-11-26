using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleRogueInsideMultipleChoice : UIModule
{
	public class Const
	{
		public const string TXT_TITLE_GET = "txt_title_get";

		public const string TXT_TITLE_LOSE = "txt_title_lose";

		public const string GO_TITLEGET = "go_titleGet";

		public const string GO_TITLELOSE = "go_titleLose";

		public const string GO_CARD_OBJECTS = "go_cardObjects";

		public const string GO_DRAGON_OBJECTS = "go_dragonObjects";

		public const string GO_ACTIVATION = "go_activation";

		public const string LIST_CARD_OBJECTS = "list_cardObjects";

		public const string LIST_DRAGON_OBJECTS = "list_dragonObjects";

		public const string LIST_ACTIVATION = "list_activation";

		public const string BTN_CONFIRM = "btn_confirm";

		public const string MODULE_CURRENCY = "moduleCurrency";

		public const string BTN_DRAGON = "btn_dragon";

		public const string ANI_MULTIPLECHOICE = "ani_multipleChoice";
	}

	private Dictionary<string, GameObject> m_GoDic;

	private LTextMeshProUGUI txt_title_get;

	private LTextMeshProUGUI txt_title_lose;

	private GameObject m_goTitleGet;

	private GameObject m_goTitleLose;

	private LButton m_btnConfirm;

	private CellRogueInsideCarpItem m_LastRogueInsideCarp;

	private CellRogueInsideDragonItem m_LastRogueInsideSacred;

	private TableComponent<CellRogueInsideCarpItem> m_RogueCardLst;

	private TableComponent<CellRogueInsideDragonItem> m_RogueDragonLst;

	private TableComponent<CellRogueInsideActivation> m_RogueElementLst;

	private LList m_ListActivation;

	private LList m_list_Card;

	private LList m_list_Dragon;

	private ModuleCurrency m_moduleCurrency;

	private LButton m_btnDragon;

	private RectTransform m_rectBtnConfirm;

	private RectTransform m_ListRectActivation;

	private Animation m_ani_multipleChoice;

	private List<int> m_CarpData;

	private List<int> m_DragonData;

	private List<int> m_dragons;

	private Vector2[] m_vect2PC = new Vector2[3]
	{
		new Vector2(-622f, -472f),
		new Vector2(0f, -472f),
		new Vector2(622f, -472f)
	};

	private Vector2[] m_vect2 = new Vector2[3]
	{
		new Vector2(-530f, -393f),
		new Vector2(0f, -393f),
		new Vector2(530f, -393f)
	};

	private bool m_IsCarp;

	private int m_SelectElement;

	private int m_selectCarpId;

	private bool m_isClickConfirm;

	private bool m_is_Add;

	public override void Created()
	{
		m_moduleCurrency = AddModule<ModuleCurrency, GameObject>(this, bind.GetComponent<UIBinding>("moduleCurrency").gameObject);
		m_ani_multipleChoice = bind.GetComponent<Animation>("ani_multipleChoice");
		m_btnConfirm = bind.GetComponent<LButton>("btn_confirm");
		m_rectBtnConfirm = m_btnConfirm.GetComponent<RectTransform>();
		m_btnDragon = bind.GetComponent<LButton>("btn_dragon");
		m_btnConfirm.onClick.AddListener(OnClickConfirm);
		m_btnDragon.onClick.AddListener(OnOpenDragon);
		txt_title_get = bind.GetComponent<LTextMeshProUGUI>("txt_title_get");
		txt_title_lose = bind.GetComponent<LTextMeshProUGUI>("txt_title_lose");
		m_goTitleGet = bind.GetComponent<RectTransform>("go_titleGet").gameObject;
		m_goTitleLose = bind.GetComponent<RectTransform>("go_titleLose").gameObject;
		m_GoDic = new Dictionary<string, GameObject>();
		m_GoDic.Add("go_cardObjects", bind.GetComponent<RectTransform>("go_cardObjects").gameObject);
		m_GoDic.Add("go_dragonObjects", bind.GetComponent<RectTransform>("go_dragonObjects").gameObject);
		m_GoDic.Add("go_activation", bind.GetComponent<RectTransform>("go_activation").gameObject);
		m_GoDic.Add("btn_confirm", bind.GetComponent<LButton>("btn_confirm").gameObject);
		m_RogueCardLst = AddComponent<TableComponent<CellRogueInsideCarpItem>>();
		m_RogueDragonLst = AddComponent<TableComponent<CellRogueInsideDragonItem>>();
		m_RogueElementLst = AddComponent<TableComponent<CellRogueInsideActivation>>();
		m_ListActivation = bind.GetComponent<LList>("list_activation");
		m_ListRectActivation = m_ListActivation.gameObject.GetComponent<RectTransform>();
		m_list_Card = bind.GetComponent<LList>("list_cardObjects");
		m_list_Dragon = bind.GetComponent<LList>("list_dragonObjects");
		m_list_Card.onAddHandler = OnCardListAddCell;
		m_list_Dragon.onAddHandler = OnDragonListAddCell;
		LList listActivation = m_ListActivation;
		listActivation.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listActivation.onAddHandler, new Action<GameObject, int, bool>(OnActivationListAddCell));
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnGameReconnected);
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
	}

	private void RefreshCurrency(ERogueEvent id, VarList args)
	{
		RefreshCurrencyUpdate();
	}

	private void RefreshCurrencyUpdate()
	{
		int rogueCurrencyId = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyId;
		int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
		if (rogueCurrencyId != 0 && TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(rogueCurrencyId) != null)
		{
			m_moduleCurrency.AddCurrency(rogueCurrencyId, rogueCurrencyNum, isRogueInside: true);
		}
	}

	public void ClearData()
	{
		m_LastRogueInsideCarp = null;
		m_LastRogueInsideSacred = null;
		m_SelectElement = 0;
		m_selectCarpId = 0;
		m_GoDic.get_Item("btn_confirm").SetActive(value: false);
	}

	public void InitModule(PageRogueInsideGetItems items)
	{
		ClearData();
		m_is_Add = items.is_Add;
		RefreshCurrencyUpdate();
		m_IsCarp = items.m_itemsType == ERogueItemType.CarpItem;
		m_GoDic.get_Item("go_cardObjects").SetActive(m_IsCarp);
		m_GoDic.get_Item("go_activation").SetActive(m_IsCarp);
		m_GoDic.get_Item("go_dragonObjects").SetActive(!m_IsCarp);
		m_goTitleGet.SetActive(m_is_Add);
		m_goTitleLose.SetActive(!m_is_Add);
		if (m_is_Add)
		{
			txt_title_get.text = (m_IsCarp ? TDWordsTable.GetValue("ui_rogue_choose_carp") : TDWordsTable.GetValue("ui_rogue_choose_dragon"));
		}
		else
		{
			txt_title_lose.text = (m_IsCarp ? TDWordsTable.GetValue("ui_rogue_choose_lose_carp") : TDWordsTable.GetValue("ui_rogue_choose_lose_dragon"));
		}
		if (m_IsCarp)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_StardWill_Enter");
			m_CarpData = new List<int>(items.m_idLst);
			m_list_Card.totalCount = m_CarpData.Count;
			m_list_Card.ReloadData();
			m_dragons = new List<int>();
			foreach (int dragon in AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonList)
			{
				m_dragons.Add(dragon);
			}
			if (m_dragons != null)
			{
				m_ListActivation.totalCount = m_dragons.Count;
				m_ListActivation.ReloadData();
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_ListRectActivation);
			}
		}
		else
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_GainHalidom_Launch");
			m_DragonData = new List<int>(items.m_idLst);
			m_list_Dragon.totalCount = m_DragonData.Count;
			m_list_Dragon.ReloadData();
		}
	}

	private void OnCardListAddCell(GameObject go, int index, bool isAnim)
	{
		CellRogueInsideCarpItem cellRogueInsideCarpItem = m_RogueCardLst.Spawn(go, index);
		cellRogueInsideCarpItem.SetCarpId(m_CarpData.get_Item(index), isSelectFlag: true, m_is_Add);
		cellRogueInsideCarpItem.OnClickCallBack = OnRefreshCarp;
	}

	private void OnDragonListAddCell(GameObject go, int index, bool isAnim)
	{
		CellRogueInsideDragonItem cellRogueInsideDragonItem = m_RogueDragonLst.Spawn(go, index);
		cellRogueInsideDragonItem.SetDragonID(m_DragonData.get_Item(index), is_SelectFlag: true);
		cellRogueInsideDragonItem.OnClickCallBack = OnRefreshDragon;
	}

	private void OnActivationListAddCell(GameObject go, int index, bool isAnim)
	{
		CellRogueInsideActivation cellRogueInsideActivation = m_RogueElementLst.Spawn(go, index);
		cellRogueInsideActivation.SetActivationId(m_dragons.get_Item(index), m_is_Add);
		cellRogueInsideActivation.HintElement(m_SelectElement);
	}

	private void OnRefreshCarp(CellRogueInsideCarpItem sender)
	{
		if (!m_isClickConfirm && AzurWorld.rogueMgr.rogueRuntimeData != null)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_GainHalidom_Choose_Click");
			HintDragonProgress(sender.GetByType(), sender.GetById());
			if (m_LastRogueInsideCarp != null && sender.GetById() != m_LastRogueInsideCarp.GetById())
			{
				m_LastRogueInsideCarp.SelectBy(isSelect: false);
				sender.SelectBy(isSelect: true);
				m_LastRogueInsideCarp = sender;
			}
			else
			{
				sender.SelectBy(isSelect: true);
				m_LastRogueInsideCarp = sender;
				m_GoDic.get_Item("btn_confirm").SetActive(value: true);
			}
			int num = m_CarpData.FindIndex((int id) => sender.GetById() == id);
			if (num == -1)
			{
				num = 0;
			}
			ShowBtnRect(num, isCarp: true, m_CarpData.Count);
			m_ani_multipleChoice.Stop();
			m_ani_multipleChoice.Play("anim_rogue_insideCarpbtn_select");
		}
	}

	private void OnRefreshDragon(CellRogueInsideDragonItem sender)
	{
		if (!m_isClickConfirm && AzurWorld.rogueMgr.rogueRuntimeData != null)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_GainHalidom_Choose_Click");
			if (m_LastRogueInsideSacred != null && sender.GetById() != m_LastRogueInsideSacred.GetById())
			{
				m_LastRogueInsideSacred.SelectBy(isSelect: false);
				sender.SelectBy(isSelect: true);
				m_LastRogueInsideSacred = sender;
			}
			else
			{
				sender.SelectBy(isSelect: true);
				m_LastRogueInsideSacred = sender;
				m_GoDic.get_Item("btn_confirm").SetActive(value: true);
			}
			int num = m_DragonData.FindIndex((int id) => sender.GetById() == id);
			if (num == -1)
			{
				num = 0;
			}
			ShowBtnRect(num, isCarp: false, m_DragonData.Count);
			m_ani_multipleChoice.Stop();
			m_ani_multipleChoice.Play("anim_rogue_insideCarpbtn_select");
		}
	}

	private void ShowBtnRect(int index, bool isCarp, int count)
	{
		Vector2 zero = Vector2.zero;
		if (count == 2 && index == 1)
		{
			index = 2;
		}
		zero = (AppConfigManager.IsPcPlatformForUI ? m_vect2PC[index] : m_vect2[index]);
		switch (count)
		{
		case 2:
			zero.x /= 2f;
			break;
		case 1:
			zero.x = 0f;
			break;
		}
		if ((AppConfigManager.IsPcPlatformForUI & isCarp) || (!AppConfigManager.IsPcPlatformForUI && !isCarp))
		{
			zero.y = (AppConfigManager.IsPcPlatformForUI ? (-445) : (-420));
		}
		m_rectBtnConfirm.anchoredPosition = zero;
	}

	private void HintDragonProgress(int elementType, int carpId)
	{
		if ((m_SelectElement == 0 || elementType != m_SelectElement) && m_dragons != null)
		{
			m_selectCarpId = carpId;
			m_dragons.Sort(SortDragonList);
			m_SelectElement = elementType;
			m_ListActivation.totalCount = m_dragons.Count;
			m_ListActivation.ReloadData();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_ListRectActivation);
		}
	}

	private int SortDragonList(int a, int b)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(a);
		TDRogueDragon data2 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(b);
		TDRogueCarp data3 = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(m_selectCarpId);
		if (data == null || data2 == null)
		{
			return 0;
		}
		if (data.id == data3.type)
		{
			return -1;
		}
		if (data2.id == data3.type)
		{
			return 1;
		}
		return 0;
	}

	private void OnClickConfirm()
	{
		if (!m_isClickConfirm)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_GainHalidom_Choose_Comfirm");
			int id = (m_IsCarp ? m_LastRogueInsideCarp.GetById() : m_LastRogueInsideSacred.GetById());
			int type = (m_IsCarp ? 1 : 2);
			AzurWorld.rogueMgr.netReq.ReqSelectCarpDragon((uint)id, (uint)type);
			m_isClickConfirm = true;
		}
	}

	private void OnOpenDragon()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Click");
		UIManager.Open<PageRogueInsideCheckDragon>();
	}

	private void OnGameReconnected(EGameConnectStatus id, VarList args)
	{
		m_isClickConfirm = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_LastRogueInsideCarp = null;
		m_LastRogueInsideSacred = null;
		m_btnConfirm.onClick.RemoveListener(OnClickConfirm);
		m_btnDragon.onClick.RemoveListener(OnOpenDragon);
		LList listActivation = m_ListActivation;
		listActivation.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listActivation.onAddHandler, new Action<GameObject, int, bool>(OnActivationListAddCell));
		LList list_Card = m_list_Card;
		list_Card.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list_Card.onAddHandler, new Action<GameObject, int, bool>(OnCardListAddCell));
		LList list_Dragon = m_list_Dragon;
		list_Dragon.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list_Dragon.onAddHandler, new Action<GameObject, int, bool>(OnDragonListAddCell));
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnGameReconnected);
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
	}
}
