using System.Collections;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsListNarrowItem : AUISelectLoopCell
{
	private MonoRoleDetailsListNarrowItem monoData;

	private ModelRole _modelRole;

	private ModelRedDot _modelReddot;

	public RoleSort roleSort;

	private bool isLocked;

	private uint _trialTimer;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsListNarrowItem>();
		}
		if (_modelReddot == null)
		{
			_modelReddot = ModelFacade4All.GetModel<ModelRedDot>();
		}
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestroyTrialTimer();
		_modelReddot.UnbindRedDotName("MAIN_ROLE/ROLE/MUL_ROLE", OnRedDotRefresh, roleSort.id);
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(RefreshTroop);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(RefreshTroop);
		Signals.Get<RefreshLobbyTroopMemberSignal>().AddListener(RefreshTroop);
		DestroyTrialTimer();
		roleSort = (RoleSort)dataList.get_Item(index);
		name = "cell_" + roleSort.id;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSort.id);
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
		UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, monoData.rawImgRole);
		UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgIcon);
		isLocked = _modelRole.GetRoleGradeStatus(roleSort.id).Item1 == ERoleUpgradeStatus.RoleLocked;
		UIUtils.SetActive(monoData.transLock.gameObject, isLocked);
		RefreshTroop();
		SetSelect(IsSelect);
		_modelReddot.BindRedDotName("MAIN_ROLE/ROLE/MUL_ROLE", OnRedDotRefresh, roleSort.id);
	}

	private void RefreshTroop()
	{
		if (!(monoData == null))
		{
			bool flag = ModelFacade4All.GetModel<ModelTroop>().IsRoleInTroop(roleSort.id);
			UIUtils.SetActive(monoData.transTroop.gameObject, !isLocked & flag);
		}
	}

	private void OnRedDotRefresh(int result, eRedDotType type)
	{
		if (!(monoData == null))
		{
			bool flag = false;
			if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleSort.id, out var role))
			{
				flag = role.isNew || ModelFacade4All.GetModel<ModelRole>().CheckRoleCanStageUp(role);
			}
			if (!flag)
			{
				flag = ModelFacade4All.GetModel<ModelSkin>().CheckRoleSkinHasNew(roleSort.id) || ModelFacade4All.GetModel<ModelSkin>().CheckWeaponSkinHasNew(roleSort.id);
			}
			UIUtils.SetActive(monoData.transReddot.gameObject, flag);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		SetSelect(isSelect);
	}

	public void SetSelect(bool isSelect)
	{
		monoData.imgSelectFrame.gameObject.SetActive(isSelect);
	}

	public void RefreshTrialTime()
	{
		if (!_modelRole.TryGetRole(roleSort.id, out var role) || !role.IsInTrial())
		{
			DestroyTrialTimer();
		}
	}

	public void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}
}
