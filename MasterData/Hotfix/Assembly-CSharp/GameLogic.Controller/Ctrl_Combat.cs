using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_Combat : UIController<CombatModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FindTarget>(CallBack_SetBossInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(CallBack_HitConfirm);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SkillCDStart>(CallBack_SkillCdStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SkillCDUpdate>(CallBack_SkillCdUpdate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SkillCDEnd>(CallBack_SkillCdEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchCDStart>(CallBack_SwitchCdStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchCDUpdate>(CallBack_SwitchCdUpdate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchCDEnd>(CallBack_SwitchCdEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RpChange>(CallBack_RpChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(CallBack_buffChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FinishBuff>(CallBack_buffChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SlpChange>(CallBack_slpChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ShieldPointChange>(CallBack_shieldChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FakeShieldPointChange>(CallBack_shieldChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_ClickSwitchButton>(CallBack_clickSwitch);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__BOSSFail>(CallBack_BossFail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Explore__switchBattleUI>(CallBack_SwitchCombatMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AfterStart>(CallBack_RequestLevelControl);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FindTarget>(CallBack_SetBossInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(CallBack_HitConfirm);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SkillCDStart>(CallBack_SkillCdStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SkillCDUpdate>(CallBack_SkillCdUpdate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SkillCDEnd>(CallBack_SkillCdEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchCDStart>(CallBack_SwitchCdStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchCDUpdate>(CallBack_SwitchCdUpdate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchCDEnd>(CallBack_SwitchCdEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RpChange>(CallBack_RpChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(CallBack_buffChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FinishBuff>(CallBack_buffChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SlpChange>(CallBack_slpChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ShieldPointChange>(CallBack_shieldChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FakeShieldPointChange>(CallBack_shieldChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_ClickSwitchButton>(CallBack_clickSwitch);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__BOSSFail>(CallBack_BossFail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Explore__switchBattleUI>(CallBack_SwitchCombatMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AfterStart>(CallBack_RequestLevelControl);
	}

	private void Update()
	{
		DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
		if (manualCombater != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_HpChange>()?.Invoke(manualCombater);
		}
	}

	public void RP_RequestBossData()
	{
		List<DCombater> combaterPool = Singleton<DCombatManager>.Get().GetCombaterPool();
		if (combaterPool == null)
		{
			return;
		}
		for (int i = 0; i < combaterPool.Count; i++)
		{
			DCombater dCombater = combaterPool.get_Item(i);
			if (dCombater.BindChar != null && dCombater.BindChar.Data.type == 4)
			{
				RefreshData_BossList(dCombater);
				FlushData_SetBossBaseInfo();
				FlushData_SetBonus();
				break;
			}
		}
	}

	public void CallBack_RequestLevelControl()
	{
		DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
		if (manualCombater != null)
		{
			Team bindTeam = manualCombater.Team.BindTeam;
			Buddy current = manualCombater.BindChar?.OwnerBuddy;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_RefreshTeam>()?.Invoke(bindTeam, current);
			Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchControlMode>()?.Invoke(ControlMode.Combat);
		}
	}

	public void RP_ReleaseSkill(bool isOugi)
	{
		if (isOugi)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__KeyPress>()?.Invoke(0, 8);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__KeyPress>()?.Invoke(0, 2);
		}
	}

	public void RP_ReleaseQTE()
	{
		Singleton<SignalManager>.Get().Find<Signal_Input__KeyPress>()?.Invoke(0, 7);
	}

	public void RP_CloseUIPlayerHp()
	{
		Model.ClearManualList();
	}

	public void RP_CloseUIBossHp()
	{
		Model.RefreshEnemy(null);
	}

	public void RP_InitQTEEffect()
	{
		for (int i = 0; i < 2; i++)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(Model.TeamMates[i]);
			if (combater != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateQTESkill>()?.Invoke(combater, i);
			}
		}
	}

	public void RP_SwitchTeamMate(int seat)
	{
		if (GetBindModel() != null)
		{
			switch (seat)
			{
			case 1:
				Singleton<SignalManager>.Get().Find<Signal_Input__KeyPress>()?.Invoke(0, 10);
				break;
			case 2:
				Singleton<SignalManager>.Get().Find<Signal_Input__KeyPress>()?.Invoke(0, 11);
				break;
			}
		}
	}

	public void FlushData_SetPlayerInfo()
	{
		RefreshData_ManualList();
		FlushData_SetMasterData();
		FlushData_SetTeamMateData();
		FlushData_SetBonus();
	}

	private void CallBack_SetBossInfo(DCombater from, DCombater target, Collider body)
	{
		if (from != null && from.InManual)
		{
			RefreshData_BossList(target);
			FlushData_SetBossBaseInfo();
			FlushData_SetBonus();
		}
	}

	private void CallBack_HitConfirm(GameData_Bullet bulletData, DCombater attacker, DCombater hitter, DCombatBulletSkill in_bullet)
	{
		if (hitter != null && !hitter.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_BossHpChange>()?.Invoke(hitter, bulletData);
		}
	}

	private void CallBack_SkillCdStart(DCombater dc, int skillId, float total)
	{
		if (dc == null)
		{
			return;
		}
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
		if (data == null)
		{
			return;
		}
		CombatModel bindModel = GetBindModel();
		if (bindModel == null || dc?.BindChar == null)
		{
			return;
		}
		if (bindModel.Master == dc.BindChar.RemoteSerial)
		{
			if (data.type == 0)
			{
				Skill selectSkillByKey = dc.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.Y, dc);
				DCombatSkill combatSkill = dc.GetCombatSkill(selectSkillByKey);
				float recharge = (1f - combatSkill.CurCD / ((float)combatSkill.MaxCD * 0.001f)) / (float)combatSkill.MaxUsageCount + (float)combatSkill.CurUsageCount / (float)combatSkill.MaxUsageCount;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: false, combatSkill.CurCD, combatSkill.MaxCD, recharge, combatSkill.CurUsageCount);
			}
			else if (data.type == 5)
			{
				Skill selectSkillByKey2 = dc.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RS, dc);
				DCombatSkill combatSkill2 = dc.GetCombatSkill(selectSkillByKey2);
				float recharge2 = (float)dc.Rp / (float)dc.MaxRp;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: true, combatSkill2.CurCD, combatSkill2.MaxCD, recharge2, 0);
			}
			return;
		}
		for (int i = 0; i < bindModel.TeamMates.Length; i++)
		{
			if (dc.BindChar.RemoteSerial == bindModel.TeamMates[i])
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSoulSkill>()?.Invoke(dc, i);
				break;
			}
		}
	}

	private void CallBack_SkillCdUpdate(DCombater dc, int skillId, float maxCD, float curCD)
	{
		if (dc == null || GetBindModel().Master != dc.BindChar.RemoteSerial)
		{
			return;
		}
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
		if (data != null)
		{
			if (data.type == 0)
			{
				Skill selectSkillByKey = dc.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.Y, dc);
				DCombatSkill combatSkill = dc.GetCombatSkill(selectSkillByKey);
				float recharge = (1f - curCD / (maxCD * 0.001f)) / (float)combatSkill.MaxUsageCount + (float)combatSkill.CurUsageCount / (float)combatSkill.MaxUsageCount;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: false, curCD, maxCD, recharge, combatSkill.CurUsageCount);
			}
			else if (data.type == 5)
			{
				Skill selectSkillByKey2 = dc.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RS, dc);
				DCombatSkill combatSkill2 = dc.GetCombatSkill(selectSkillByKey2);
				float recharge2 = (float)dc.Rp / (float)dc.MaxRp;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: true, combatSkill2.CurCD, combatSkill2.MaxCD, recharge2, 0);
			}
		}
	}

	private void CallBack_SkillCdEnd(DCombater dc, int skillId)
	{
		if (dc == null)
		{
			return;
		}
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
		if (data == null)
		{
			return;
		}
		CombatModel bindModel = GetBindModel();
		if (bindModel.Master == dc.BindChar.RemoteSerial)
		{
			if (data.type == 0)
			{
				Skill selectSkillByKey = dc.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.Y, dc);
				DCombatSkill combatSkill = dc.GetCombatSkill(selectSkillByKey);
				float recharge = (1f - combatSkill.CurCD / ((float)combatSkill.MaxCD * 0.001f)) / (float)combatSkill.MaxUsageCount + (float)combatSkill.CurUsageCount / (float)combatSkill.MaxUsageCount;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: false, combatSkill.CurCD, combatSkill.MaxCD, recharge, combatSkill.CurUsageCount);
			}
			else if (data.type == 5)
			{
				Skill selectSkillByKey2 = dc.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RS, dc);
				DCombatSkill combatSkill2 = dc.GetCombatSkill(selectSkillByKey2);
				float recharge2 = (float)dc.Rp / (float)dc.MaxRp;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: true, combatSkill2.CurCD, combatSkill2.MaxCD, recharge2, 0);
			}
			return;
		}
		for (int i = 0; i < bindModel.TeamMates.Length; i++)
		{
			if (dc.BindChar.RemoteSerial == bindModel.TeamMates[i])
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSoulSkill>()?.Invoke(dc, i);
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateQTESkill>()?.Invoke(dc, i);
				break;
			}
		}
	}

	private void CallBack_SwitchCdStart()
	{
		RefreshData_Switch();
		FlushData_SetMasterData();
		FlushData_SetTeamMateData();
		FlushData_SetBonus();
	}

	private void CallBack_SwitchCdUpdate(DCombater in_combater, float current, float total)
	{
		CombatModel bindModel = GetBindModel();
		if (in_combater == null || !in_combater.IsPlayer)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (i < bindModel.TeamMates.Length)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSwitchState>()?.Invoke(in_combater, i);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSwitchState>()?.Invoke(null, i);
			}
		}
	}

	private void CallBack_SwitchCdEnd(DCombater in_combater)
	{
		CombatModel bindModel = GetBindModel();
		if (in_combater == null || !in_combater.IsPlayer)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (i < bindModel.TeamMates.Length)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSwitchState>()?.Invoke(in_combater, i);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSwitchState>()?.Invoke(null, i);
			}
		}
	}

	private void CallBack_RpChange(DCombater dc, int rp)
	{
		if (dc == null)
		{
			return;
		}
		CombatModel bindModel = GetBindModel();
		if (bindModel.Master != dc.BindChar.RemoteSerial)
		{
			for (int i = 0; i < bindModel.TeamMates.Length; i++)
			{
				if (bindModel.TeamMates[i] == dc.BindChar.RemoteSerial)
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_Switch_RpChange>()?.Invoke(dc, i);
					break;
				}
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_RpChange>()?.Invoke(dc, rp);
		}
	}

	private void CallBack_buffChange(DCombater dc, int id, GameData_Buff buff)
	{
		FlushData_RefreshBuff(dc);
	}

	private void CallBack_slpChange(DCombater dc, int slp)
	{
		Singleton<DCombatManager>.Get().GetManualCombatTeam();
		CombatModel bindModel = GetBindModel();
		for (int i = 0; i < bindModel.TeamMates.Length; i++)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(bindModel.TeamMates[i]);
			if (combater != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSlp>()?.Invoke(combater, i);
			}
		}
		DCombater combater2 = Singleton<DCombatManager>.Get().GetCombater(bindModel.Master);
		if (combater2 != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateMasterSlp>()?.Invoke(combater2);
		}
	}

	private void CallBack_shieldChange(DCombater hitter, int shield)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_ShieldChange>()?.Invoke(hitter, shield);
	}

	private void CallBack_clickSwitch(int index)
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target == null)
		{
			return;
		}
		DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
		if (combater != null && (combater.State != DCombatDefine.State.Attack || !(combater.CurState is DCombaterStateAttack { AttackType: 5, CanFinish: false })))
		{
			DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam != null)
			{
				Singleton<DCombatManager>.Get().ManualSwitch(manualCombatTeam.ID, index);
			}
		}
	}

	private void CallBack_BossFail(uint bossId)
	{
		if (Model.Current == null || Model.Current.BindChar == null || Model.Current.BindChar.RemoteSerial == bossId)
		{
			Model.RefreshEnemy(null);
		}
	}

	private void CallBack_SwitchCombatMode(bool enabled)
	{
		if (enabled)
		{
			Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchControlMode>()?.Invoke(ControlMode.Combat);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchControlMode>()?.Invoke(ControlMode.Explore);
		}
	}

	private void FlushData_SetMasterData()
	{
		DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
		if (manualCombater == null || !manualCombater.InManual)
		{
			return;
		}
		GetBindModel().MasterTrait = manualCombater.BindChar.Data.attackType;
		Skill selectSkillByKey = manualCombater.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.Y, manualCombater);
		if (selectSkillByKey != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetSkillButton>()?.Invoke(selectSkillByKey.Data.icon, selectSkillByKey.Data.type, 0, Mathf.Max(selectSkillByKey.Data.maxUsageCount + manualCombater.GetSkillUsageCountBonus(selectSkillByKey.Data.alias), 1));
			DCombatSkill combatSkill = manualCombater.GetCombatSkill(selectSkillByKey);
			if (combatSkill != null)
			{
				float recharge = (1f - combatSkill.CurCD / ((float)combatSkill.MaxCD * 0.001f)) / (float)combatSkill.MaxUsageCount + (float)combatSkill.CurUsageCount / (float)combatSkill.MaxUsageCount;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: false, combatSkill.CurCD, combatSkill.MaxCD, recharge, combatSkill.CurUsageCount);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: false, 0f, 1f, 0f, 0);
			}
		}
		Skill selectSkillByKey2 = manualCombater.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RS, manualCombater);
		if (selectSkillByKey2 != null)
		{
			DCombatSkill combatSkill2 = manualCombater.GetCombatSkill(selectSkillByKey2);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetSkillButton>()?.Invoke(selectSkillByKey2.Data.icon, selectSkillByKey2.Data.type, 0, 1);
			if (combatSkill2 != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateSkillState>()?.Invoke(isOugi: true, combatSkill2.CurCD, combatSkill2.MaxCD, (float)manualCombater.Rp / (float)manualCombater.MaxRp, 0);
			}
		}
		FlushData_RefreshBuff(manualCombater);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetBaseInfo>()?.Invoke(manualCombater);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SwitchHpChange>()?.Invoke(manualCombater);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateChargeStamina>()?.Invoke(manualCombater);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_RpChange>()?.Invoke(manualCombater, manualCombater.Rp);
		int handMode = Singleton<GameSettingManager>.Get().HandMode;
		Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchHandMode>()?.Invoke((HandMode)handMode);
	}

	private void FlushData_SetTeamMateData()
	{
		for (int i = 0; i < UI_CombatSkill.SWITCH_COUNT; i++)
		{
			Character character = null;
			if (i < Model.TeamMates.Length)
			{
				character = Singleton<CharacterManager>.Get().GetCharacter(Model.TeamMates[i]);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetTeammate>()?.Invoke(character, i);
		}
	}

	private void FlushData_SetBossBaseInfo()
	{
		DCombater current = Model.Current;
		if (current == null || current.BindChar == null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetBossInfo>()?.Invoke(current);
			return;
		}
		if (current.BindChar.Data.noShowHp == 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetBossInfo>()?.Invoke(null);
			return;
		}
		Model.BossTrait = current.Data.attackType;
		FlushData_RefreshBuff(current);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetBossInfo>()?.Invoke(current);
		if (current != null && !current.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_BossHpChange>()?.Invoke(current, null);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_ShieldChange>()?.Invoke(current, current.ShieldPoint);
	}

	private void FlushData_RefreshBuff(DCombater dc)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_BuffChange>()?.Invoke(dc);
	}

	private void FlushData_SetBonus()
	{
		CombatModel bindModel = GetBindModel();
		int num = 1;
		num = ((bindModel.MasterTrait == 0 || bindModel.BossTrait == 0 || bindModel.MasterTrait == bindModel.BossTrait) ? (-1) : (((bindModel.MasterTrait + 1) % 3 == bindModel.BossTrait % 3) ? 1 : 0));
		Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_SetBonus>()?.Invoke(num);
	}

	private void RefreshData_ManualList()
	{
		Model.RefreshManualList();
	}

	private void RefreshData_Switch()
	{
		Model.SwitchManualList();
	}

	private void RefreshData_BossList(DCombater enemy)
	{
		if (Model.Current == null || !(Model.Current.BindChar != null) || !Model.Current.BindChar.Trait.Check(TagEnum.BOSS))
		{
			Model.RefreshEnemy(enemy);
		}
	}
}
