using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PageSelectPetDuelLevel;

[CSPage("PageSelectPetDuelLevel")]
public class PageSelectPetDuelLevel : Page
{
	private const string LIST_LEVEL = "listLevel";

	private const string ON_CLICK_CONFIRM = "onClickConfirm";

	private const string ACTIVE_ENTER = "active_enter";

	private const string ACTIVE_LOCK = "active_lock";

	private LListBinderModuleWrap<CellPetDuelLevel> m_listLevel;

	private LButtonBinderWrap<UnityAction> m_onClickConfirm;

	private GameObjectBinderWrapBool m_activeEnter;

	private GameObjectBinderWrapBool m_activeLock;

	private List<CellPetDuelLevel> allLevelCell = new List<CellPetDuelLevel>();

	private int curSelectLevel;

	private List<int> duelLevelIds = new List<int>();

	private int groupId;

	private bool canEnter;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listLevel = new LListBinderModuleWrap<CellPetDuelLevel>("listLevel", bind, this);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClickConfirm", bind);
		m_activeEnter = new GameObjectBinderWrapBool("active_enter", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listLevel.Dispose();
	}

	public override void Created()
	{
		m_onClickConfirm.Add = OnClickEnter;
		m_listLevel.SetOnAddAction(AddLevelCell);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitData();
		InitList();
		if (duelLevelIds.Count > 0)
		{
			OnClickCell(GetCurrentDuelLevelId());
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (duelLevelIds.Count > 0)
		{
			OnClickCell(GetCurrentDuelLevelId());
		}
		FocusCurrentLevel();
	}

	private int GetCurrentDuelLevelId()
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		foreach (int duelLevelId in duelLevelIds)
		{
			if (store.GetIsUnlock(duelLevelId) && !store.GetIsSuccess(duelLevelId))
			{
				return duelLevelId;
			}
		}
		List<int> list = duelLevelIds;
		return list.get_Item(list.Count - 1);
	}

	private void FocusCurrentLevel()
	{
		if (InputManager.IsEnableGamePad && !(navigationBinding == null))
		{
			int num = duelLevelIds.IndexOf(curSelectLevel);
			if (num >= 0)
			{
				navigationBinding.SetOneShotSelectedIndex("Default", num);
			}
		}
	}

	private void InitData()
	{
		if (!(options is PageSelectPetDuelLevelParams pageSelectPetDuelLevelParams))
		{
			return;
		}
		groupId = pageSelectPetDuelLevelParams.kiboDuelGroupId;
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(groupId);
		if (!(data != default(TDKiboDuelNpcLevelGroup)))
		{
			return;
		}
		foreach (int item in data.levelGroup)
		{
			if (!StoreManager.GetStore<KiBoDuelStore>().IsUnlockAreaLevel(item))
			{
				break;
			}
			duelLevelIds.Add(item);
		}
	}

	private void InitList()
	{
		m_listLevel.Count = duelLevelIds.Count;
	}

	public void AddLevelCell(GameObject go, int index, bool isActive, CellPetDuelLevel cell)
	{
		if (go != null && duelLevelIds.Count > 0 && index >= 0 && index < duelLevelIds.Count)
		{
			allLevelCell.Add(cell);
			int levelId = duelLevelIds.get_Item(index);
			cell.SetData(levelId, groupId);
			cell.SetCallback(OnClickCell, OnClickEnter);
			cell.RefreshSelect(curSelectLevel);
		}
	}

	private void OnClickCell(int levelId)
	{
		curSelectLevel = levelId;
		foreach (CellPetDuelLevel item in allLevelCell)
		{
			item.RefreshSelect(curSelectLevel);
		}
		RefreshBtn();
	}

	private void RefreshBtn()
	{
		bool isUnlockLevelInGroup = StoreManager.GetStore<KiBoDuelStore>().GetIsUnlockLevelInGroup(curSelectLevel, groupId);
		canEnter = isUnlockLevelInGroup;
		m_activeEnter.Value = canEnter;
		m_activeLock.Value = !canEnter;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public void OnClickEnter()
	{
		if (canEnter)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("levelId", curSelectLevel);
			UIManager.Open("pagePetDuelMain", luaOptions);
		}
	}
}
