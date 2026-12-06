using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;
using behaviac;

public class SkillAuxController : Agent
{
	private class BuffAliasSettingList
	{
		public int buffID;

		public string buffAlias;
	}

	public int BuffBase;

	public int BuffLastAdd;

	public int BuffLevel;

	public float CoreAuxDeltaTime;

	public float CoreAuxLastTime;

	private float CoreAuxNowTime;

	public float CounterTemp;

	public float CurrentTime;

	public int DecisionCount;

	public int DecisionCountLimit;

	public int EquipMechanismBuff01;

	public int IsBorn;

	public float ParamFloat;

	public int ParamInt;

	public string ParamString = "";

	public int SkillChoseTemp;

	public float SkillFixTemp;

	public int TargetIdex;

	public int TargetNum;

	private double _lastThink;

	private DCombater _dc;

	private DCombater _targetDc;

	private bool _end;

	private List<uint> _listOfSkillActionTarget;

	private double _lastTime;

	private List<DCombatBuff> _tempUse = new List<DCombatBuff>();

	private List<DCombater> _auxCandidates1 = new List<DCombater>(5);

	private List<DCombater> _auxCandidates2 = new List<DCombater>(5);

	private List<BuffAliasSettingList> _buffAliasSettingList = new List<BuffAliasSettingList>();

	public void _set_CoreAuxNowTime(float value)
	{
		CoreAuxNowTime = value;
	}

	public float _get_CoreAuxNowTime()
	{
		return CoreAuxNowTime;
	}

	public void LogFloatValue(float in_value)
	{
	}

	public void LogIntValue(int in_value)
	{
	}

	public void LogStringValue(string in_value)
	{
	}

	public float GetCounterValue(string CounterKey, CounterParam ParamType)
	{
		if (_dc == null || _dc.State == DCombatDefine.State.Fail)
		{
			return 0f;
		}
		return _dc.Core.DoGetCounterValue(CounterKey, ParamType);
	}

	public void FindAliveTeamMemberTarget(bool IncludeSelf, int TargetIdx)
	{
		if (_dc != null && _dc.Team != null)
		{
			_targetDc = null;
			List<DCombater> allAliveStandingCombater = _dc.Team.GetAllAliveStandingCombater();
			if (0 <= TargetIdx && TargetIdx < allAliveStandingCombater.Count)
			{
				_targetDc = allAliveStandingCombater.get_Item(TargetIdx);
			}
		}
	}

	public void FindPlayerTarget(int targetIdx)
	{
		_auxCandidates1.Clear();
		_auxCandidates2.Clear();
		Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Red, ref _auxCandidates1);
		_dc.Core.FindSearchTargets(_auxCandidates1, _auxCandidates2);
		float num = float.PositiveInfinity;
		List<DCombater> list = new List<DCombater>();
		for (int i = 0; i < _auxCandidates2.Count; i++)
		{
			float distanceToCombater = _dc.GetDistanceToCombater(_auxCandidates2.get_Item(i), out var _);
			if (distanceToCombater < num && _auxCandidates2.get_Item(i).IsPlayer && _auxCandidates2.get_Item(i).Valid && _auxCandidates2.get_Item(i).Alive)
			{
				num = distanceToCombater;
				list.Add(_auxCandidates2.get_Item(i));
			}
		}
		targetIdx = ((targetIdx >= 0) ? targetIdx : 0);
		targetIdx = ((list.Count > 0 && targetIdx < list.Count) ? targetIdx : (list.Count - 1));
		if (list != null && list.Count > 0 && list.get_Item(targetIdx) != null)
		{
			_targetDc = list.get_Item(targetIdx);
		}
		else
		{
			_targetDc = null;
		}
	}

	public void FindMiniHPTargetInTeamStandby()
	{
		_targetDc = null;
		if (_dc == null || _dc.Team == null)
		{
			return;
		}
		float num = 1.1f;
		List<DCombater> allAliveStandingCombater = _dc.Team.GetAllAliveStandingCombater();
		for (int i = 0; i < allAliveStandingCombater.Count; i++)
		{
			DCombater dCombater = allAliveStandingCombater.get_Item(i);
			if (dCombater != null && dCombater != _dc && dCombater.Hp > 0 && dCombater.MaxHp > 0 && !dCombater.InManual)
			{
				float num2 = (float)dCombater.Hp / (float)dCombater.MaxHp;
				if (num2 < num)
				{
					num = num2;
					_targetDc = dCombater;
				}
			}
		}
	}

	public void GetAttackHitTargetInAction(int ActionID)
	{
		_listOfSkillActionTarget = Singleton<DCombatManager>.Get().GetTargetOfMyHit(ActionID);
	}

	public void CreateCounter(string CounterKey, float CountLimitSet, float CountFix, float Counter, float CountStartTime)
	{
		if (_dc != null && _dc.State != DCombatDefine.State.Fail)
		{
			_dc.Core.DoCreateCounter(CounterKey, CountLimitSet, CountFix, Counter, CountStartTime);
		}
	}

	public void AddBuffOnHitTargetInAction(int TargetIdx, int Buff_ID, float Life_Time)
	{
		if (_dc != null && _listOfSkillActionTarget != null && TargetIdx >= 0 && TargetIdx < _listOfSkillActionTarget.Count)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_listOfSkillActionTarget.get_Item(TargetIdx));
			if (validCombater != null && !validCombater.InvalidOrFail)
			{
				validCombater.CreateBuff(Buff_ID, Life_Time, _dc.SnapshotCombatContext());
			}
		}
	}

	public void AddBuffGroup(TargetType targetType, int buffGroup_ID, float lifeTime)
	{
		if (_dc != null)
		{
			getDC(targetType)?.CreateBuffGroup(buffGroup_ID, lifeTime);
		}
	}

	public void AddBuff(TargetType target_type, int buff_id, float life_time)
	{
		getDC(target_type)?.CreateBuff(buff_id, life_time, _dc.SnapshotCombatContext());
	}

	public void AddHPToTarget(TargetType target_type, int hp_value)
	{
		DCombater dC = getDC(target_type);
		if (dC != null && dC.Core != null)
		{
			if (hp_value > 0)
			{
				dC.Core.Hp_heal(hp_value, null, null, dC);
			}
			else if (hp_value < 0)
			{
				dC.Core.Hp_harm(hp_value, null, null, dC);
			}
		}
	}

	public void UpdateAICounter(string CounterName, AICounterUpdateType CounterUpdateType)
	{
		if (_dc != null && _dc.State != DCombatDefine.State.Fail)
		{
			_dc.Core.SkillFixTemp = SkillFixTemp;
			_dc.Core.DoUpdateAICounter(CounterName, CounterUpdateType, CurrentTime);
		}
	}

	public int GetAliasBuffInSettingList(string in_buffAlias)
	{
		DCombater dC = getDC(TargetType.Self);
		if (!in_buffAlias.IsNullOrEmpty() && dC != null && dC.Alive && _buffAliasSettingList != null && _buffAliasSettingList.Count > 0)
		{
			foreach (BuffAliasSettingList buffAliasSetting in _buffAliasSettingList)
			{
				if (buffAliasSetting.buffAlias.LineSpliteContain_and(in_buffAlias, ';', ';'))
				{
					return buffAliasSetting.buffID;
				}
			}
		}
		return 0;
	}

	public int GetMantissaOfIntValue(int ParamInt, int Num)
	{
		if (Num > 0)
		{
			return ParamInt % (int)Math.Pow(10.0, Num);
		}
		return ParamInt;
	}

	public int CountAttackHitTargetInAction()
	{
		if (_listOfSkillActionTarget == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < _listOfSkillActionTarget.Count; i++)
		{
			if (Singleton<DCombatManager>.Get().GetValidCombater(_listOfSkillActionTarget.get_Item(i)) != null)
			{
				num++;
			}
		}
		return num;
	}

	public float GetHitTargetHpRatioInAction(int TargetIdx)
	{
		float result = 0f;
		if (_listOfSkillActionTarget != null && TargetIdx >= 0 && TargetIdx < _listOfSkillActionTarget.Count)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_listOfSkillActionTarget.get_Item(TargetIdx));
			if (validCombater != null && !validCombater.InvalidOrFail && validCombater.MaxHp > 0)
			{
				result = (float)validCombater.Hp / (float)validCombater.MaxHp;
			}
		}
		return result;
	}

	public int GetHitTargetTargetBuffOfAliasInAction(int TargetIdx, string BuffAlias)
	{
		int result = 0;
		if (_listOfSkillActionTarget != null && TargetIdx >= 0 && TargetIdx < _listOfSkillActionTarget.Count)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_listOfSkillActionTarget.get_Item(TargetIdx));
			if (validCombater != null && !validCombater.InvalidOrFail)
			{
				result = validCombater.GetOwnBuffOfAlias(BuffAlias);
			}
		}
		return result;
	}

	public int GetComboLevel()
	{
		DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
		if (dungeonContext != null)
		{
			DungeonContext_battleStatisticListener__combatRank combatRankStatistic = dungeonContext.GetCombatRankStatistic();
			if (combatRankStatistic != null && combatRankStatistic.GetNowRanData() != null)
			{
				return combatRankStatistic.GetNowRanData().ID;
			}
		}
		return 1;
	}

	public float GetTargetRpRatio(TargetType target_type)
	{
		DCombater dC = getDC(target_type);
		if (dC != null && dC.MaxRp > 0)
		{
			return Mathf.Clamp01((float)dC.Rp / (float)dC.MaxRp);
		}
		return 0f;
	}

	public int GetTargetRpValue(TargetType target_type)
	{
		DCombater dC = getDC(target_type);
		if (dC != null && dC.MaxRp > 0)
		{
			return dC.Rp;
		}
		return 0;
	}

	public float GetTargetHpRatio(TargetType target_type)
	{
		DCombater dC = getDC(target_type);
		if (dC != null && dC.MaxHp > 0)
		{
			return Mathf.Clamp01((float)dC.Hp / (float)dC.MaxHp);
		}
		return 0f;
	}

	public float GetNowTime()
	{
		return GLMisc.GetFrameTime();
	}

	public int GetDungeonResistCount()
	{
		return 0;
	}

	public string GetMechanismOrderElementState(string in_Mechanism_OrderElementState)
	{
		string result = "";
		DCombater dC = getDC(TargetType.Self);
		if (!in_Mechanism_OrderElementState.IsNullOrEmpty() && dC != null && dC.Alive)
		{
			List<DCombatBuff> buffOfAlias = dC.GetBuffOfAlias(in_Mechanism_OrderElementState);
			if (buffOfAlias != null && buffOfAlias.Count > 0)
			{
				DCombater dCombater = buffOfAlias.get_Item(0).Instigator?.combater;
				if (dCombater != null && !dCombater.InvalidOrFail && dCombater.BindChar?.DdgnExtrInfo != null)
				{
					result = dCombater.BindChar.DdgnExtrInfo.CommonParam;
				}
			}
		}
		return result;
	}

	public int GetNumOfCharacterByAlias(TargetType in_targetType, string in_alias, float in_distance, CharacterCamp in_camp)
	{
		int num = 0;
		in_distance = ((in_distance > 0f) ? in_distance : 1000f);
		DCombater dC = getDC(in_targetType);
		if (!in_alias.IsNullOrEmpty() && dC != null && !dC.InvalidOrFail)
		{
			List<DCombater> list = new List<DCombater>();
			switch (in_camp)
			{
			case CharacterCamp.Red:
				list = Singleton<DCombatManager>.Get().GetCampCombaters();
				break;
			case CharacterCamp.Blue:
				list = Singleton<DCombatManager>.Get().GetCampCombaters(Camp.Blue);
				break;
			case CharacterCamp.Neutral:
				list = Singleton<DCombatManager>.Get().GetCampCombaters(Camp.Neutral);
				break;
			}
			if (list != null && list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					float distanceToCombater = dC.GetDistanceToCombater(list.get_Item(i), out var _);
					GameData_Character data = list.get_Item(i).Data;
					if (data != null && data.alias.LineSpliteContain_and(in_alias) && distanceToCombater <= in_distance)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public int GetTargetElementType(TargetType in_targetType)
	{
		DCombater dC = getDC(in_targetType);
		if (dC?.BindChar != null && dC.Alive)
		{
			return dC.elementType;
		}
		return 0;
	}

	public int GetTargetBuffCountOfAlias(TargetType targetType, string in_buffAlias)
	{
		DCombater dC = getDC(targetType);
		if (!in_buffAlias.IsNullOrEmpty() && dC != null && dC.Alive)
		{
			List<DCombatBuff> buffOfAlias = dC.GetBuffOfAlias(in_buffAlias);
			if (buffOfAlias == null || buffOfAlias.Count <= 0)
			{
				return 0;
			}
			return buffOfAlias.get_Item(0).Count;
		}
		return 0;
	}

	public int GetNumOfAliasBuff(TargetType TargetType, string in_buffAlias)
	{
		DCombater dC = getDC(TargetType);
		int num = 0;
		if (!in_buffAlias.IsNullOrEmpty() && dC != null && dC.Alive)
		{
			_tempUse.Clear();
			dC.GetAllBuffs(_tempUse);
			for (int i = 0; i < _tempUse.Count; i++)
			{
				if (_tempUse.get_Item(i) != null && _tempUse.get_Item(i).Data != null && DataMisc.IsBuffDataHasAlias(_tempUse.get_Item(i).Data.ID, in_buffAlias))
				{
					num++;
				}
			}
			_tempUse.Clear();
		}
		return num;
	}

	public int GetTargetBuffOfAlias(TargetType TargetType, string BuffAlias)
	{
		DCombater dC = getDC(TargetType);
		if (!BuffAlias.IsNullOrEmpty() && dC != null && !dC.InvalidOrFail && dC.HasBuffOfAlias(BuffAlias))
		{
			return dC.GetOwnBuffOfAlias(BuffAlias);
		}
		return 0;
	}

	public int GetTargetRecordBuffOfAliasBuffCount(TargetType target_type, string in_alias)
	{
		DCombater dC = getDC(target_type);
		int result = -1;
		if (dC != null && dC.Alive && !in_alias.IsNullOrEmpty())
		{
			List<DCombatBuff> buffOfAlias = dC.GetBuffOfAlias(in_alias);
			if (buffOfAlias != null && buffOfAlias.Count > 0)
			{
				for (int i = 0; i < buffOfAlias.Count; i++)
				{
					if (buffOfAlias.get_Item(i)?.Data?.type == 68)
					{
						result = ((DCombatBuffRecord)buffOfAlias.get_Item(i))?.buffCount ?? (-1);
						break;
					}
				}
			}
		}
		return result;
	}

	public int GetTargetBuffNumOfShowType(TargetType targetType, int in_buffShowType)
	{
		DCombater dC = getDC(targetType);
		if (dC != null && dC.Alive)
		{
			List<DCombatBuff> buffOfShow = dC.GetBuffOfShow(in_buffShowType);
			if (buffOfShow == null || buffOfShow.Count <= 0)
			{
				return 0;
			}
			return buffOfShow.Count;
		}
		return 0;
	}

	public int CountEnemyAroundTarget(TargetType Target, float Range, string ExtraParam)
	{
		DCombater dC = getDC(Target);
		List<List<string>> list = new List<List<string>>();
		bool flag = false;
		int num = 0;
		if (!ExtraParam.IsNullOrEmpty())
		{
			if (ExtraParam.Contains('$'))
			{
				list = ExtraParam.ParseCommonMultiStrFromStr_cache('|', '$');
				flag = true;
			}
			else
			{
				list = ExtraParam.ParseCommonMultiStrFromStr_cache('|', '@');
			}
		}
		if (dC != null && dC.BindChar != null)
		{
			List<DCombater> hostile = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(dC.BindChar, withNeutral: false, ref hostile);
			if (hostile != null && hostile.Count > 0)
			{
				for (int i = 0; i < hostile.Count; i++)
				{
					if (hostile.get_Item(i) == null || hostile.get_Item(i).BindChar == null || Vector3.Distance(hostile.get_Item(i).BindChar.Position, dC.BindChar.Position) > Range)
					{
						continue;
					}
					if (list != null && list.Count > 0)
					{
						int num2 = 0;
						for (int j = 0; j < list.Count; j++)
						{
							List<string> list2 = list.get_Item(j);
							if (list2 == null || list2.Count == 0)
							{
								hostile.Clear();
								break;
							}
							if (list2.get_Item(0) == "HasBuffAlias" && hostile.Count > 0 && hostile.get_Item(i) != null && !hostile.get_Item(i).InvalidOrFail)
							{
								if (list2.Count == 2)
								{
									string in_alias = list2.get_Item(1);
									if (hostile.get_Item(i).HasBuffOfAlias(in_alias))
									{
										num2++;
									}
								}
								else if (list2.Count == 4)
								{
									string in_buffAlias = list2.get_Item(1);
									List<DCombatBuff> buffOfAlias = hostile.get_Item(i).GetBuffOfAlias(in_buffAlias);
									if (buffOfAlias != null && buffOfAlias.Count > 0)
									{
										int count = buffOfAlias.get_Item(0).Count;
										int result = 0;
										int.TryParse(list2.get_Item(3), out result);
										if (Misc.IntCompare(list2.get_Item(2), count, result))
										{
											num2++;
										}
									}
								}
							}
							if (num2 > 0 && (num2 == list.Count || flag))
							{
								num++;
							}
						}
					}
					else if (ExtraParam.IsNullOrEmpty())
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public int CountPlayerTeamMembersHasBuffOfAlias(string in_buffAlias)
	{
		int num = 0;
		List<DCombater> playerTeamMembers = getPlayerTeamMembers();
		if (playerTeamMembers != null && playerTeamMembers.Count > 0 && !in_buffAlias.IsNullOrEmpty())
		{
			for (int i = 0; i < playerTeamMembers.Count; i++)
			{
				DCombater dCombater = playerTeamMembers.get_Item(i);
				if (dCombater?.BindChar != null && dCombater.HasBuffOfAlias(in_buffAlias))
				{
					num++;
				}
			}
		}
		return num;
	}

	public int CountPlayerTeamMembersOfElement(int in_elementType)
	{
		int num = 0;
		List<DCombater> playerTeamMembers = getPlayerTeamMembers();
		if (playerTeamMembers != null && playerTeamMembers.Count > 0)
		{
			for (int i = 0; i < playerTeamMembers.Count; i++)
			{
				DCombater dCombater = playerTeamMembers.get_Item(i);
				if (dCombater?.BindChar != null && dCombater != null && dCombater.elementType == in_elementType)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetSelfCurrentAction()
	{
		int result = 0;
		DCombater dc = _dc;
		if (dc != null && !dc.InvalidOrFail && dc.CurState != null && dc.CurState.Type == DCombatDefine.State.Attack && dc.CurState is DCombaterStateAttack dCombaterStateAttack)
		{
			result = dCombaterStateAttack.SkillActionId;
		}
		return result;
	}

	public int GetSelfEquipWearAwakenLevel()
	{
		int num = 0;
		if (_dc != null && _dc.State != DCombatDefine.State.Fail)
		{
			EquipWear equipWear = _dc.BindChar.OwnerBuddy?.EquipWear;
			if (equipWear != null)
			{
				GameData_EquipAwake coreAwakeData = equipWear.GetCoreAwakeData();
				num += coreAwakeData.level;
			}
		}
		return num;
	}

	public bool CheckTimePass()
	{
		if (_dc == null || _dc.State == DCombatDefine.State.Fail)
		{
			return false;
		}
		double num = GLMisc.GetFrameTime();
		bool flag = num - _lastTime >= (double)_dc.Data.searchTime;
		if (flag)
		{
			_lastTime = num;
		}
		return flag;
	}

	public bool CheckThink()
	{
		if (!_dc.Alive)
		{
			return false;
		}
		double num = GLMisc.GetFrameTime();
		bool flag = num - _lastThink >= (double)_dc.Data.searchTime;
		if (flag)
		{
			_lastThink = num;
		}
		return flag;
	}

	public bool CheckMechanismActive(string buffAlias_Mechanism, string buffAlias_Active)
	{
		DCombater dC = getDC(TargetType.Self);
		if (!buffAlias_Mechanism.IsNullOrEmpty() && !buffAlias_Active.IsNullOrEmpty() && dC != null && dC.Alive)
		{
			List<DCombatBuff> buffOfAlias = dC.GetBuffOfAlias(buffAlias_Mechanism);
			if (buffOfAlias != null && buffOfAlias.Count > 0)
			{
				DCombater dCombater = buffOfAlias.get_Item(0).Instigator?.combater;
				if (dCombater != null && !dCombater.InvalidOrFail && dCombater.HasBuffOfAlias(buffAlias_Active))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckHitTargetTargetBuffAliasInAction(int TargetIdx, string Buff_Alias)
	{
		if (_listOfSkillActionTarget != null && TargetIdx >= 0 && TargetIdx < _listOfSkillActionTarget.Count)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_listOfSkillActionTarget.get_Item(TargetIdx));
			if (validCombater != null && !validCombater.InvalidOrFail)
			{
				return validCombater.HasBuffOfAlias(Buff_Alias);
			}
		}
		return false;
	}

	public bool CheckHitTargetBuffInAction(int TargetIdx, int Buff_ID)
	{
		if (_listOfSkillActionTarget != null && TargetIdx >= 0 && TargetIdx < _listOfSkillActionTarget.Count)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_listOfSkillActionTarget.get_Item(TargetIdx));
			if (validCombater != null && !validCombater.InvalidOrFail)
			{
				return validCombater.HasBuff(Buff_ID);
			}
		}
		return false;
	}

	public bool CheckTargetType(TargetType TargetType)
	{
		switch (TargetType)
		{
		case TargetType.Self:
			if (_targetDc != null && _dc != null)
			{
				return _targetDc == _dc;
			}
			return false;
		case TargetType.Target:
			return _targetDc != null;
		default:
			return false;
		}
	}

	public bool CheckTargetBuffAlias(TargetType target_type, string buff_alias)
	{
		return getDC(target_type)?.HasBuffOfAlias(buff_alias) ?? false;
	}

	public bool CheckTargetBuff(TargetType target_type, int buff_id)
	{
		return getDC(target_type)?.HasBuff(buff_id) ?? false;
	}

	public bool CheckTargetBuffCountLimit(TargetType targetType, string buffAlias)
	{
		if (_dc == null || !_dc.Alive || buffAlias.IsNullOrEmpty())
		{
			return false;
		}
		List<DCombatBuff> buffOfAlias = _dc.GetBuffOfAlias(buffAlias);
		if (buffOfAlias == null || buffOfAlias.Count <= 0)
		{
			return false;
		}
		return buffOfAlias.get_Item(0).Count >= _dc.GetBuffMaxCount(buffOfAlias.get_Item(0).Data.ID);
	}

	public bool IsTargetHasAlias(string role_alias)
	{
		if (!string.IsNullOrEmpty(role_alias) && _dc != null && _dc.SkillTarget != null && _dc.SkillTarget.BindChar != null && _dc.SkillTarget.BindChar.Data != null && !string.IsNullOrEmpty(_dc.SkillTarget.BindChar.Data.alias) && _dc.SkillTarget.BindChar.Data.alias.LineSpliteContain_and(role_alias))
		{
			return true;
		}
		return false;
	}

	public bool CheckSelfUnlockParam(string in_unlockParam)
	{
		if (_dc.InvalidOrFail || in_unlockParam.IsNullOrEmpty())
		{
			return false;
		}
		in_unlockParam = GLMisc.GetUnlockString(in_unlockParam);
		return GLMisc.IsUnlockParamFullFill(_dc, in_unlockParam);
	}

	public bool ChechSelfAttackState()
	{
		if (_dc.InvalidOrFail)
		{
			return false;
		}
		return _dc.Core.Check_attack_state();
	}

	public bool ChechSelfHitState()
	{
		if (_dc.InvalidOrFail)
		{
			return false;
		}
		return _dc.Core.Check_hit_state();
	}

	public bool IsSelfOnStage()
	{
		if (_dc == null)
		{
			return false;
		}
		return _dc.Valid;
	}

	public void RemoveSelfBuff(int in_buffID, string in_buffAlias)
	{
		DCombater dC = getDC(TargetType.Self);
		if (dC != null && !dC.InvalidOrFail)
		{
			int id = -Mathf.Abs(in_buffID);
			dC.CreateBuff(id, 0f, dC.SnapshotCombatContext());
			dC.ClearBuffOfAlias(in_buffAlias);
		}
	}

	public void SettingBuffAliasList(List<string> in_BuffAliasList)
	{
		if (in_BuffAliasList == null || in_BuffAliasList.Count <= 0)
		{
			return;
		}
		_buffAliasSettingList.Clear();
		foreach (string in_BuffAlias in in_BuffAliasList)
		{
			string[] array = in_BuffAlias.Split('=');
			if (array.Length != 2 || !int.TryParse(array[0], out var buffId) || array[1].IsNullOrEmpty())
			{
				continue;
			}
			if (_buffAliasSettingList.Find((BuffAliasSettingList x) => x.buffID == buffId) != null)
			{
				Debug.LogError("========_buffAliasSettingList buff exists:", buffId);
				continue;
			}
			BuffAliasSettingList buffAliasSettingList = new BuffAliasSettingList();
			if (!array[1].IsNullOrEmpty())
			{
				buffAliasSettingList.buffID = buffId;
				buffAliasSettingList.buffAlias = array[1];
				_buffAliasSettingList.Add(buffAliasSettingList);
			}
		}
	}

	public bool CheckFindUseCurrent(bool IncludeStageOut)
	{
		if (IncludeStageOut)
		{
			if (_targetDc != null)
			{
				return _targetDc.Alive;
			}
			return false;
		}
		if (_targetDc != null)
		{
			return !_targetDc.InvalidOrFail;
		}
		return false;
	}

	public int RandomNumMax(int max_value)
	{
		return UnityEngine.Random.Range(0, max_value);
	}

	public void SetCounterValue(string CounterKey, CounterParam ParamType, float ValueSet)
	{
		if (_dc != null && _dc.State != DCombatDefine.State.Fail)
		{
			_dc.Core.DoSetCounterValue(CounterKey, ParamType, ValueSet);
		}
	}

	public void ChangeSelfAliasBuffCount(string in_buffAlias, int in_buffCount)
	{
		DCombater dC = getDC(TargetType.Self);
		if (in_buffAlias.IsNullOrEmpty() || dC == null || !dC.Alive)
		{
			return;
		}
		List<DCombatBuff> buffOfAlias = dC.GetBuffOfAlias(in_buffAlias);
		if (buffOfAlias == null || buffOfAlias.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < buffOfAlias.Count; i++)
		{
			if (buffOfAlias.get_Item(i) != null && buffOfAlias.get_Item(i).Data != null && buffOfAlias.get_Item(i).Count < buffOfAlias.get_Item(i).MaxCount)
			{
				int num = in_buffCount - buffOfAlias.get_Item(i).Count;
				if (num != 0)
				{
					buffOfAlias.get_Item(i).AddBuffCount(num);
				}
			}
		}
	}

	public void Init(DCombater in_dc)
	{
		_dc = in_dc;
	}

	private void Update()
	{
		if (!_end && btexec() != EBTStatus.BT_RUNNING)
		{
			_end = true;
		}
	}

	private DCombater getDC(TargetType TargetType)
	{
		if (TargetType == TargetType.Self)
		{
			return _dc;
		}
		return _targetDc;
	}

	private List<DCombater> getPlayerTeamMembers(bool isAlive = true)
	{
		List<DCombater> list = new List<DCombater>();
		List<DCombatTeam> teams = new List<DCombatTeam>();
		Singleton<DCombatManager>.Get().GetCampTeams(ref teams, Camp.Red);
		for (int i = 0; i < teams.Count; i++)
		{
			DCombatTeam dCombatTeam = teams.get_Item(i);
			if (dCombatTeam == null)
			{
				continue;
			}
			List<Member> members = null;
			dCombatTeam.GetAllStandings(ref members);
			if (members == null)
			{
				continue;
			}
			for (int j = 0; j < members.Count; j++)
			{
				Member member = members.get_Item(j);
				if (member != null && member.combater != null && (member.combater.Alive || !isAlive))
				{
					list.Add(member.combater);
				}
			}
		}
		return list;
	}
}
