using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageProductAccessoryFilerHero")]
public class PageProductAccessoryFilerHero : Page, ICheckable
{
	protected const string LIST_CONTENT_HERO = "list_content_hero";

	protected const string LIST_CONTENT_HOLD = "list_content_hold";

	protected const string LIST_CONTENT_UN_HOLD = "list_content_unHold";

	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_POOL_NAME = "txt_pool_name";

	protected const string ACTIVE_GO_HEAD = "active_go_head";

	protected LListBinderModuleWrap<CellProductAccessoryHero> m_listContentHero;

	protected LListBinderModuleWrap<CellProductAccessoryHero> m_listContentHold;

	protected LListBinderModuleWrap<CellProductAccessoryHero> m_listContentUnHold;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoolName;

	protected GameObjectBinderWrapBool m_activeGoHead;

	protected const string CONTENT_TRANS = "content_trans";

	protected const string ANIM = "anim";

	protected RectTransform m_contentTrans;

	protected Animation m_anim;

	private List<int> m_gachaPoolSSRHeroList = new List<int>();

	private List<int> m_holdHeroList = new List<int>();

	private List<int> m_unHoldHeroList = new List<int>();

	private int m_selectHeroId;

	private Action<int> m_onSelectedCallback;

	private int m_accessoryProductId;

	protected TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_contentTrans = bind.GetComponent<RectTransform>("content_trans");
		m_anim = bind.GetComponent<Animation>("anim");
		m_listContentHero = new LListBinderModuleWrap<CellProductAccessoryHero>("list_content_hero", bind, this);
		m_listContentHold = new LListBinderModuleWrap<CellProductAccessoryHero>("list_content_hold", bind, this);
		m_listContentUnHold = new LListBinderModuleWrap<CellProductAccessoryHero>("list_content_unHold", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtPoolName = new LTextMeshProUGUIBinderWrap<string>("txt_pool_name", bind);
		m_activeGoHead = new GameObjectBinderWrapBool("active_go_head", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listContentHero.Dispose();
		m_listContentHold.Dispose();
		m_listContentUnHold.Dispose();
	}

	public override void Created()
	{
		m_btnClose.Add = OnClickClose;
		m_listContentHero.SetOnAddAction(OnCellTransformAddTempHero);
		m_listContentHold.SetOnAddAction(OnCellTransformAddHoldHero);
		m_listContentUnHold.SetOnAddAction(OnCellTransformAddUnHoldHero);
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is CommonUIOptions<int, Action<int>, int> commonUIOptions)
		{
			m_selectHeroId = commonUIOptions.value1;
			m_onSelectedCallback = commonUIOptions.value2;
			m_accessoryProductId = commonUIOptions.value3;
		}
		RefreshData();
		RefreshUI();
		PlayAnim("anim_ProductAccessoryFilerHero_in");
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		m_onSelectedCallback = null;
	}

	private void OnCellTransformAddTempHero(GameObject go, int index, bool isNew, CellProductAccessoryHero cell)
	{
		if (index >= 0 && index < m_gachaPoolSSRHeroList.Count)
		{
			int num = m_gachaPoolSSRHeroList.get_Item(index);
			HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(num);
			LuaTable cellHeroParam = GetCellHeroParam(num, num, heroByConfigId?.lv ?? 1);
			cell.SetCellData(num, cellHeroParam, num == m_selectHeroId, isLock: false, heroByConfigId?.guid ?? 0);
			cell.SetClickCallback(OnSelectedHeroList);
		}
	}

	private void OnCellTransformAddHoldHero(GameObject go, int index, bool isNew, CellProductAccessoryHero cell)
	{
		if (index >= 0 && index < m_holdHeroList.Count)
		{
			int num = m_holdHeroList.get_Item(index);
			HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(num);
			int level = heroByConfigId?.lv ?? 1;
			LuaTable cellHeroParam = GetCellHeroParam(num, num, level);
			cell.SetCellData(num, cellHeroParam, num == m_selectHeroId, isLock: false, heroByConfigId.guid);
			cell.SetClickCallback(OnSelectedHoldHeroList);
		}
	}

	private void OnCellTransformAddUnHoldHero(GameObject go, int index, bool isNew, CellProductAccessoryHero cell)
	{
		if (index >= 0 && index < m_unHoldHeroList.Count)
		{
			int num = m_unHoldHeroList.get_Item(index);
			LuaTable cellHeroParam = GetCellHeroParam(num, num, 1);
			cell.SetCellData(num, cellHeroParam, num == m_selectHeroId, isLock: true, 0uL);
			cell.SetClickCallback(OnSelectedUnHoldHeroList);
		}
	}

	private LuaTable GetCellHeroParam(int guid, int id, int level)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		luaTable2.Set("configId", id);
		luaTable2.Set("guid", guid);
		luaTable2.Set("lv", level);
		luaTable.Set("dataSrc", luaTable2);
		return luaTable;
	}

	private void OnSelectedHeroList(int heroId)
	{
		OnSelectedHero(heroId);
		RefreshUI();
	}

	private void OnSelectedHoldHeroList(int heroId)
	{
		OnSelectedHero(heroId);
		RefreshUI();
	}

	private void OnSelectedUnHoldHeroList(int heroId)
	{
		OnSelectedHero(heroId);
		RefreshUI();
	}

	private void OnSelectedHero(int heroId)
	{
		if (heroId > 0)
		{
			m_selectHeroId = heroId;
			if (m_onSelectedCallback != null && m_selectHeroId > 0)
			{
				m_onSelectedCallback(m_selectHeroId);
			}
		}
	}

	private void RefreshListHeroSelectState()
	{
		foreach (CellProductAccessoryHero item in m_listContentHero.ModuleTable)
		{
			item.SetSelected(item.GetHeroId() == m_selectHeroId);
		}
	}

	private void RefreshListHoldSelectState()
	{
		foreach (CellProductAccessoryHero item in m_listContentHold.ModuleTable)
		{
			item.SetSelected(item.GetHeroId() == m_selectHeroId);
		}
	}

	private void RefreshListUnHoldSelectState()
	{
		foreach (CellProductAccessoryHero item in m_listContentUnHold.ModuleTable)
		{
			item.SetSelected(item.GetHeroId() == m_selectHeroId);
		}
	}

	private void RefreshData()
	{
		m_gachaPoolSSRHeroList.Clear();
		m_holdHeroList.Clear();
		m_unHoldHeroList.Clear();
		List<int> allHeroList = TDHeroTable.GetAllHeroList();
		Dictionary<int, int> _tempHeroToLv = new Dictionary<int, int>();
		int defaultHeroId = GetDefaultHeroId();
		foreach (int item in allHeroList)
		{
			HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(item);
			if (heroByConfigId == null)
			{
				if (!GameUtil.IsMainHero(item))
				{
					m_unHoldHeroList.Add(item);
				}
			}
			else if (!GameUtil.IsMainHero(item) || item == defaultHeroId)
			{
				m_holdHeroList.Add(item);
				if (!_tempHeroToLv.ContainsKey(item))
				{
					_tempHeroToLv.Add(item, heroByConfigId.lv);
				}
			}
		}
		int num = 0;
		(m_gachaPoolSSRHeroList, num) = GetGachaPoolSSRHeroList();
		m_holdHeroList.Sort((int a, int b) =>
		{
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(a);
			TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(b);
			if (data2.rarity != data3.rarity)
			{
				return data3.rarity.CompareTo(data2.rarity);
			}
			int num2 = ((!_tempHeroToLv.ContainsKey(a)) ? 1 : _tempHeroToLv.get_Item(a));
			int num3 = ((!_tempHeroToLv.ContainsKey(b)) ? 1 : _tempHeroToLv.get_Item(b));
			return (num2 != num3) ? num3.CompareTo(num2) : b.CompareTo(a);
		});
		m_unHoldHeroList.Sort((int a, int b) =>
		{
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(a);
			TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(b);
			return (data2.rarity != data3.rarity) ? data3.rarity.CompareTo(data2.rarity) : b.CompareTo(a);
		});
		if (num > 0)
		{
			TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(num);
			m_txtPoolName.Value = data.gachaName.value;
		}
	}

	private int GetDefaultHeroId()
	{
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		return AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid)?.configId ?? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_FEMALE"));
	}

	private (List<int> list, int gachaId) GetGachaPoolSSRHeroList()
	{
		List<int> list = new List<int>();
		double nowServer = TimeUtility.NowServer;
		Dictionary<string, TDGachaPool> dictionary = new Dictionary<string, TDGachaPool>();
		foreach (KeyValuePair<int, TDGachaPool> item2 in TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance())
		{
			dictionary.set_Item(item2.Key.ToString(), item2.Value);
		}
		int item = 0;
		foreach (KeyValuePair<int, TDGacha> item3 in TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance())
		{
			TDGacha value = item3.Value;
			if (AzurWorld.CommonTimeManager.IsTimeLimitOnline(value.timelimit, nowServer) && dictionary.TryGetValue(value.resourcenamekey, out var value2) && value2.uP_hero_SSR.Count > 0 && value2.uP_hero_SSR.get_Item(0).Count > 1)
			{
				item = value.gachaId;
				list.Add(value2.uP_hero_SSR.get_Item(0).get_Item(1));
			}
		}
		return (list: list, gachaId: item);
	}

	private void RefreshUI()
	{
		int count = m_gachaPoolSSRHeroList.Count;
		m_listContentHero.Count = count;
		m_listContentHold.Count = m_holdHeroList.Count;
		m_listContentUnHold.Count = m_unHoldHeroList.Count;
		m_activeGoHead.Value = count > 0;
	}

	private void OnClickClose()
	{
		PlayAnim("anim_ProductAccessoryFilerHero_out");
		m_timer.AddTimerOnce("Timer_ProductAccessoryFilerHero_out", (float delta) =>
		{
			if (bind != null)
			{
				ClosePage();
			}
		}, 0.3f);
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void PlayAnim(string animName)
	{
		if (bind != null)
		{
			m_anim.Stop();
			m_anim.Play(animName);
		}
	}
}
