using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleAbbysLevelTeam : UIModule
{
	private const string LIST_TEAM = "list_team";

	private LListBinderModuleWrap<cellAbbysLevelTeamItem> m_listTeam;

	private TDAbbysLevel m_levelCfg;

	private List<AbbysChallengeData> m_list;

	private List<AbbysChallengeData> m_lastLevelList;

	private bool m_isInherited;

	private List<cellAbbysLevelTeamItem> m_cellList;

	private int m_level;

	private int m_curFightRoadIndex;

	private bool m_isCanEdit;

	private AbbysStore m_abbysStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTeam = new LListBinderModuleWrap<cellAbbysLevelTeamItem>("list_team", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTeam.Dispose();
	}

	public override void Created()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_listTeam.SetOnAddAction(OnRefreshTeam);
		m_cellList = new List<cellAbbysLevelTeamItem>();
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.AbbysRefreshPrestTeamState, OnRefreshPresetTeamState);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.AbbysRefreshPrestTeamState, OnRefreshPresetTeamState);
	}

	public void InitModule(TDAbbysLevel levelCfg, List<AbbysChallengeData> list, List<AbbysChallengeData> lastLevelList, int level, bool canEdit, int curFightRoadIndex)
	{
		m_levelCfg = levelCfg;
		m_list = list;
		m_lastLevelList = lastLevelList;
		m_isInherited = levelCfg.mode == 3 && (m_abbysStore.AbbysLevelData.GetSingleLevelInfo(AbyssModeType.AbyssModeRotation, (uint)levelCfg.id)?.inherited ?? false);
		m_level = level;
		m_isCanEdit = canEdit;
		m_curFightRoadIndex = curFightRoadIndex;
		m_cellList.Clear();
		m_listTeam.Count = levelCfg.dungeonId.Count;
	}

	private void OnRefreshTeam(GameObject obj, int index, bool flag, cellAbbysLevelTeamItem cell)
	{
		AbbysChallengeData teamChallengeData = GetTeamChallengeData(index, out var usePreviousLevelServerTeam);
		AbbysChallengeData ownChallengeData = null;
		if (usePreviousLevelServerTeam && m_list != null && m_list.Count > index)
		{
			ownChallengeData = m_list.get_Item(index);
		}
		cell.OnRefreshTeam(m_levelCfg, index, teamChallengeData, ownChallengeData, usePreviousLevelServerTeam, m_level, m_isCanEdit, m_curFightRoadIndex);
		m_cellList.Add(cell);
	}

	private AbbysChallengeData GetTeamChallengeData(int index, out bool usePreviousLevelServerTeam)
	{
		usePreviousLevelServerTeam = false;
		if (IsCurrentInterRoomProgressLevel() && m_list != null && m_list.Count > index)
		{
			return m_list.get_Item(index);
		}
		if (m_isInherited && m_level > 1)
		{
			if (CanUseChallengedPreviousLevelTeam() && m_lastLevelList.Count > index)
			{
				usePreviousLevelServerTeam = true;
				return m_lastLevelList.get_Item(index);
			}
			if (m_list != null && m_list.Count > index)
			{
				return m_list.get_Item(index);
			}
			return null;
		}
		if (m_list != null && m_list.Count > index)
		{
			return m_list.get_Item(index);
		}
		if (HasCompleteLastLevelSlots() && m_lastLevelList.Count > index)
		{
			return m_lastLevelList.get_Item(index);
		}
		return null;
	}

	private bool CanUseChallengedPreviousLevelTeam()
	{
		if (!HasCompleteLastLevelSlots() || m_levelCfg == null || m_level <= 1)
		{
			return false;
		}
		TDAbbysTime rotateModeTimeCfg = m_abbysStore.GetRotateModeTimeCfg();
		if (rotateModeTimeCfg.id == 0)
		{
			return false;
		}
		List<int> level = rotateModeTimeCfg.level;
		if (level == null || level.Count < m_level - 1)
		{
			return false;
		}
		int levelId = level.get_Item(m_level - 2);
		AbbysLevelItemData singleLevelInfo = m_abbysStore.AbbysLevelData.GetSingleLevelInfo(AbyssModeType.AbyssModeRotation, (uint)levelId);
		if (singleLevelInfo != null)
		{
			return !singleLevelInfo.inherited;
		}
		return false;
	}

	private bool HasCompleteLastLevelSlots()
	{
		if (m_lastLevelList == null)
		{
			return false;
		}
		for (int i = 0; i < m_lastLevelList.Count; i++)
		{
			if (m_lastLevelList.get_Item(i) == null || m_lastLevelList.get_Item(i).teamSlots == null || m_lastLevelList.get_Item(i).teamSlots.Count == 0)
			{
				return false;
			}
		}
		return m_lastLevelList.Count > 0;
	}

	private bool IsCurrentInterRoomProgressLevel()
	{
		if (m_abbysStore.TryGetInterRoomProgress(out var mode, out var levelId) && mode == (AbyssModeType)m_levelCfg.mode)
		{
			return levelId == (uint)m_levelCfg.id;
		}
		return false;
	}

	public void OnRefreshTeamSelectAllState(int teamIndex)
	{
		for (int i = 0; i < m_cellList.Count; i++)
		{
			OnSetCellSelectState(i, state: false);
		}
		OnSetCellSelectState(teamIndex, state: true);
	}

	public void OnSetCellSelectState(int index, bool state)
	{
		if (m_cellList.Count > index && index >= 0)
		{
			m_cellList.get_Item(index).OnSetSelectState(state);
		}
	}

	public void OnHideCellAllBuffLightState()
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			cell.OnSetBuffSelectState(state: false);
		}
	}

	public cellAbbysRoleItem getEditorHoldInfo(GameObject go, bool isChange)
	{
		cellAbbysRoleItem cellAbbysRoleItem2 = null;
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			if (cellAbbysRoleItem2 == null)
			{
				cellAbbysRoleItem2 = cell.getEditorHoldInfo(go, isChange);
				continue;
			}
			break;
		}
		return cellAbbysRoleItem2;
	}

	public cellAbbysRoleItem GetHeroSlotUIByGuid(ulong guid)
	{
		cellAbbysRoleItem cellAbbysRoleItem2 = null;
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			cellAbbysRoleItem2 = cell.GethHeroUIByGuid(guid);
			if (cellAbbysRoleItem2 != null)
			{
				break;
			}
		}
		return cellAbbysRoleItem2;
	}

	public cellAbbysRoleItem GetPetSlotUIByGuid(ulong guid)
	{
		cellAbbysRoleItem cellAbbysRoleItem2 = null;
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			cellAbbysRoleItem2 = cell.GethPetUIByGuid(guid);
			if (cellAbbysRoleItem2 != null)
			{
				break;
			}
		}
		return cellAbbysRoleItem2;
	}

	public void SetSlotLightUI(bool state)
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			cell.SetSlotLightUI(state);
		}
	}

	public void SetTeamItemClickInteractable(bool interactable)
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			cell.SetClickInteractable(interactable);
		}
	}

	public cellAbbysRoleItem GetSlotUIByIndex(int team, int index)
	{
		if (m_cellList.Count <= team || team < 0)
		{
			return null;
		}
		return m_cellList.get_Item(team).GetSlotUIByIndex(index);
	}

	public bool CheckHaveHero()
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			if (!cell.CheckHaveHero())
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckHaveData()
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			if (cell.CheckHaveHero())
			{
				return true;
			}
		}
		foreach (cellAbbysLevelTeamItem cell2 in m_cellList)
		{
			if (cell2.CheckHavePet())
			{
				return true;
			}
		}
		if (m_levelCfg.mode != 3)
		{
			return false;
		}
		foreach (cellAbbysLevelTeamItem cell3 in m_cellList)
		{
			if (cell3.CheckRotationModeBuff())
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckSoltIsAllEquip()
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			if (!cell.CheckSoltIsAllEquip())
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckPetCarryRole()
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			if (!cell.CheckPetCarryRole())
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckRotationModeBuff()
	{
		if (m_cellList.Count == 0)
		{
			return true;
		}
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			if (!cell.CheckRotationModeBuff())
			{
				return false;
			}
		}
		return true;
	}

	private void OnRefreshPresetTeamState(EAbbysEvents id, VarList args)
	{
		int num = args.GetInt(0);
		int count = m_levelCfg.dungeonId.Count;
		for (int i = 1; i <= count; i++)
		{
			int num2 = (num + i) % count;
			if (!m_cellList.get_Item(num2).CheckHaveHero())
			{
				m_abbysStore.currtenEditTeamIndex = num2;
				break;
			}
		}
		OnRefreshTeamSelectAllState(m_abbysStore.currtenEditTeamIndex);
	}

	public void ResetTeamItem()
	{
		foreach (cellAbbysLevelTeamItem cell in m_cellList)
		{
			cell.ResetSoltCell();
		}
	}
}
