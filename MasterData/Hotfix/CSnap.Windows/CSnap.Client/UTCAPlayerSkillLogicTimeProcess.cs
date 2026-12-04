using System;
using System.Collections.Generic;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UTCAPlayerSkillLogicTimeProcess : IUTCAModelProcess<UTCAPlayerSkillLogicTimeParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAWeaponBaseDataCollection weaponDataCollection;

	private Entity ownerCache;

	private UTCARoleDataCollection roleDataCollection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAPlayerSkillLogicTimeParam>> monoOperators { get; set; }

	public UTCAPlayerSkillLogicTimeParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		weaponDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>(OnChangeRole);
	}

	public void InitProgress()
	{
	}

	private void OnChangeRole()
	{
	}

	public void TickProgress()
	{
		UpdateProcess();
	}

	public void OnUTCAStart()
	{
	}

	public void OnUTCAPause()
	{
	}

	public void DisposeProgress()
	{
		weaponDataCollection = null;
		roleDataCollection = null;
	}

	protected void UpdateProcess()
	{
		float num = 0f;
		float num2 = 1f;
		if (roleDataCollection == null || roleDataCollection.role == null || roleDataCollection.world == null)
		{
			return;
		}
		if (AbilityUtils.GetAbilitySlotAbility(roleDataCollection.world, roleDataCollection.role.ID, EAbilitySlotType.BigSkill) is AbilityBase abilityBase)
		{
			IAbilityPhase currentShowAbilityPhase = abilityBase.GetCurrentShowAbilityPhase();
			if (currentShowAbilityPhase != null)
			{
				AbilityPhaseConfig abilityPhaseConfig = PbConfigManager.GetTables().TbAbilityPhaseConfig.Get(currentShowAbilityPhase.AbilityPhaseID);
				num = currentShowAbilityPhase.GetActiveTimer();
				num2 = (float)abilityPhaseConfig.SkillLogicTime * 0.001f;
			}
		}
		Param.percent = 1f - num / num2;
		Param.leftTime = Mathf.RoundToInt(Mathf.Max(0f, num2 - num));
		ModifyShow();
	}

	public void ModifyShow()
	{
		foreach (IUTCAMonoOperator<UTCAPlayerSkillLogicTimeParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
