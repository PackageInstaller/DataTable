using System;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__dungeonReportInfo : DungeonContext_battleStatisticListener
{
	private static StringBuilder _strBuilder = new StringBuilder();

	private string _teamAttributeInfo = string.Empty;

	private long _playerCumulativeDamage;

	private long _maxPlayerDamage;

	private long _maxEnemyDamage;

	private int _playerAttackCount;

	private int _playerHitCount;

	public DungeonContext_battleStatisticListener__dungeonReportInfo()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__TeamActivate>(callback_teamBuddyActive);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(callback_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__DamageInfo>(callBack_Signal_Combat__DamageInfo);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__TeamActivate>(callback_teamBuddyActive);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(callback_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__DamageInfo>(callBack_Signal_Combat__DamageInfo);
	}

	public override int GetValue()
	{
		return -1;
	}

	public string GetReportJsonStr()
	{
		return "{" + _teamAttributeInfo + ",\"mpd\":" + _maxPlayerDamage + ",\"med\":" + _maxEnemyDamage + ",\"pac\":" + _playerAttackCount + ",\"phc\":" + _playerHitCount + ",\"a\":" + (Singleton<DCombatSetting>.Get().InAidedBattle ? "1" : "0") + "}";
	}

	public long GetCumulativeDamage()
	{
		return _playerCumulativeDamage;
	}

	private void callback_teamBuddyActive(Team in_team, Buddy in_active, bool respawn)
	{
		_teamAttributeInfo = string.Empty;
		if (in_team == null)
		{
			return;
		}
		DCombatTeam combatTeam = Singleton<DCombatManager>.Get().GetCombatTeam(in_team);
		if (combatTeam == null)
		{
			return;
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		_strBuilder.Append("\"team\":[");
		for (int i = 0; i < in_team.Count; i++)
		{
			if (in_team[i] == null || in_team[i].BindChar == null)
			{
				continue;
			}
			DCombater combater = combatTeam.GetCombater(in_team[i].BindChar);
			if (combater == null || combater.BindChar == null || combater.BindChar.Data == null || combater.BindChar.SkillSystem == null || combater.BindChar.SkillSystem.Selected == null)
			{
				continue;
			}
			Skill[] selected = combater.BindChar.SkillSystem.Selected;
			if (i > 0)
			{
				_strBuilder.Append(",");
			}
			_strBuilder.Append("{");
			CharacterAttribute attributes = combater.SnapshotCombatContext().attributes;
			_strBuilder.Append("\"char\":");
			_strBuilder.Append(combater.BindChar.Data.ID.ToString());
			_strBuilder.Append(",\"RP\":");
			_strBuilder.Append(attributes.GetValue(CharacterAttribKey.RP).ToString());
			foreach (Skill skill in selected)
			{
				if (skill == null || skill.Data == null)
				{
					continue;
				}
				DCombatSkill combatSkill = combater.GetCombatSkill(skill);
				if (combatSkill != null)
				{
					_strBuilder.Append(",\"s" + skill.Data.ID + "_cd\":");
					_strBuilder.Append(combatSkill.MaxCD.ToString());
					if (combatSkill.UseRP > 0)
					{
						_strBuilder.Append(",\"s" + skill.Data.ID + "_rp\":");
						_strBuilder.Append(combatSkill.UseRP.ToString());
					}
				}
			}
			_strBuilder.Append("}");
		}
		_strBuilder.Append("]");
		_teamAttributeInfo = _strBuilder.ToString();
	}

	private void callback_CombatHarmConfirm(GameData_Bullet bulletData, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if (in_foot != null && in_ass != null && LC != null && !LC.IsRecordStopped && (bulletData == null || !DCombatBulletSkill.InTrait(bulletData.result, DCombatDefine.BulletResult.Heal)))
		{
			if (in_ass.InManual)
			{
				_playerHitCount++;
			}
			else
			{
				_playerAttackCount++;
			}
		}
	}

	private void callBack_Signal_Combat__DamageInfo(DCombater in_foot, DCombater in_ass, Vector3 hitPoint, HarmValue harmValue, bool fromBuff, bool continueBuff)
	{
		if (in_foot != null && in_ass != null && harmValue.Harm > 0 && LC != null && !LC.IsRecordStopped)
		{
			if (in_ass.InManual)
			{
				_maxEnemyDamage = Math.Max(_maxEnemyDamage, harmValue.Harm);
				return;
			}
			_maxPlayerDamage = Math.Max(_maxPlayerDamage, harmValue.Harm);
			_playerCumulativeDamage += harmValue.Harm;
		}
	}
}
