using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Tools.RuntimeInspectorNamespace;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleProductAccessoryList : UIModule, IModuleEventSystem<EProductAccessoryEvent>, IUISystem
{
	protected const string LIST_CONTENT_HERO = "list_content_hero";

	protected const string LIST_CONTENT_UNLOCK = "list_content_unlock";

	protected const string LIST_CONTENT_LOCK = "list_content_lock";

	protected const string ACTIVE_HEAD_UNLOCK = "active_head_unlock";

	protected const string ACTIVE_HEAD_LOCK = "active_head_lock";

	protected const string IMG_HERO_ICON = "img_hero_icon";

	protected const string ACTIVE_SWITCH_HERO = "active_switch_hero";

	protected const string ACTIVE_SELECT_HERO = "active_select_hero";

	protected const string BTN_SELECT_HERO = "btn_select_hero";

	protected const string BTN_SWITCH_HERO = "btn_switch_hero";

	protected LListBinderModuleWrap<CellProductAccessoryDungeonHero> m_listContentHero;

	protected LListBinderModuleWrap<CellProductAccessoryDungeon> m_listContentUnlock;

	protected LListBinderModuleWrap<CellProductAccessoryDungeonLock> m_listContentLock;

	protected GameObjectBinderWrapBool m_activeHeadUnlock;

	protected GameObjectBinderWrapBool m_activeHeadLock;

	protected LImageBinderWrap<string> m_imgHeroIcon;

	protected GameObjectBinderWrapBool m_activeSwitchHero;

	protected GameObjectBinderWrapBool m_activeSelectHero;

	protected LButtonBinderWrap<UnityAction> m_btnSelectHero;

	protected LButtonBinderWrap<UnityAction> m_btnSwitchHero;

	protected const string CONTENT_TRANS = "contentTrans";

	protected const string IMG_ROLE_HEAD = "imgRoleHead";

	protected const string SCROLL_VIEW = "scroll_view";

	protected RectTransform m_contentTrans;

	protected LImage m_imgRoleHead;

	protected LScrollView m_scrollView;

	private List<(int, int)> m_heroDungeonOptionList = new List<(int, int)>();

	private List<(int, int)> m_unlockDungeonOptionList = new List<(int, int)>();

	private List<(int, int)> m_lockDungeonOptionList = new List<(int, int)>();

	private int m_dungeonOptionId;

	private DungeonOptionListType m_listType;

	private int m_heroId;

	private List<int> m_dungeonOptionList;

	private int m_difficulty;

	private Action<int, int> m_onDungeonOptioCallback;

	private int m_refreshTimer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_contentTrans = bind.GetComponent<RectTransform>("contentTrans");
		m_imgRoleHead = bind.GetComponent<LImage>("imgRoleHead");
		m_scrollView = bind.GetComponent<LScrollView>("scroll_view");
		m_listContentHero = new LListBinderModuleWrap<CellProductAccessoryDungeonHero>("list_content_hero", bind, this);
		m_listContentUnlock = new LListBinderModuleWrap<CellProductAccessoryDungeon>("list_content_unlock", bind, this);
		m_listContentLock = new LListBinderModuleWrap<CellProductAccessoryDungeonLock>("list_content_lock", bind, this);
		m_activeHeadUnlock = new GameObjectBinderWrapBool("active_head_unlock", bind);
		m_activeHeadLock = new GameObjectBinderWrapBool("active_head_lock", bind);
		m_imgHeroIcon = new LImageBinderWrap<string>("img_hero_icon", bind);
		m_activeSwitchHero = new GameObjectBinderWrapBool("active_switch_hero", bind);
		m_activeSelectHero = new GameObjectBinderWrapBool("active_select_hero", bind);
		m_btnSelectHero = new LButtonBinderWrap<UnityAction>("btn_select_hero", bind);
		m_btnSwitchHero = new LButtonBinderWrap<UnityAction>("btn_switch_hero", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listContentHero.Dispose();
		m_listContentUnlock.Dispose();
		m_listContentLock.Dispose();
	}

	public override void Created()
	{
		m_listContentHero.SetOnAddAction(OnCellTransformAddHeroDungeonOption);
		m_listContentUnlock.SetOnAddAction(OnCellTransformAddUnlockDungeonOption);
		m_listContentLock.SetOnAddAction(OnCellTransformAddLockDungeonOption);
		m_btnSelectHero.Add = OnBtnClickSelectHero;
		m_btnSwitchHero.Add = OnBtnClickSwitchHero;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerBaseDataChange);
	}

	public void InitModule(Action<int, int> dungeonOptioCallback, int dungeonOptionId = 0, int difficulty = 1)
	{
		m_onDungeonOptioCallback = dungeonOptioCallback;
		m_dungeonOptionId = dungeonOptionId;
		m_difficulty = difficulty;
		RefreshListData();
		RefreshModule();
		if (m_refreshTimer != 0)
		{
			TimerMgr.instance.Stop(m_refreshTimer);
		}
		m_refreshTimer = TimerMgr.instance.Once((float _) =>
		{
			m_refreshTimer = 0;
			if (bind != null)
			{
				m_scrollView.normalizedPosition = new Vector2(0f, 1f);
			}
		}, 0.03f);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onDungeonOptioCallback = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerBaseDataChange);
	}

	private void OnEventPlayerBaseDataChange(EPlayerEvent id, VarList args = null)
	{
		if (m_heroId > 0 && GameUtil.IsMainHero(m_heroId))
		{
			int defaultHeroId = GetDefaultHeroId();
			if (defaultHeroId > 0 && defaultHeroId != m_heroId)
			{
				OnSelectedHero(defaultHeroId);
			}
		}
	}

	private void OnBtnClickSelectHero()
	{
		OpenPageFilerHero();
	}

	private void OnBtnClickSwitchHero()
	{
		OpenPageFilerHero();
	}

	private void OpenPageFilerHero()
	{
		TDAccessoryProduct tDAccessoryProduct = TDAccessoryProductTable.GetTDAccessoryProduct(m_dungeonOptionId, m_difficulty);
		if (!(tDAccessoryProduct == null))
		{
			CommonUIOptions<int, Action<int>, int> commonUIOptions = ClassManager.Get<CommonUIOptions<int, Action<int>, int>>();
			commonUIOptions.value1 = m_heroId;
			commonUIOptions.value2 = OnSelectedHero;
			commonUIOptions.value3 = tDAccessoryProduct.id;
			UIManager.Open<PageProductAccessoryFilerHero>(commonUIOptions);
		}
	}

	private void OnSelectedHero(int heroId)
	{
		SetSelectHeroId(heroId);
		StoreManager.GetStore<HomeStore>().accessoryModule.SetHeroId(heroId);
	}

	private void RefreshListData()
	{
		m_heroDungeonOptionList.Clear();
		m_unlockDungeonOptionList.Clear();
		m_lockDungeonOptionList.Clear();
		m_dungeonOptionList = TDAccessoryProductTable.GetDungeonOptionIdList();
		int num = 1;
		for (int i = 0; i < m_dungeonOptionList.Count; i++)
		{
			num = TDAccessoryProductTable.GetDefaultDungeonDifficulty(m_dungeonOptionList.get_Item(i));
			List<List<int>> unlockConditionList = TDAccessoryProductTable.GetTDAccessoryProduct(m_dungeonOptionList.get_Item(i), num).UnlockConditionList;
			bool flag = AzurWorld.ConditionMgr.CheckCond(unlockConditionList);
			if (flag)
			{
				m_unlockDungeonOptionList.Add((m_dungeonOptionList.get_Item(i), GetDungeonShowDifficulty(m_dungeonOptionList.get_Item(i))));
			}
			else
			{
				m_lockDungeonOptionList.Add((m_dungeonOptionList.get_Item(i), GetDungeonShowDifficulty(m_dungeonOptionList.get_Item(i))));
			}
			if (m_listType == DungeonOptionListType.Default && m_dungeonOptionId == m_dungeonOptionList.get_Item(i))
			{
				m_listType = (flag ? DungeonOptionListType.Unlock : DungeonOptionListType.Lock);
			}
		}
		if (m_dungeonOptionId == 0)
		{
			InitDefaultDungeonOption();
		}
		if (m_onDungeonOptioCallback != null)
		{
			m_onDungeonOptioCallback(m_dungeonOptionId, m_difficulty);
		}
	}

	private int GetDungeonShowDifficulty(int dungeonOptionId)
	{
		int dungeonUnlockDifficulty = StoreManager.GetStore<HomeStore>().accessoryModule.GetDungeonUnlockDifficulty(dungeonOptionId);
		if (dungeonUnlockDifficulty > 0)
		{
			return dungeonUnlockDifficulty;
		}
		return TDAccessoryProductTable.GetDefaultDungeonDifficulty(dungeonOptionId);
	}

	private void RefreshHeroDungeonOptionList()
	{
		if (bind == null)
		{
			return;
		}
		m_heroDungeonOptionList.Clear();
		List<TDAccessoryProduct> list = new List<TDAccessoryProduct>();
		for (int i = 0; i < m_dungeonOptionList.Count; i++)
		{
			if (TDAccessoryProductTable.CheckHeroRecommendDungeonOption(m_dungeonOptionList.get_Item(i), m_heroId))
			{
				TDAccessoryProduct tDAccessoryProduct = TDAccessoryProductTable.GetTDAccessoryProduct(m_dungeonOptionList.get_Item(i), GetDungeonShowDifficulty(m_dungeonOptionList.get_Item(i)));
				if (tDAccessoryProduct != null)
				{
					list.Add(tDAccessoryProduct);
				}
			}
		}
		list.Sort((TDAccessoryProduct a, TDAccessoryProduct b) =>
		{
			int value = (AzurWorld.ConditionMgr.CheckCond(a.UnlockConditionList) ? 1 : 0);
			return (AzurWorld.ConditionMgr.CheckCond(b.UnlockConditionList) ? 1 : 0).CompareTo(value);
		});
		for (int num = 0; num < list.Count; num++)
		{
			TDAccessoryProduct tDAccessoryProduct2 = list.get_Item(num);
			m_heroDungeonOptionList.Add((tDAccessoryProduct2.dungeonOptionId, tDAccessoryProduct2.difficulty));
		}
		m_listContentHero.Count = m_heroDungeonOptionList.Count;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_contentTrans);
	}

	public int GetDungeonOptionId()
	{
		return m_dungeonOptionId;
	}

	public void InitDefaultDungeonOption()
	{
		if (m_heroDungeonOptionList.Count > 0)
		{
			(int, int) tuple = m_heroDungeonOptionList.get_Item(0);
			m_dungeonOptionId = tuple.Item1;
			m_difficulty = tuple.Item2;
			m_listType = DungeonOptionListType.Hero;
		}
		else if (m_unlockDungeonOptionList.Count > 0)
		{
			(int, int) tuple = m_unlockDungeonOptionList.get_Item(0);
			m_dungeonOptionId = tuple.Item1;
			m_difficulty = tuple.Item2;
			m_listType = DungeonOptionListType.Unlock;
		}
		else if (m_lockDungeonOptionList.Count > 0)
		{
			(int, int) tuple = m_lockDungeonOptionList.get_Item(0);
			m_dungeonOptionId = tuple.Item1;
			m_difficulty = tuple.Item2;
			m_listType = DungeonOptionListType.Lock;
		}
	}

	private void RefreshModule()
	{
		RefreshListContent();
		RefreshSelectHeroUI();
	}

	private void RefreshListContent()
	{
		if (bind != null)
		{
			m_listContentUnlock.Count = m_unlockDungeonOptionList.Count;
			m_listContentLock.Count = m_lockDungeonOptionList.Count;
			m_listContentHero.Count = m_heroDungeonOptionList.Count;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_contentTrans);
		}
	}

	private void OnCellTransformAddHeroDungeonOption(GameObject go, int index, bool isNew, CellProductAccessoryDungeonHero cell)
	{
		if (index >= 0 && index < m_heroDungeonOptionList.Count)
		{
			var (id, difficulty) = m_heroDungeonOptionList.get_Item(index);
			cell.SetCellData(id, difficulty, DungeonOptionListType.Hero, CheckSelected(id, DungeonOptionListType.Hero));
		}
	}

	private void OnCellTransformAddUnlockDungeonOption(GameObject go, int index, bool isNew, CellProductAccessoryDungeon cell)
	{
		if (index >= 0 && index < m_unlockDungeonOptionList.Count)
		{
			var (id, difficulty) = m_unlockDungeonOptionList.get_Item(index);
			cell.SetCellData(id, difficulty, DungeonOptionListType.Unlock, CheckSelected(id, DungeonOptionListType.Unlock));
		}
	}

	private void OnCellTransformAddLockDungeonOption(GameObject go, int index, bool isNew, CellProductAccessoryDungeonLock cell)
	{
		if (index >= 0 && index < m_lockDungeonOptionList.Count)
		{
			var (id, difficulty) = m_lockDungeonOptionList.get_Item(index);
			cell.SetCellData(id, difficulty, DungeonOptionListType.Lock, CheckSelected(id, DungeonOptionListType.Lock));
		}
	}

	private bool CheckSelected(int id, DungeonOptionListType listType)
	{
		if (id == m_dungeonOptionId)
		{
			return listType == m_listType;
		}
		return false;
	}

	public void OnModuleEvent(UIEntity sender, EProductAccessoryEvent eventId, BaseModuleEventArgs args)
	{
		if (eventId == EProductAccessoryEvent.DungeonOptionChanged)
		{
			DungeonOptionEventArgs e = args as DungeonOptionEventArgs;
			SetDungeonOptionId(e.dungeonOptionId, e.difficulty, (DungeonOptionListType)e.listType);
		}
	}

	private void SetDungeonOptionId(int id, int difficulty, DungeonOptionListType listType)
	{
		if (id != m_dungeonOptionId || difficulty != m_difficulty || listType != m_listType)
		{
			m_dungeonOptionId = id;
			m_listType = listType;
			m_difficulty = difficulty;
			if (m_onDungeonOptioCallback != null)
			{
				m_onDungeonOptioCallback(m_dungeonOptionId, difficulty);
			}
			RefreshListContent();
		}
	}

	private void RefreshListSelectState(DungeonOptionListType listType)
	{
		switch (listType)
		{
		case DungeonOptionListType.Hero:
			RefreshListHeroSelectState();
			break;
		case DungeonOptionListType.Unlock:
			RefreshListUnlockSelectState();
			break;
		case DungeonOptionListType.Lock:
			RefreshListLockSelectState();
			break;
		}
	}

	private void RefreshListHeroSelectState()
	{
		foreach (CellProductAccessoryDungeonHero item in m_listContentHero.ModuleTable)
		{
			item.SetSelected(CheckSelected(item.DungeonOptionId, DungeonOptionListType.Hero));
		}
	}

	private void RefreshListUnlockSelectState()
	{
		foreach (CellProductAccessoryDungeon item in m_listContentUnlock.ModuleTable)
		{
			item.SetSelected(CheckSelected(item.DungeonOptionId, DungeonOptionListType.Unlock));
		}
	}

	private void RefreshListLockSelectState()
	{
		foreach (CellProductAccessoryDungeonLock item in m_listContentLock.ModuleTable)
		{
			item.SetSelected(CheckSelected(item.DungeonOptionId, DungeonOptionListType.Lock));
		}
	}

	private void SetSelectHeroId(int heroId)
	{
		m_heroId = heroId;
		RefreshSelectHeroUI();
		RefreshHeroDungeonOptionList();
	}

	private void RefreshSelectHeroUI()
	{
		if (bind != null)
		{
			if (m_heroId > 0)
			{
				m_activeSwitchHero.Value = true;
				m_activeSelectHero.Value = false;
				RefreshHeroHead();
			}
			else
			{
				m_activeSwitchHero.Value = false;
				m_activeSelectHero.Value = true;
			}
		}
	}

	private int GetDefaultHeroId()
	{
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		return AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid)?.configId ?? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_FEMALE"));
	}

	private void RefreshHeroHead()
	{
		if (bind != null)
		{
			int defaultHeroId = GetDefaultHeroId();
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(0uL, m_heroId));
			string value = string.Empty;
			if (data != null && data.avatarTexture != null && data.avatarTexture.Length > 1)
			{
				value = data.avatarTexture[1];
			}
			if (m_heroId == defaultHeroId)
			{
				PhotoManager.ReleaseTexture(m_imgRoleHead.GetTexture() as Texture2D);
				GameObject t = m_imgRoleHead.gameObject;
				LuaShitManager.PhotoManager.DoAction<object, GameObject, object, int>("fillMainHead", bind, t, null, 6);
			}
			else
			{
				LuaShitManager.PhotoManager.DoAction("releaseHead", (object)this, LuaCallMode.Self);
				m_imgHeroIcon.Value = value;
			}
		}
	}
}
