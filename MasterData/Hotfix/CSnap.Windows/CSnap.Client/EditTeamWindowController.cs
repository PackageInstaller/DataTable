using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class EditTeamWindowController : AWindowController
{
	private MonoEditTeamWindowController monoData;

	private bool isFirstOpen = true;

	private ModelRole modelRole;

	private ModelTroop modelTroop;

	private int m_curSelectMemberId;

	private bool recordData;

	private RoleDetailsSort m_roleDetailsSortComp;

	private RoleDetailsFilter m_roleFilterComp;

	private List<RoleSort> roleList;

	private List<RoleSort> roleList4Show;

	private int[] m_aryRoleType;

	protected override void OnOpen()
	{
		if (modelRole == null)
		{
			modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		if (modelTroop == null)
		{
			modelTroop = ModelFacade4All.GetModel<ModelTroop>();
		}
		if (m_roleFilterComp == null)
		{
			m_roleFilterComp = monoData.RoleDetailsFilter?.GetComponent<RoleDetailsFilter>();
		}
		if (m_roleDetailsSortComp == null)
		{
			m_roleDetailsSortComp = monoData.RoleDetailsSort?.GetComponent<RoleDetailsSort>();
			m_roleDetailsSortComp?.SetArrowType(1);
		}
		Signals.Get<RefreshLobbyTroopMemberSignal>().AddListener(RefreshRoleList);
		Signals.Get<TroopOutSignal>().AddListener(OnTroopOutSignal);
		Signals.Get<TroopAudioSignal>().AddListener(TroopAudioSignal);
		Signals.Get<ReplaceTroopInvalidSignal>().AddListener(RefreshRoleList);
		monoData.transComTitleBar.GetComponent<ComTitleBar>().SetReturnCallBack(OnButtonReturnClick);
		Signals.Get<RoleListFilterChanged>().AddListener(FilterChanged);
		Signals.Get<RoleListSortChanged>().AddListener(OnSortChanged);
		Signals.Get<RoleTrialExpiredSignal>().AddListener(RoleExpiredRefresh);
		Signals.Get<SwitchRoleSkinSignal>().AddListener(RoleSkinChanged);
		Signals.Get<SwitchWeaponSkinSignal>().AddListener(RoleWeaponSkinChanged);
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		m_aryRoleType = new int[dataList.Count];
		int i = 0;
		for (int count = dataList.Count; i < count; i++)
		{
			m_aryRoleType[i] = dataList.get_Item(i).Id;
		}
		roleList = CollectionPool<List<RoleSort>, RoleSort>.Get();
		roleList4Show = CollectionPool<List<RoleSort>, RoleSort>.Get();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.EditTeam);
	}

	protected override void OnReset()
	{
		RefreshUI(isFirstOpen);
		isFirstOpen = false;
		recordData = false;
	}

	protected override void OnShow()
	{
		base.OnShow();
		ModelLobby model = ModelFacade4Lobby.GetModel<ModelLobby>();
		model.SetAllScenePrefabRenderVisible(enable: false);
		model.SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
	}

	protected override void OnClose()
	{
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(RefreshRoleList);
		Signals.Get<TroopOutSignal>().RemoveListener(OnTroopOutSignal);
		Signals.Get<TroopAudioSignal>().RemoveListener(TroopAudioSignal);
		Signals.Get<ReplaceTroopInvalidSignal>().RemoveListener(RefreshRoleList);
		Signals.Get<RoleListFilterChanged>().RemoveListener(FilterChanged);
		Signals.Get<RoleListSortChanged>().RemoveListener(OnSortChanged);
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(RoleExpiredRefresh);
		Signals.Get<SwitchRoleSkinSignal>().RemoveListener(RoleSkinChanged);
		Signals.Get<SwitchWeaponSkinSignal>().RemoveListener(RoleWeaponSkinChanged);
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Default);
		if (!recordData)
		{
			m_curSelectMemberId = 0;
		}
	}

	private void RefreshUI(bool isFirstOpen = false)
	{
		if (isFirstOpen)
		{
			m_roleFilterComp.SetCurFilter(int.MaxValue);
			m_roleDetailsSortComp.SetCurSort(RoleSortType.Level, RoleSortOrder.Descending);
		}
		else
		{
			m_roleFilterComp.SetCurFilter(m_roleFilterComp.m_value);
			RoleSortType sortType = m_roleDetailsSortComp.sortType;
			RoleSortOrder sortOrder = m_roleDetailsSortComp.sortOrder;
			m_roleDetailsSortComp.SetCurSort(sortType, sortOrder);
		}
		UIUtils.DoCamera(TbFormationCamera.Instance.GetTroopCameraData());
		m_curSelectMemberId = modelTroop.GetTroop().aryTroopInfo[0].id;
		RefreshRoleList(needRefresh: true);
	}

	private void RoleExpiredRefresh(RoleExpiredData roleExpiredData)
	{
		if (roleExpiredData.weaponSkinId == 0 && roleExpiredData.skinId == 0)
		{
			RefreshRoleListUI(m_curSelectMemberId == roleExpiredData.roleId);
		}
	}

	private void RoleSkinChanged(int roleId, int skinId)
	{
		if (m_curSelectMemberId == roleId)
		{
			RefreshRoleAvatar();
		}
	}

	private void RoleWeaponSkinChanged(int roleId, int skinId)
	{
		if (m_curSelectMemberId == roleId)
		{
			RefreshRoleAvatar();
		}
	}

	private void RefreshRoleList(bool needRefresh = false)
	{
		if (roleList == null)
		{
			roleList = CollectionPool<List<RoleSort>, RoleSort>.Get();
		}
		modelRole.GetOwnedRoleList(ref roleList, 1);
		if (roleList4Show == null)
		{
			roleList4Show = CollectionPool<List<RoleSort>, RoleSort>.Get();
		}
		else
		{
			roleList4Show.Clear();
		}
		RefreshListRoleFilter();
		RefreshRoleListUI(needRefresh);
	}

	private void RefreshRoleList()
	{
		RefreshRoleList(false);
	}

	private void RefreshRoleListUI(bool refreshRole = false)
	{
		monoData.scrollListRetract.Clear();
		if (roleList4Show.Count == 0)
		{
			return;
		}
		int num = -1;
		bool flag = false;
		if (m_curSelectMemberId == 0 || roleList4Show.Where((RoleSort data) => data.id == m_curSelectMemberId).ToList().Count == 0)
		{
			m_curSelectMemberId = modelTroop.GetTroop().aryTroopInfo[0].id;
			flag = true;
		}
		if (m_curSelectMemberId != 0)
		{
			for (int num2 = 0; num2 < roleList4Show.Count; num2++)
			{
				if (roleList4Show.get_Item(num2).id == m_curSelectMemberId)
				{
					num = num2;
					break;
				}
			}
		}
		if (num == -1)
		{
			num = 0;
			m_curSelectMemberId = roleList4Show.get_Item(0).id;
			flag = true;
		}
		monoData.scrollListRetract.UpdateScrollView(roleList4Show, num);
		monoData.scrollListRetract.SetSelectChangeCallback(OnButtonListRoleClick);
		if (flag | refreshRole)
		{
			OnButtonListRoleClick(-1, num);
		}
		else
		{
			RefreshBtn();
		}
	}

	private void OnButtonListRoleClick(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < roleList4Show.Count)
		{
			m_curSelectMemberId = roleList4Show.get_Item(newIndex).id;
			RefreshRoleAvatar();
			RefreshRoleDetailInfo();
		}
	}

	private void RefreshRoleAvatar()
	{
		if (m_curSelectMemberId != 0)
		{
			FormationCamera troopRoleAvatarData = GetTroopRoleAvatarData();
			RoleDetailsGoController.Instance.PopPlayerLobbyRole(m_curSelectMemberId, troopRoleAvatarData);
		}
	}

	private void RefreshRoleDetailInfo()
	{
		bool flag = modelRole.TryGetRole(m_curSelectMemberId, out var _);
		monoData.transDetails.gameObject.SetActive((m_curSelectMemberId != 0) & flag);
		if ((m_curSelectMemberId != 0) & flag)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_curSelectMemberId);
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
			monoData.txtName.SetText((ulong)roleBaseConfig.Name.Value);
			UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgTypeIcon);
			monoData.txtCareer.SetText((ulong)roleType.Type);
		}
		RefreshBtn();
	}

	private void RefreshBtn()
	{
		bool flag = m_curSelectMemberId == modelTroop.GetTroop().aryTroopInfo[0].id;
		UIUtils.SetActive(monoData.btnConfirm.gameObject, !flag);
		UIUtils.SetActive(monoData.goAlready, flag);
		if (!flag)
		{
			monoData.txtConfirmEnter.SetText(835uL);
		}
	}

	private void OnTroopOutSignal(int iType)
	{
		RefreshBtn();
	}

	private void TroopAudioSignal(int roleId)
	{
		UIUtils.PlayRoleEnqueueVoice(roleId);
	}

	private void OnBtnConfirmClick()
	{
		if (modelTroop.CanEditTeam())
		{
			modelTroop.On_CS_ReplaceTroop(0, 0, m_curSelectMemberId);
		}
	}

	private void OnBtnCheckClick()
	{
		recordData = true;
		modelRole.ShowRoleListWindow(m_curSelectMemberId);
	}

	private void OnBtnTypeIconClick()
	{
		modelRole.ShowWeaponTypeInfoWindow(m_curSelectMemberId);
	}

	private void OnButtonReturnClick()
	{
		isFirstOpen = true;
		m_roleDetailsSortComp.SetCurSort(RoleSortType.Level, RoleSortOrder.Descending);
		UI_Close();
	}

	private FormationCamera GetTroopCameraData(int index = 0)
	{
		return index switch
		{
			0 => TbFormationCamera.Instance.GetTroopCameraData_2(), 
			1 => TbFormationCamera.Instance.GetTroopCameraData_1(), 
			2 => TbFormationCamera.Instance.GetTroopCameraData_3(), 
			_ => TbFormationCamera.Instance.GetTroopCameraData_2(), 
		};
	}

	private FormationCamera GetTroopRoleLabelData(int index = 0)
	{
		return index switch
		{
			0 => TbFormationCamera.Instance.GetTroopRoleLabelData_2(), 
			1 => TbFormationCamera.Instance.GetTroopRoleLabelData_1(), 
			2 => TbFormationCamera.Instance.GetTroopRoleLabelData_3(), 
			_ => TbFormationCamera.Instance.GetTroopRoleLabelData_2(), 
		};
	}

	private FormationCamera GetUITroopRoleLabelData(int index = 0)
	{
		return index switch
		{
			0 => TbFormationCamera.Instance.GetUITroopRoleLabelData_2(), 
			1 => TbFormationCamera.Instance.GetUITroopRoleLabelData_1(), 
			2 => TbFormationCamera.Instance.GetUITroopRoleLabelData_3(), 
			_ => TbFormationCamera.Instance.GetUITroopRoleLabelData_2(), 
		};
	}

	private FormationCamera GetTroopRoleAvatarData(int index = 0)
	{
		return index switch
		{
			0 => TbFormationCamera.Instance.GetTroopRoleAvatarData_2(), 
			1 => TbFormationCamera.Instance.GetTroopRoleAvatarData_1(), 
			2 => TbFormationCamera.Instance.GetTroopRoleAvatarData_3(), 
			_ => TbFormationCamera.Instance.GetTroopRoleAvatarData_2(), 
		};
	}

	private void FilterChanged()
	{
		RefreshRoleList();
	}

	private void OnSortChanged(int sortType, int sortOrder)
	{
		RefreshRoleList();
	}

	private void RefreshListRoleFilter()
	{
		roleList4Show.Clear();
		foreach (RoleSort role in roleList)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(role.id);
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
			int num = Array.IndexOf(m_aryRoleType, roleType.Id);
			if (num == -1 || (m_roleFilterComp.m_value & (1 << num)) > 0)
			{
				roleList4Show.Add(role);
			}
		}
		modelRole.SortRoleByTypeOrder(ref roleList4Show);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoEditTeamWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnCheck.onClick.AddListener(OnBtnCheckClick);
		monoData.btnTypeIcon.onClick.AddListener(OnBtnTypeIconClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnCheck.onClick.RemoveListener(OnBtnCheckClick);
		monoData.btnTypeIcon.onClick.RemoveListener(OnBtnTypeIconClick);
	}
}
