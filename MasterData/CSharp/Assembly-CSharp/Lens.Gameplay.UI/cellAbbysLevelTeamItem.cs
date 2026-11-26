using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellAbbysLevelTeamItem : UIModule
{
	private enum EnemyType
	{
		None,
		Boss,
		Elite,
		Normal
	}

	private const string TXT_LEVEL = "txt_level";

	private const string TXT_NAME = "txt_name";

	private const string ACTIVE_STATE = "active_state";

	private const string BTN_BOSSUNFOCLOCK = "btn_bossInfoClick";

	private const string LIST_TEAM = "list_team";

	private const string LIST_ELM = "list_elm";

	private const string ACTIVE_FINISH = "active_finish";

	private const string OBJ_BUFFNODE = "obj_buffNode";

	private const string BTN_BUFFSELECT = "btn_buffSelect";

	private const string IMG_BUFFICON = "img_buffIcon";

	private const string ACTIVE_BUFFLIGHT = "active_buffLight";

	private const string BTN_PRESETTEAM = "btn_presetTeam";

	private const string ACTIVE_GOINFO = "active_goInfo";

	private const string COLOR_BOSSICON = "color_bossIcon";

	private const string OPSITION_BOSSICONPOS = "position_bossIconPos";

	private const string INTERACTABLE_BTNBOSSINFO = "interactable_btnBossInfo";

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_activeSatet;

	private LButtonBinderWrap<UnityAction> m_btnBossInfoClick;

	private LListBinderModuleWrap<cellAbbysRoleItem> m_llistTeam;

	private LListBinderModuleWrap<cellAbbysBossElementIcon> m_ElmTeam;

	private GameObjectBinderWrapBool m_activeFinish;

	private GameObjectBinderWrapBool m_objBuffNode;

	private LButtonBinderWrap<UnityAction> m_btnBuffSelect;

	private LImageBinderWrap<string> m_imgBuffIcon;

	private GameObjectBinderWrapBool m_activeBuffLight;

	private LButtonBinderWrap<UnityAction> m_btnPresetTeam;

	private GameObjectBinderWrapBool m_activeGoInfo;

	private LImageBinderWrapColor m_colorBossIcon;

	private RectTransformBinderWrapVector2 m_bossIconPos;

	private LButtonBinderWrapBool m_interactableBtnBossInfo;

	private const string IMG_BOSSICON = "img_bossIcon";

	private LImage m_imgBossIcon;

	private const int ROLE_COUNT = 3;

	private AbbysChallengeData m_abbysChallengeData;

	private AbbysChallengeData m_ownChallengeData;

	private bool m_usePreviousLevelServerTeam;

	private int m_dungeonid;

	private int m_teamIndex;

	private TDDungeon m_DungeonConfig;

	private TDAbbysLevel m_LevelConfig;

	private AbbysStore m_abbysStore;

	private int m_level;

	private bool isCanEdit;

	private List<cellAbbysRoleItem> m_roleList;

	private AbbysTeamNode m_teamNode;

	private float m_anchoredPositionY;

	private uint m_rotationId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBossIcon = bind.GetComponent<LImage>("img_bossIcon");
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_btnBossInfoClick = new LButtonBinderWrap<UnityAction>("btn_bossInfoClick", bind);
		m_activeSatet = new GameObjectBinderWrapBool("active_state", bind);
		m_llistTeam = new LListBinderModuleWrap<cellAbbysRoleItem>("list_team", bind, this);
		m_ElmTeam = new LListBinderModuleWrap<cellAbbysBossElementIcon>("list_elm", bind, this);
		m_activeFinish = new GameObjectBinderWrapBool("active_finish", bind);
		m_objBuffNode = new GameObjectBinderWrapBool("obj_buffNode", bind);
		m_btnBuffSelect = new LButtonBinderWrap<UnityAction>("btn_buffSelect", bind);
		m_imgBuffIcon = new LImageBinderWrap<string>("img_buffIcon", bind);
		m_activeBuffLight = new GameObjectBinderWrapBool("active_buffLight", bind);
		m_btnPresetTeam = new LButtonBinderWrap<UnityAction>("btn_presetTeam", bind);
		m_activeGoInfo = new GameObjectBinderWrapBool("active_goInfo", bind);
		m_colorBossIcon = new LImageBinderWrapColor("color_bossIcon", bind);
		m_bossIconPos = new RectTransformBinderWrapVector2("position_bossIconPos", bind);
		m_interactableBtnBossInfo = new LButtonBinderWrapBool("interactable_btnBossInfo", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_llistTeam.Dispose();
		m_ElmTeam.Dispose();
	}

	public override void Created()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_btnBossInfoClick.Add = OnClickBossInfo;
		m_btnBuffSelect.Add = OnSelectBuff;
		m_btnPresetTeam.Add = OnSelectTeam;
		m_llistTeam.SetOnAddAction(OnSetTeam);
		m_ElmTeam.SetOnAddAction(OnSetElm);
		m_anchoredPositionY = m_imgBossIcon.rectTransform.anchoredPosition.y;
		m_roleList = new List<cellAbbysRoleItem>();
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.AbbysEditSelectBuff, OnRefreshBuff);
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.AbbysSelectPresetTeam, OnSelectPresetTeam);
		navigationBinding.m_ModuleName = $"cellAbbysLevelTeamItem_{gameObject.transform.GetSiblingIndex()}";
		navigationBinding.enabled = false;
		navigationBinding.enabled = true;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (ShouldSaveLocalTeamData())
		{
			if (m_usePreviousLevelServerTeam)
			{
				pageAbbysLevelPreparation obj = GetSourcePage() as pageAbbysLevelPreparation;
				if (obj == null || !obj.IsAbyssReconfigure)
				{
					PersistCarriedFormationLocalData();
					goto IL_0040;
				}
			}
			OnSetSlotLocelValue();
		}
		goto IL_0040;
		IL_0040:
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.AbbysEditSelectBuff, OnRefreshBuff);
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.AbbysSelectPresetTeam, OnSelectPresetTeam);
		m_teamNode = null;
	}

	private void OnSelectBuff()
	{
		if ((!(GetSourcePage() is pageAbbysLevelPreparation pageAbbysLevelPreparation2) || !pageAbbysLevelPreparation2.TryHandleRotationExpired()) && isCanEdit)
		{
			AzurWorld.abbysManager.DispatchEditTeam(3, m_teamIndex, -1, parent as moduleAbbysLevelTeam);
			OnSetBuffSelectState(state: true);
		}
	}

	private void OnSelectTeam()
	{
		if ((!(GetSourcePage() is pageAbbysLevelPreparation pageAbbysLevelPreparation2) || !pageAbbysLevelPreparation2.TryHandleRotationExpired()) && m_abbysStore.editPresetTeam)
		{
			m_abbysStore.currtenEditTeamIndex = m_teamIndex;
			if (parent is moduleAbbysLevelTeam moduleAbbysLevelTeam2)
			{
				moduleAbbysLevelTeam2.OnRefreshTeamSelectAllState(m_abbysStore.currtenEditTeamIndex);
			}
		}
	}

	private void OnRefreshBuff(EAbbysEvents id, VarList args)
	{
		args.GetInt(0);
		int num = args.GetInt(1);
		if (m_teamIndex == num)
		{
			RefreshBuff();
		}
	}

	private void OnSelectPresetTeam(EAbbysEvents id, VarList args)
	{
		AbyssModeType mode = (AbyssModeType)m_LevelConfig.mode;
		for (int i = 0; i < m_roleList.Count; i++)
		{
			cellAbbysRoleItem cellAbbysRoleItem2 = m_roleList.get_Item(i);
			AbbysSlotNode slotNode = m_abbysStore.AbbysRootNode.GetSlotNode(mode, m_level, m_teamIndex, cellAbbysRoleItem2.SlotIndex);
			if (slotNode != null)
			{
				cellAbbysRoleItem2.RefreshPresetTeamSlot(slotNode);
			}
		}
	}

	private void OnSetElm(GameObject obj, int index, bool flag, cellAbbysBossElementIcon cell)
	{
		cell.RefreshUI(m_LevelConfig.recommandAttr.get_Item(m_teamIndex).get_Item(index));
	}

	private void OnSetTeam(GameObject obj, int index, bool flag, cellAbbysRoleItem cell)
	{
		TeamSlotData teamSlotData = null;
		if (m_abbysChallengeData != null)
		{
			teamSlotData = m_abbysChallengeData.GetTeamSlotData(index);
		}
		AbyssModeType mode = (AbyssModeType)m_LevelConfig.mode;
		bool flag2 = GetSourcePage() is pageAbbysLevelPreparation pageAbbysLevelPreparation2 && pageAbbysLevelPreparation2.IsAbyssReconfigure;
		ulong num = m_abbysStore.AbbysRootNode.ResolveSlotHeroGuid(mode, m_level, m_teamIndex, index, teamSlotData, flag2);
		ulong num2 = m_abbysStore.AbbysRootNode.ResolveSlotPetGuid(mode, m_level, m_teamIndex, index, teamSlotData, flag2);
		if (m_usePreviousLevelServerTeam && teamSlotData != null && !flag2)
		{
			TeamSlotData teamSlotData2 = m_ownChallengeData?.GetTeamSlotData(index);
			num = UsePreviousServerGuid(num, teamSlotData2?.heroGuid ?? 0, teamSlotData.heroGuid);
			num2 = UsePreviousServerGuid(num2, teamSlotData2?.petGuid ?? 0, teamSlotData.petGuid);
		}
		bool isHeroDead = IsProgressSlotHeroDead(mode, index);
		m_roleList.Add(cell);
		cell.OnRefreshCell(mode, m_level, m_teamIndex, num, num2, index, isCanEdit, isHeroDead);
	}

	private bool IsProgressSlotHeroDead(AbyssModeType mode, int slotIndex)
	{
		if (m_abbysStore.HasInterRoomProgress() && m_abbysStore.IsAbyssProgressLevel(mode, (uint)m_LevelConfig.id) && m_abbysChallengeData != null)
		{
			pageAbbysLevelPreparation obj = GetSourcePage() as pageAbbysLevelPreparation;
			if (obj == null || !obj.IsAbyssReconfigure || m_abbysChallengeData.GetTeamSlotData(slotIndex)?.heroGuid == m_abbysStore.AbbysRootNode.GetSlotNode(mode, m_level, m_teamIndex, slotIndex)?.HeroSlot.Guid)
			{
				return m_abbysChallengeData.IsSlotHeroDead(slotIndex);
			}
		}
		return false;
	}

	private void OnSetSlotLocelValue()
	{
		m_teamNode.OnSetLocelKey();
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			role.OnSetSlotLocelValue();
		}
	}

	public void OnRefreshTeam(TDAbbysLevel config, int index, AbbysChallengeData abbysChallengeData, AbbysChallengeData ownChallengeData, bool usePreviousLevelServerTeam, int level, bool canEdit, int curFightRoadIndex)
	{
		m_LevelConfig = config;
		m_teamIndex = index;
		m_dungeonid = config.dungeonId.get_Item(index);
		m_abbysChallengeData = abbysChallengeData;
		m_ownChallengeData = ownChallengeData;
		m_usePreviousLevelServerTeam = usePreviousLevelServerTeam;
		m_level = level;
		isCanEdit = canEdit;
		m_rotationId = (m_abbysStore.AbbysLevelData?.rotationModeBaseData?.rotation_id).GetValueOrDefault();
		m_llistTeam.Count = 3;
		bool flag = abbysChallengeData != null && abbysChallengeData.dungeonId == m_dungeonid && abbysChallengeData.challengeSuccessed && curFightRoadIndex > index && m_abbysStore.IsAbyssProgressLevel((AbyssModeType)m_LevelConfig.mode, (uint)m_LevelConfig.id);
		m_activeFinish.Value = flag;
		m_activeGoInfo.Value = !flag;
		ColorUtility.TryParseHtmlString(flag ? "#808080" : "#FFFFFF", out var color);
		m_colorBossIcon.Value = color;
		int num = ((m_LevelConfig.offset.Count > 0) ? m_LevelConfig.offset.get_Item(m_teamIndex) : 0);
		m_bossIconPos.Value = new Vector2(m_imgBossIcon.rectTransform.anchoredPosition.x, m_anchoredPositionY + (float)num);
		m_objBuffNode.Value = config.mode == 3;
		m_teamNode = m_abbysStore.AbbysRootNode.GetTeamNode((AbyssModeType)m_LevelConfig.mode, m_level, m_teamIndex);
		RefreshUI();
	}

	private void PersistCarriedFormationLocalData()
	{
		AbyssModeType mode = (AbyssModeType)m_LevelConfig.mode;
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			TeamSlotData teamSlotData = m_abbysChallengeData?.GetTeamSlotData(role.SlotIndex);
			ulong num = teamSlotData?.heroGuid ?? 0;
			ulong num2 = teamSlotData?.petGuid ?? 0;
			AbbysSlotNode slotNode = m_abbysStore.AbbysRootNode.GetSlotNode(mode, m_level, m_teamIndex, role.SlotIndex);
			if (slotNode != null)
			{
				if (role.HeroGuid == num)
				{
					slotNode.HeroSlot.RemoveLocalKey();
				}
				else
				{
					slotNode.HeroSlot.OnSetLocelKey();
				}
				if (role.PetGuid == num2)
				{
					slotNode.PetSlot.RemoveLocalKey();
				}
				else
				{
					slotNode.PetSlot.OnSetLocelKey();
				}
			}
		}
		if (m_teamNode != null)
		{
			int num3 = (int)(m_abbysChallengeData?.buffId ?? 0);
			if (m_teamNode.BuffId == num3)
			{
				m_teamNode.ClearLocalBuffKey();
			}
			else
			{
				m_teamNode.OnSetLocelKey();
			}
		}
	}

	private static ulong UsePreviousServerGuid(ulong resolvedGuid, ulong ownServerGuid, ulong previousServerGuid)
	{
		if (resolvedGuid == ownServerGuid && ownServerGuid != previousServerGuid)
		{
			return previousServerGuid;
		}
		return resolvedGuid;
	}

	private bool ShouldSaveLocalTeamData()
	{
		if (GetSourcePage() is pageAbbysLevelPreparation { ShouldSaveTeamData: false })
		{
			return false;
		}
		if (m_LevelConfig.mode != 3)
		{
			return true;
		}
		uint valueOrDefault = (m_abbysStore.AbbysLevelData?.rotationModeBaseData?.rotation_id).GetValueOrDefault();
		return m_rotationId == valueOrDefault;
	}

	private void RefreshUI()
	{
		m_DungeonConfig = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_dungeonid);
		m_txtLevel.Value = $"Lv.{m_DungeonConfig.diffType}";
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_LevelConfig.boss.get_Item(m_teamIndex));
		m_imgBossIcon.LoadSprite("Assets/ResourcesAssets/" + m_LevelConfig.bossArtResource.get_Item(m_teamIndex).get_Item(0), isAtlas: false);
		if (data != null)
		{
			m_txtName.Value = data.name.value;
		}
		m_ElmTeam.Count = m_LevelConfig.recommandAttr.get_Item(m_teamIndex).Count;
		AbyssModeType mode = (AbyssModeType)m_LevelConfig.mode;
		bool flag = GetSourcePage() is pageAbbysLevelPreparation pageAbbysLevelPreparation2 && pageAbbysLevelPreparation2.IsAbyssReconfigure;
		int num = ((!flag) ? m_abbysStore.AbbysRootNode.ResolveTeamBuffId(mode, m_level, m_teamIndex, m_abbysChallengeData, preferRuntimeNode: false) : (m_teamNode?.BuffId ?? ((int)(m_abbysChallengeData?.buffId ?? 0))));
		if (m_usePreviousLevelServerTeam && !flag)
		{
			int num2 = (int)(m_ownChallengeData?.buffId ?? 0);
			int num3 = (int)(m_abbysChallengeData?.buffId ?? 0);
			if (num == num2 && num2 != num3)
			{
				num = num3;
			}
		}
		if (m_teamNode != null)
		{
			m_teamNode.BuffId = num;
		}
		RefreshBuff();
	}

	private void RefreshBuff()
	{
		if (m_LevelConfig.mode != 3)
		{
			return;
		}
		if (m_teamNode == null)
		{
			if (m_abbysChallengeData != null && m_abbysChallengeData.buffId != 0)
			{
				TDAbbysBuff data = TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData((int)m_abbysChallengeData.buffId);
				m_imgBuffIcon.Value = null;
				if (data != default(TDAbbysBuff))
				{
					m_imgBuffIcon.Value = data.icon[0];
					m_teamNode.BuffId = data.id;
				}
			}
		}
		else if (m_teamNode.BuffId > 0)
		{
			TDAbbysBuff data2 = TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData(m_teamNode.BuffId);
			m_imgBuffIcon.Value = data2.icon[0];
		}
		else
		{
			m_imgBuffIcon.Value = null;
		}
		AzurWorld.abbysManager.DispatchSlotUIChange();
	}

	private void OnClickBossInfo()
	{
		if (!(GetSourcePage() is pageAbbysLevelPreparation pageAbbysLevelPreparation2) || !pageAbbysLevelPreparation2.TryHandleRotationExpired())
		{
			ArgeAbbysEnemyDetailOption argeAbbysEnemyDetailOption = new ArgeAbbysEnemyDetailOption
			{
				abyssMode = (AbyssModeType)m_LevelConfig.mode,
				m_levelId = m_LevelConfig.id,
				teamIndex = m_teamIndex
			};
			UIManager.Open("pageAbbysEnemyDetail", argeAbbysEnemyDetailOption);
		}
	}

	public void OnSetSelectState(bool state)
	{
		m_activeSatet.Value = state;
	}

	public void OnSetBuffSelectState(bool state)
	{
		m_activeBuffLight.Value = state;
	}

	public void SetClickInteractable(bool interactable)
	{
		m_interactableBtnBossInfo.Value = interactable;
	}

	public cellAbbysRoleItem getEditorHoldInfo(GameObject go, bool isChange)
	{
		cellAbbysRoleItem cellAbbysRoleItem2 = null;
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (cellAbbysRoleItem2 == null)
			{
				cellAbbysRoleItem2 = role.GetEditorHoldInfo(go, isChange);
				continue;
			}
			break;
		}
		return cellAbbysRoleItem2;
	}

	public cellAbbysRoleItem GethHeroUIByGuid(ulong guid)
	{
		cellAbbysRoleItem result = null;
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (role.HeroGuid == guid)
			{
				result = role;
				break;
			}
		}
		return result;
	}

	public cellAbbysRoleItem GethPetUIByGuid(ulong guid)
	{
		cellAbbysRoleItem result = null;
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (role.PetGuid == guid)
			{
				result = role;
				break;
			}
		}
		return result;
	}

	public void SetSlotLightUI(bool state)
	{
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			role.RefreshSelectLightState(state);
		}
	}

	public cellAbbysRoleItem GetSlotUIByIndex(int index)
	{
		cellAbbysRoleItem result = null;
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (role.SlotIndex == index)
			{
				result = role;
				break;
			}
		}
		return result;
	}

	public bool CheckHaveHero()
	{
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (role.HeroGuid != 0L)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHavePet()
	{
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (role.PetGuid != 0L)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckSoltIsAllEquip()
	{
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (role.HeroGuid == 0L || role.PetGuid == 0L)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckPetCarryRole()
	{
		foreach (cellAbbysRoleItem role in m_roleList)
		{
			if (role.HeroGuid == 0L && role.PetGuid != 0L)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckRotationModeBuff()
	{
		if (m_abbysStore.CheckRotationModeIsOpen() && (m_teamNode == null || m_teamNode.BuffId == 0) && m_objBuffNode.Value)
		{
			return false;
		}
		return true;
	}

	public void ResetSoltCell()
	{
		for (int i = 0; i < m_roleList.Count; i++)
		{
			cellAbbysRoleItem cellAbbysRoleItem2 = m_roleList.get_Item(i);
			AbyssModeType mode = (AbyssModeType)m_LevelConfig.mode;
			cellAbbysRoleItem2.OnRefreshCell(mode, m_level, m_teamIndex, 0uL, 0uL, i, isCanEdit);
		}
		if (m_teamNode != null)
		{
			m_teamNode.BuffId = 0;
			RefreshBuff();
		}
	}
}
