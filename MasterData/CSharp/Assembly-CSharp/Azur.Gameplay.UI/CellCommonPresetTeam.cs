using System;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Azur.Gameplay.UI;

public class CellCommonPresetTeam : UIModule
{
	protected const string BTN_CLICK = "btn_click";

	protected const string TXT_TEAM_NUMBER = "txt_teamNumber";

	protected const string TXT_TEAM_NAME = "txt_teamName";

	protected const string GO_SINGLE_USED_FLAG = "go_singleUsedFlag";

	protected const string GO_SELECTED = "go_selected";

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTeamNumber;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTeamName;

	protected GameObjectBinderWrapBool m_goSingleUsedFlag;

	protected GameObjectBinderWrapBool m_goSelected;

	protected const string LIST_HERO = "list_hero";

	protected const string LIST_PET = "list_pet";

	protected LList m_listHero;

	protected LList m_listPet;

	private PresetTeam m_teamInfo;

	private TableComponent<CellIconUnit> m_heroTable;

	private TableComponent<CellPixelPetFormation> m_petTable;

	private Action<PresetTeam> m_clickCallBack;

	private Func<PresetTeam, int> m_getTeamIndexCallback;

	public Func<ulong, int> m_getTeamIndexByGuid;

	private ETeamEditGroupType m_type;

	public int TeamIndex => m_teamInfo.index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listHero = bind.GetComponent<LList>("list_hero");
		m_listPet = bind.GetComponent<LList>("list_pet");
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_txtTeamNumber = new LTextMeshProUGUIBinderWrap<string>("txt_teamNumber", bind);
		m_txtTeamName = new LTextMeshProUGUIBinderWrap<string>("txt_teamName", bind);
		m_goSingleUsedFlag = new GameObjectBinderWrapBool("go_singleUsedFlag", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
	}

	public override void Created()
	{
		InitField();
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitField()
	{
		m_heroTable = AddComponent<TableComponent<CellIconUnit>>();
		m_petTable = AddComponent<TableComponent<CellPixelPetFormation>>();
	}

	private void InitUIEvents()
	{
		m_btnClick.Add = OnClickTeam;
		LList listHero = m_listHero;
		listHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listHero.onAddHandler, new Action<GameObject, int, bool>(OnHeroCellAdd));
		LList listPet = m_listPet;
		listPet.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listPet.onAddHandler, new Action<GameObject, int, bool>(OnPetCellAdd));
	}

	public void RefreshByData(PresetTeam teamInfo, Action<PresetTeam> callback, Func<PresetTeam, int> getTeamIndexCallback, Func<ulong, int> getTeamIndexByGuid, ETeamEditGroupType editType)
	{
		m_teamInfo = teamInfo;
		m_clickCallBack = callback;
		m_getTeamIndexCallback = getTeamIndexCallback;
		m_getTeamIndexByGuid = getTeamIndexByGuid;
		m_type = editType;
		RefreshUI();
	}

	public void RefreshSelected(int index)
	{
		m_goSelected.Value = m_teamInfo.index == index;
	}

	private void OnClickTeam()
	{
		m_clickCallBack(m_teamInfo);
	}

	private void OnHeroCellAdd(GameObject go, int index, bool isReload)
	{
		if (m_teamInfo == null || m_teamInfo.slotDatas == null || m_teamInfo.slotDatas.Count <= index)
		{
			return;
		}
		TeamSlotData teamSlotData = m_teamInfo.slotDatas.get_Item(index);
		CellIconUnit cellIconUnit = m_heroTable.Spawn(go, index);
		ulong heroGuid = teamSlotData.heroGuid;
		int value = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid)?.configId ?? 0;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemType", 1);
		luaTable.Set("itemId", value);
		luaTable.Set("guid", heroGuid);
		luaTable.Set("heroIndex", index + 1);
		cellIconUnit.ManulBindData(heroGuid);
		cellIconUnit.SetHeroDataContent(heroGuid, luaTable);
		cellIconUnit.SetSelectedShow(isSelected: false);
		cellIconUnit.SetOnTeamShow(isOnTeam: false);
		if (m_type == ETeamEditGroupType.Multiple && m_getTeamIndexByGuid != null)
		{
			int num = m_getTeamIndexByGuid(heroGuid);
			if (num >= 0)
			{
				cellIconUnit.SetOnTeamShow(isOnTeam: true, num + 1);
			}
		}
	}

	private void OnPetCellAdd(GameObject go, int index, bool isReload)
	{
		if (m_teamInfo == null || m_teamInfo.slotDatas == null || m_teamInfo.slotDatas.Count <= index)
		{
			return;
		}
		TeamSlotData teamSlotData = m_teamInfo.slotDatas.get_Item(index);
		CellPixelPetFormation cellPixelPetFormation = m_petTable.Spawn(go, index);
		ulong petGuid = teamSlotData.petGuid;
		int itemId = StoreManager.GetStore<PetStore>().GetPet(petGuid)?.configId ?? 0;
		cellPixelPetFormation.SyncBindData(5, itemId, petGuid);
		cellPixelPetFormation.SetPageType(3);
		cellPixelPetFormation.RefreshView();
		cellPixelPetFormation.SetSelected(isSelected: false);
		cellPixelPetFormation.SetOnTeamShow(isOnTeam: false);
		if (m_type == ETeamEditGroupType.Multiple && m_getTeamIndexByGuid != null)
		{
			int num = m_getTeamIndexByGuid(petGuid);
			if (num >= 0)
			{
				cellPixelPetFormation.SetOnTeamShow(isOnTeam: true, num + 1);
			}
		}
	}

	private void RefreshUI()
	{
		if (m_teamInfo != null)
		{
			int index = m_teamInfo.index;
			m_txtTeamNumber.Value = ((index < 10) ? ("0" + index) : index.ToString());
			m_txtTeamName.Value = m_teamInfo.teamName;
			int count = m_teamInfo.slotDatas.Count;
			m_listHero.totalCount = count;
			m_listHero.ReloadData();
			m_listPet.totalCount = count;
			m_listPet.ReloadData();
			RefreshUsedInfo();
		}
	}

	public void RefreshUsedInfo()
	{
		if (m_getTeamIndexCallback != null)
		{
			bool value = m_getTeamIndexCallback(m_teamInfo) >= 0;
			m_goSingleUsedFlag.Value = value;
		}
	}
}
