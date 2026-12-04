using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsListWideItem : AUISelectLoopCell
{
	[SerializeField]
	private bool showRed = true;

	private MonoRoleDetailsListWideItem monoData;

	private ModelRole _modelRole;

	private ModelRedDot _modelReddot;

	public RoleSort roleSort;

	private Animator _animator;

	private bool isLocked;

	private uint _trialTimer;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsListWideItem>();
		}
		if (_modelReddot == null)
		{
			_modelReddot = ModelFacade4All.GetModel<ModelRedDot>();
		}
		if (_animator == null)
		{
			_animator = GetComponent<Animator>();
		}
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
		if (!showRed)
		{
			UIUtils.SetActive(monoData.goNew, flag: false);
			UIUtils.SetActive(monoData.goComFrmRedDotItem, flag: false);
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestroyTrialTimer();
		if (_modelReddot != null && showRed)
		{
			_modelReddot.UnbindRedDotName("MAIN_ROLE/ROLE/MUL_ROLE", OnRedDotRefresh, roleSort.id);
		}
		_animator?.Rebind();
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(RefreshTroop);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		DestroyTrialTimer();
		_animator?.Play("Normal");
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(RefreshTroop);
		Signals.Get<RefreshLobbyTroopMemberSignal>().AddListener(RefreshTroop);
		roleSort = (RoleSort)dataList.get_Item(index);
		name = "cell_" + roleSort.id;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSort.id);
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
		UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, monoData.rawImgRole);
		UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgIcon);
		(ERoleUpgradeStatus, List<RoleUpgradeItem>) roleGradeStatus = _modelRole.GetRoleGradeStatus(roleSort.id);
		isLocked = roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked;
		bool flag = roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial;
		UIUtils.SetActive(monoData.goLock, isLocked);
		UIUtils.SetActive(monoData.goUserShow, flag: false);
		monoData.txtLv.gameObject.SetActive(value: false);
		UIUtils.SetActive(monoData.goLv, flag: false);
		UIUtils.SetActive(monoData.goTrialCard, flag);
		if (flag)
		{
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
		else if (!isLocked)
		{
			string arg = "";
			monoData.txtLv.SetText(string.Format("{1}{0}", IntToStringCache.ToStringCached(roleSort.grade), arg));
		}
		if (roleSort.type == 0)
		{
			UIUtils.SetActive(monoData.goUserShow, flag: false);
			RefreshTroop();
		}
		else if (roleSort.type == 2)
		{
			UIUtils.SetActive(monoData.goTroop, flag: false);
			RefreshUserShow();
		}
		if (showRed)
		{
			_modelReddot.BindRedDotName("MAIN_ROLE/ROLE/MUL_ROLE", OnRedDotRefresh, roleSort.id);
		}
		OnSelected(IsSelect);
	}

	private void RefreshTroop()
	{
		if (!(monoData == null))
		{
			bool flag = ModelFacade4All.GetModel<ModelTroop>().IsRoleInTroop(roleSort.id);
			UIUtils.SetActive(monoData.goTroop, !isLocked & flag);
		}
	}

	private void RefreshUserShow()
	{
		if (!(monoData == null))
		{
			bool flag = ModelFacade4All.GetModel<ModelPlayer>().UserSkinShow.RoleId == roleSort.id;
			UIUtils.SetActive(monoData.goUserShow, flag);
		}
	}

	private void OnRedDotRefresh(int result, eRedDotType type)
	{
		if (!(monoData == null))
		{
			if ((result & 1) == 1)
			{
				UIUtils.SetActive(monoData.goNew, flag: true);
				UIUtils.SetActive(monoData.goComFrmRedDotItem, flag: false);
			}
			else
			{
				UIUtils.SetActive(monoData.goNew, flag: false);
				UIUtils.SetActive(monoData.goComFrmRedDotItem, result > 0);
			}
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		if (!(monoData == null))
		{
			if (m_btn != null)
			{
				m_btn.interactable = !isSelect;
			}
			if (isSelect && !isLocked && monoData.goNew.activeSelf)
			{
				_modelRole.On_CS_LookUserRole(roleSort.id);
			}
			UIUtils.SetImageAlpha(monoData.imgFrame, isSelect ? 1f : 0.6f);
			if (isLocked)
			{
				SetSelectedLocked(isSelect);
			}
		}
	}

	private void SetSelectedLocked(bool isSelect)
	{
		UIUtils.SetImageAlpha(monoData.imgLockBg, isSelect ? 0f : 0.8f);
		UIUtils.SetRawImageColor(monoData.rawImgRole, isSelect ? "616161" : "ffffff");
	}

	public void RefreshTrialTime()
	{
		if (_modelRole.TryGetRole(roleSort.id, out var role) && role.IsInTrial())
		{
			UIUtils.SetActive(monoData.goTrialCard, flag: true);
			return;
		}
		UIUtils.SetActive(monoData.goTrialCard, flag: false);
		DestroyTrialTimer();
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
