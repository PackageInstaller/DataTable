using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UIRoleListLayoutLoopCell : AUISelectLoopCell
{
	private MonoRoleDetailsListItem monoData;

	private ModelRole _modelRole;

	private Animation _animator;

	private ModelRedDot _modelReddot;

	public RoleSort roleSort;

	public int index;

	private bool isLocked;

	private uint _trialTimer;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoRoleDetailsListItem>();
		}
		if (_modelReddot == null)
		{
			_modelReddot = ModelFacade4All.GetModel<ModelRedDot>();
		}
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
		_animator = gameObject.transform.GetChild(0).GetComponent<Animation>();
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestroyTrialTimer();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index)
		{
			DestroyTrialTimer();
			roleSort = (RoleSort)dataList.get_Item(index);
			this.index = index;
			monoData.goLevelUp.SetActive(roleSort.type == 0);
			UIUtils.SetActive(monoData.goViewLevel, flag: false);
			monoData.goTagView.SetActive(roleSort.type == 1);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSort.id);
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
			UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, monoData.rawImgRole);
			UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgIcon);
			(ERoleUpgradeStatus, List<RoleUpgradeItem>) roleGradeStatus = _modelRole.GetRoleGradeStatus(roleSort.id);
			isLocked = roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked;
			bool flag = roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial;
			UIUtils.SetActive(monoData.goGrpBottom, flag);
			monoData.txtLv.SetText($"{IntToStringCache.ToStringCached(roleSort.grade)}");
			monoData.txtExpView.gameObject.SetActive(!isLocked && !flag);
			monoData.txtExpView.SetText($"LV{IntToStringCache.ToStringCached(roleSort.grade)}");
			ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
			int num = model.GetTroop(model.CurTroopIndex).IndexOf(roleSort.id);
			monoData.transTagNum.gameObject.SetActive(num >= 0);
			if (flag)
			{
				_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
			}
			if (num >= 0)
			{
				monoData.txtTeamNum.SetText(IntToStringCache.ToStringCached(num + 1));
				UIUtils.SetImageAsync((num == 0) ? 514 : 515, monoData.imgTeamBg);
			}
			_animator.transform.GetChild(0).GetComponent<Animation>();
			SetSelect(IsSelect);
			monoData.transReddot.gameObject.SetActive(value: false);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		SetSelect(isSelect);
	}

	public void SetSelect(bool isSelect)
	{
		Animation component = _animator.transform.GetChild(0).GetComponent<Animation>();
		if (isSelect)
		{
			component.Play("Ani_RoleDetailsItem_Sel");
		}
		else
		{
			component.Play("Ani_RoleDetailsItem_NoSel");
		}
	}

	public void RefreshTrialTime()
	{
		if (_modelRole.TryGetRole(roleSort.id, out var role) && role.IsInTrial())
		{
			monoData.txtExpiredTime.SetText(role.GetTrialTime());
		}
		else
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
