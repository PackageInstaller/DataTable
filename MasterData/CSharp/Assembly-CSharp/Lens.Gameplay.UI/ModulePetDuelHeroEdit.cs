using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModulePetDuelHeroEdit : UIModule
{
	protected const string LEFT_HERO_GRID = "leftHeroGrid";

	protected const string ON_CLICK_SAVE_HERO_EDIT = "onClick_saveHeroEdit";

	protected LGridViewBinderModuleWrap<CellIconUnit> m_leftHeroGrid;

	protected LButtonBinderWrap<UnityAction> m_onClickSaveHeroEdit;

	protected const string ROOT_HERO_EDIT_ANIM = "root_heroEditAnim";

	protected const string HERO_EDIT_BG_ANIM = "heroEditBGAnim";

	protected Animation m_rootHeroEditAnim;

	protected Animation m_heroEditBGAnim;

	private const int ResTypeHero = 1;

	private const string INPUT_AREA_HERO = "heroArea";

	private PagePetDuelMain m_parentPage;

	private readonly List<ulong> m_heroUidList = new List<ulong>();

	private Action<LuaTable> m_onClickHeroCellAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rootHeroEditAnim = bind.GetComponent<Animation>("root_heroEditAnim");
		m_heroEditBGAnim = bind.GetComponent<Animation>("heroEditBGAnim");
		m_leftHeroGrid = new LGridViewBinderModuleWrap<CellIconUnit>("leftHeroGrid", bind, this);
		m_onClickSaveHeroEdit = new LButtonBinderWrap<UnityAction>("onClick_saveHeroEdit", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_leftHeroGrid.Dispose();
	}

	public override void Created()
	{
		m_parentPage = parent as PagePetDuelMain;
		m_onClickHeroCellAction = OnClickHeroCell;
		m_onClickSaveHeroEdit.Add = OnClickSaveHeroEdit;
		m_leftHeroGrid.SetOnAddAction(OnAddHeroCell);
	}

	public void RefreshHeroList()
	{
		m_heroUidList.Clear();
		foreach (KeyValuePair<ulong, HeroData> item in AzurWorld.heroMgr.GetNormalHeroNOGC())
		{
			ulong guid = item.Value.guid;
			if ((guid & 0xFFFFFFFFu) == AzurWorld.playerMgr.myPlayerId)
			{
				m_heroUidList.Add(guid);
			}
		}
		m_heroUidList.Sort((ulong a, ulong b) =>
		{
			HeroData hero = AzurWorld.heroMgr.GetHero(a);
			HeroData hero2 = AzurWorld.heroMgr.GetHero(b);
			int num = hero?.configId ?? 0;
			int value = hero2?.configId ?? 0;
			return num.CompareTo(value);
		});
		m_leftHeroGrid.Count = m_heroUidList.Count;
		SetHeroListActive();
	}

	public void PrepareGamepadFocus()
	{
		UINavigationBinding.NavigationArea navigationArea = navigationBinding?.FindAreaByName("heroArea");
		PagePetDuelMain parentPage = m_parentPage;
		if (!InputManager.IsEnableGamePad || navigationArea == null || parentPage == null)
		{
			return;
		}
		navigationArea.CurrentSelectableObj = null;
		int num = m_heroUidList.IndexOf((ulong)parentPage.SelectHeroGuid);
		if (num < 0)
		{
			return;
		}
		LGridView lGridView = bind.Get<LGridView>("leftHeroGrid");
		if (lGridView == null)
		{
			return;
		}
		lGridView.FocusItemIndex(num, force: true, immediately: true);
		SetHeroListActive();
		TableComponent<CellIconUnit> moduleTable = m_leftHeroGrid.ModuleTable;
		if (moduleTable != null && moduleTable.TryGetCell(num, out var cell) && cell?.bind != null)
		{
			LButton lButton = cell.bind.Get<LButton>("onClick");
			if (lButton != null)
			{
				navigationArea.CurrentSelectableObj = lButton.gameObject;
			}
		}
	}

	private void OnAddHeroCell(GameObject go, int index, bool isReload, CellIconUnit cell)
	{
		if (cell != null && cell.scriptObject != null && index >= 0 && index < m_heroUidList.Count)
		{
			ulong num = m_heroUidList.get_Item(index);
			cell.ManulBindData(num);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemType", 1);
			luaTable.Set("guid", num);
			luaTable.Set("ignorePet", value: true);
			luaTable.Set("callback", m_onClickHeroCellAction);
			cell.SetHeroDataContent(num, luaTable);
		}
	}

	private void OnClickHeroCell(LuaTable cell)
	{
		PagePetDuelMain parentPage = m_parentPage;
		if (cell == null)
		{
			return;
		}
		LuaTable luaTable = cell.SafeGet<LuaTable>("bind");
		if (luaTable == null)
		{
			return;
		}
		ulong num = luaTable.SafeGet<ulong>("guid");
		if (parentPage == null)
		{
			MJLog.LogError("ModulePetDuelHeroEdit 宿主页面为空", ELogModule.KiboDuel);
			return;
		}
		if (parentPage.SelectHeroGuid != (long)num)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_CHAR_Role_Choose");
			int num2 = AzurWorld.heroMgr.GetHero(num)?.configId ?? 0;
			LuaShitManager.GetTable("L_HeroVoiceManager").DoAction("playHeroVoice", $"Play_VO_System_{num2}_Forming");
		}
		parentPage.SelectHeroGuid = (long)num;
		parentPage.OnHeroCellClick(num);
		SetHeroListActive();
	}

	private void SetHeroListActive()
	{
		PagePetDuelMain parentPage = m_parentPage;
		if (parentPage == null)
		{
			return;
		}
		Dictionary<GameObject, CellIconUnit> cells = m_leftHeroGrid.GetCells();
		if (cells == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellIconUnit> item in cells)
		{
			CellIconUnit value = item.Value;
			value?.SetSelectedShow(value.Guid == (ulong)parentPage.SelectHeroGuid);
		}
	}

	private void OnClickSaveHeroEdit()
	{
		m_parentPage?.OnSaveHeroEdit();
	}

	public void PlayEnterAnim()
	{
		m_heroEditBGAnim?.Play("anim_commonbg_in3");
		m_rootHeroEditAnim?.Play("anim_root_heroEdit");
	}
}
