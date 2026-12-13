using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompAchievement : BattleCompBase, IBattleCompAchievement, IBattleCompBase, IBattleEventProcessor
{
	private IBattleCompActorContainer _0024mU;

	private IBattleCompFightBase _0024MU;

	private IBattleCompStat _0024nU;

	private IBattleCompRecord _0024NU;

	private List<BattleAchievement> _0024oU = new List<BattleAchievement>();

	private List<int> _0024OU = new List<int>();

	private Func<BattleActorChar, bool> _0024pU = (BattleActorChar battleActorChar) =>
	{
		if (battleActorChar == null)
		{
			return false;
		}
		return battleActorChar._0024DbC() == BattleActorSourceType.Init || battleActorChar._0024DbC() == BattleActorSourceType.Formation;
	};

	private Func<BattleActorChar, bool> _0024PU = (BattleActorChar battleActorChar) => battleActorChar != null && battleActorChar._0024DbC() == BattleActorSourceType.Formation;

	public BattleCompAchievement(IBattleCompOwner _1, List<int> _1)
		: base(_1)
	{
		if (_1 != null)
		{
			_0024OU.AddRange(_1);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024mU = m_owner._0024pyC();
		_0024MU = m_owner._0024RyC();
		_0024nU = m_owner._0024XyC();
		_0024NU = m_owner._0024tyC();
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in m_compBasicCtx._0024hzc().BattleAchievementInfos)
		{
			if (!_0024OU.Contains(battleAchievementInfo.ID))
			{
				BattleAchievement battleAchievement = new BattleAchievement();
				battleAchievement.m_achievementId = battleAchievementInfo.ID;
				battleAchievement.m_confInfo = battleAchievementInfo;
				_0024oU.Add(battleAchievement);
			}
		}
		return true;
	}

	public virtual IEnumerable<int> _0024fXC()
	{
		foreach (BattleAchievement item in _0024oU)
		{
			if (item._0024dwA())
			{
				yield return item.m_achievementId;
			}
		}
	}

	public List<int> _0024FXC()
	{
		return _0024OU;
	}

	public bool _0024gXC(int _1)
	{
		return _0024OU.Contains(_1);
	}

	public int _0024GXC(IEnumerable<int> _1)
	{
		return _1.Count((int num) => _0024gXC(num));
	}

	public virtual void _0024iqC(BattleEvent _1)
	{
		foreach (BattleAchievement item in _0024oU)
		{
			_0024wvA(item, _1);
			if (_1._0024FYA() == BattleEventType.BattleEventType_OnWin && item._0024dwA() && !_0024NU._0024VwC().m_achievements.Contains(item.m_achievementId))
			{
				_0024NU._0024VwC().m_achievements.Add(item.m_achievementId);
			}
		}
	}

	protected bool _0024wvA(BattleAchievement _1, BattleEvent _1)
	{
		if (_1.m_isMatch || _1.m_isFail)
		{
			return false;
		}
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024AVA(_1);
			_0024dVA(_1);
			_0024DVA(_1);
			_0024eVA(_1);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			int num = battleEventOnActorDie.DeadActor._0024EbC();
			_0024yvA(_1, num);
			_0024YvA(_1);
			_0024zvA(_1);
			_0024ZvA(_1, num);
			BattleActorChar attackActor = battleEventOnActorDie.AttackActor;
			if (attackActor != null)
			{
				int num2 = attackActor._0024EbC();
				_0024WvA(_1, num, num2);
				_0024aVA(_1, num2);
				_0024qVA(_1, attackActor, battleEventOnActorDie.DeadActor);
				_0024QVA(_1, attackActor, battleEventOnActorDie.DeadActor);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorMove:
		{
			BattleActorChar actor = (_1 as BattleEventOnActorMove).Actor;
			_0024KVA(_1, actor);
			_0024lVA(_1, actor);
			_0024LVA(_1, actor);
			_0024mVA(_1, actor);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnHit:
		{
			DamageInfo damageInfo = (_1 as BattleEventOnActorOnHit).DamageInfo;
			_0024FVA(_1, damageInfo);
			_0024gVA(_1, damageInfo);
			_0024HVA(_1, damageInfo);
			_0024iVA(_1, damageInfo);
			_0024IVA(_1, damageInfo);
			_0024jVA(_1, damageInfo);
			break;
		}
		case BattleEventType.BattleEventType_OnWin:
			_0024xvA(_1);
			_0024XvA(_1);
			_0024bVA(_1);
			_0024BVA(_1);
			_0024JVA(_1);
			_0024cVA(_1);
			_0024CVA(_1);
			_0024EVA(_1);
			_0024fVA(_1);
			_0024oVA(_1);
			_0024OVA(_1);
			_0024pVA(_1);
			_0024PVA(_1);
			_0024rVA(_1);
			break;
		case BattleEventType.BattleEventType_OnLose:
			_0024SVA();
			break;
		case BattleEventType.BattleEventType_ChooseDialogConfirm:
		{
			int chooseItemId = (_1 as BattleEventChooseDialogConfirm).ChooseItemId;
			_0024MVA(_1, chooseItemId);
			break;
		}
		case BattleEventType.BattleEventType_BufAttach:
		{
			BattleEventBufAttach obj = _1 as BattleEventBufAttach;
			int actorId = obj.ActorId;
			int bufId = obj.BufId;
			_0024kVA(_1, actorId, bufId);
			_0024RVA(_1, actorId, bufId);
			_0024sVA(_1, actorId, bufId);
			break;
		}
		case BattleEventType.BattleEventType_TriggerBeTriggered:
			if (_1 is BattleEventTriggerBeTriggered battleEventTriggerBeTriggered)
			{
				_0024nVA(_1, battleEventTriggerBeTriggered.TriggerId);
				_0024NVA(_1, battleEventTriggerBeTriggered.TriggerId);
			}
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			_0024hVA(_1);
			break;
		}
		if (_1.m_isMatch)
		{
			DebugUtility._0024Odb("UpdateAchievementOnEvent achievement id={0} match", _1.m_achievementId);
		}
		return _1.m_isMatch;
	}

	private void _0024WvA(BattleAchievement _1, int _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorKillActor || _1 != achievementCondition.ConditionParam2.get_Item(0))
		{
			return;
		}
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			if (_1 == achievementCondition.ConditionParam1.get_Item(i))
			{
				_1.m_isMatch = true;
				break;
			}
		}
	}

	private void _0024xvA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_WinBeforeTurn && _0024MU._0024gUC() <= achievementCondition.ConditionParam1.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024XvA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_DeadActorCountLessThan && _0024nU._0024oBd(BattleTeamType.TeamA, _0024PU) <= achievementCondition.ConditionParam1.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024yvA(BattleAchievement _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_KillActorBeforeTurn)
		{
			if (_0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isFail = true;
			}
			else if (_1 == achievementCondition.ConditionParam1.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024YvA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_KillActorCountBeforeTurn)
		{
			return;
		}
		if (_0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isFail = true;
			return;
		}
		BattleTeamType battleTeamType = (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0);
		if (_0024nU._0024oBd(battleTeamType) >= achievementCondition.ConditionParam4.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024zvA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_KillActorCountByTeamIDBeforeTurn)
		{
			return;
		}
		if (_0024MU._0024gUC() > achievementCondition.ConditionParam4.get_Item(0))
		{
			_1.m_isFail = true;
			return;
		}
		int teamID = achievementCondition.ConditionParam1.get_Item(0);
		if (_0024nU._0024qBd((BattleActorChar battleActorChar) => battleActorChar._0024JbC() == teamID) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024ZvA(BattleAchievement _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorsDeadInATurn)
		{
			return;
		}
		if (_1._0024YVA() == 0)
		{
			_1._0024awA();
			_1._0024zVA(_0024MU._0024gUC());
		}
		if (_0024MU._0024gUC() != _1._0024AwA(0))
		{
			_1._0024awA();
			_1._0024zVA(_0024MU._0024gUC());
		}
		_1._0024zVA(_1);
		RepeatedField<int> conditionParam = achievementCondition.ConditionParam1;
		int num = 0;
		for (int i = 1; i < _1._0024YVA(); i++)
		{
			int num2 = _1._0024AwA(i);
			if (num2 != 0 && conditionParam.Contains(num2))
			{
				num++;
			}
		}
		int num3 = conditionParam.Count;
		if (achievementCondition.ConditionParam2.Count > 0)
		{
			num3 = achievementCondition.ConditionParam2.get_Item(0);
		}
		if (num >= num3)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024aVA(BattleAchievement _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorKillCountBeforeTurn)
		{
			return;
		}
		if (_0024MU._0024gUC() > achievementCondition.ConditionParam4.get_Item(0))
		{
			_1.m_isFail = true;
			return;
		}
		if (achievementCondition.ConditionParam1.get_Item(0) == _1)
		{
			_1._0024BwA(0);
		}
		if (_1._0024AwA(0) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024AVA(BattleAchievement _1)
	{
		if (_1.m_confInfo.AchievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_FormationActorCountLessThan)
		{
			int num = m_owner._0024PyC()._0024PSC(BattleTeamType.TeamA);
			int num2 = _1.m_confInfo.AchievementCondition.ConditionParam1.get_Item(0);
			if (num <= num2)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isFail = true;
			}
		}
	}

	private void _0024bVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorAlive)
		{
			return;
		}
		_1.m_isMatch = true;
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			if (_0024nU._0024rBd(achievementCondition.ConditionParam1.get_Item(i)))
			{
				_1.m_isMatch = false;
				break;
			}
		}
	}

	private void _0024BVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorDead)
		{
			return;
		}
		_1.m_isMatch = true;
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			if (!_0024nU._0024rBd(achievementCondition.ConditionParam1.get_Item(i)))
			{
				_1.m_isMatch = false;
				break;
			}
		}
	}

	private void _0024cVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCount && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCountGreaterEqual)
		{
			return;
		}
		BattleTeamBase battleTeamBase = m_owner._0024pyC()._0024JqC(achievementCondition.ConditionParam1.get_Item(0));
		if (battleTeamBase == null)
		{
			_1.m_isMatch = true;
			return;
		}
		bool flag = achievementCondition.ConditionParam4.Count > 0 && achievementCondition.ConditionParam4.get_Item(0) == 1;
		int num = 0;
		foreach (BattleActorBase item in battleTeamBase._0024MHA())
		{
			if ((flag || item._0024DbC() != BattleActorSourceType.Summon) && !item._0024QbC())
			{
				num++;
			}
		}
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCount)
		{
			if (num <= achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
		else if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCountGreaterEqual && num >= achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024CVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CampActorAliveCount)
		{
			return;
		}
		_1.m_isMatch = true;
		IEnumerable<BattleTeamBase> enumerable = m_owner._0024pyC()._0024HqC((BattleTeamType)achievementCondition.ConditionParam1.get_Item(0));
		if (enumerable == null)
		{
			return;
		}
		int num = 0;
		foreach (BattleTeamBase item in enumerable)
		{
			if (item is BattleTeamEnv)
			{
				continue;
			}
			bool flag = achievementCondition.ConditionParam4.Count > 0 && achievementCondition.ConditionParam4.get_Item(0) == 1;
			foreach (BattleActorBase item2 in item._0024MHA())
			{
				if ((flag || item2._0024DbC() != BattleActorSourceType.Summon) && !item2._0024QbC())
				{
					num++;
					if (num > achievementCondition.ConditionParam2.get_Item(0))
					{
						_1.m_isMatch = false;
						return;
					}
				}
			}
		}
	}

	private void _0024dVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_FormationActorsWithoutSign)
		{
			return;
		}
		foreach (BattleActorChar item in _0024mU._0024NqC())
		{
			if (item._0024DbC() == BattleActorSourceType.Formation && item._0024kbC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0) && item._0024gbC() == (ActorSign)achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isFail = true;
			}
		}
		if (!_1.m_isFail)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024DVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_FormationActorsWithoutCareer)
		{
			return;
		}
		foreach (BattleActorChar item in _0024mU._0024NqC())
		{
			if (item._0024DbC() == BattleActorSourceType.Formation && item._0024kbC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0) && item._0024ibC() == (CareerType)achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isFail = true;
			}
		}
		if (!_1.m_isFail)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024eVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamDamageGreaterThanWithFormationActorCount || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamBossDamageGreaterThanWithFormationActorCount)
		{
			int num = m_owner._0024PyC()._0024PSC(BattleTeamType.TeamA);
			int num2 = achievementCondition.ConditionParam1.get_Item(0);
			if (!PropertyCompare._0024Lf(achievementCondition.ConditionParam2.get_Item(0), num, num2))
			{
				_1.m_isFail = true;
			}
		}
	}

	private void _0024EVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorHpPercentGreaterThanWhenBattleEnd)
		{
			BattleActorBase battleActorBase = _0024mU._0024LqC(achievementCondition.ConditionParam1.get_Item(0));
			if (battleActorBase != null && battleActorBase.GetHpPercent() >= achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024fVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorHpPercentLessThanWhenBattleEnd)
		{
			BattleActorBase battleActorBase = _0024mU._0024LqC(achievementCondition.ConditionParam1.get_Item(0));
			if (battleActorBase != null && battleActorBase.GetHpPercent() <= achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024FVA(BattleAchievement _1, DamageInfo _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorHurtPercentStat)
		{
			return;
		}
		if (achievementCondition.ConditionParam4.get_Item(0) > 0 && _0024MU._0024gUC() > achievementCondition.ConditionParam4.get_Item(0))
		{
			_1.m_isFail = true;
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		bool flag = true;
		if (_1.m_srcActor != null)
		{
			flag = !BattleTeamTypeRelationship._0024FyA(_1.m_srcActor, _1.m_destActor);
		}
		if ((num == _1.m_destActor._0024EbC()) & flag)
		{
			_1._0024BwA(0, _1.m_damage);
			if (_1._0024AwA(0) * 100 / _1.m_destActor._0024dBC() >= achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024gVA(BattleAchievement _1, DamageInfo _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleDamageGreaterThan && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleBossDamageGreaterThan) || !(_1.m_srcActor is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		if (num != 0 && battleActorChar._0024QeC() != num)
		{
			return;
		}
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleBossDamageGreaterThan)
		{
			BattleActorChar battleActorChar2 = _1.m_destActor as BattleActorChar;
			if (battleActorChar2 == null)
			{
				return;
			}
			for (BattleActorChar battleActorChar3 = battleActorChar2._0024aI(); battleActorChar3 != null; battleActorChar3 = battleActorChar2._0024aI())
			{
				battleActorChar2 = battleActorChar3;
			}
			if (!battleActorChar2._0024Hi() || battleActorChar2._0024yfC() == battleActorChar._0024yfC())
			{
				return;
			}
		}
		_0024GVA(_1, _1, out var _2);
		if (((_2 >= 0) ? _1._0024AwA(_2) : _1.AllDamage) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024GVA(BattleAchievement _1, DamageInfo _1, out int _1)
	{
		_1 = -1;
		if (_1.m_sourceInfo == null || _1.m_sourceInfo.m_srcType != DamageSourceType.Skill || _1.m_srcActor == null || _1.m_destActor == null)
		{
			return;
		}
		int num = _1.m_srcActor._0024EbC();
		int num2 = _1.m_destActor._0024EbC();
		int num3 = -1;
		for (int i = 0; i < 15; i += 3)
		{
			int num4 = _1._0024AwA(i);
			int num5 = _1._0024AwA(i + 1);
			if (num4 == num && num5 == num2)
			{
				num3 = i;
				break;
			}
		}
		if (num3 < 0)
		{
			for (int j = 0; j < 15; j += 3)
			{
				if (_1._0024AwA(j) == 0)
				{
					num3 = j;
					_1._0024bwA(num3, num);
					_1._0024bwA(num3 + 1, num2);
					break;
				}
			}
		}
		if (num3 >= 0)
		{
			_1 = num3 + 2;
			_1._0024BwA(_1, _1.AllDamage);
		}
	}

	private void _0024hVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleDamageGreaterThan || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleBossDamageGreaterThan)
		{
			_1._0024awA();
		}
	}

	private void _0024HVA(BattleAchievement _1, DamageInfo _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterTotalDamageGreaterThan && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterTotalBossDamageGreaterThan) || !(_1.m_srcActor is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		if (num == 0 || battleActorChar._0024QeC() == num)
		{
			int _2;
			if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterTotalBossDamageGreaterThan)
			{
				_2 = _0024nU._0024ccd(battleActorChar);
			}
			else
			{
				_0024nU._0024bcd(battleActorChar, out _2, out var _);
			}
			if (_2 >= achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024iVA(BattleAchievement _1, DamageInfo _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_SingleTurnTeamDamageGreaterThan && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_SingleTurnTeamBossDamageGreaterThan) || !(_1.m_srcActor is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		if (num >= 0 && num != _0024MU._0024gUC())
		{
			return;
		}
		int num2;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_SingleTurnTeamBossDamageGreaterThan)
		{
			if (num < 0)
			{
				num = _0024MU._0024gUC();
			}
			num2 = _0024nU._0024Ccd(battleActorChar._0024yfC(), num, num);
		}
		else
		{
			num2 = _0024nU._0024Bcd(battleActorChar._0024yfC(), num, num);
		}
		if (num2 >= achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024IVA(BattleAchievement _1, DamageInfo _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTurnTeamDamageGreaterThan || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTurnTeamBossDamageGreaterThan) && _1.m_srcActor is BattleActorChar battleActorChar)
		{
			int num = achievementCondition.ConditionParam1.get_Item(0);
			int num2 = achievementCondition.ConditionParam2.get_Item(0);
			if (((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTurnTeamBossDamageGreaterThan) ? _0024nU._0024Ccd(battleActorChar._0024yfC(), num, num2) : _0024nU._0024Bcd(battleActorChar._0024yfC(), num, num2)) >= achievementCondition.ConditionParam4.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024jVA(BattleAchievement _1, DamageInfo _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamDamageGreaterThanWithFormationActorCount || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamBossDamageGreaterThanWithFormationActorCount) && _1.m_srcActor is BattleActorChar battleActorChar && battleActorChar._0024KbC() is BattleTeamPlayer battleTeamPlayer && ((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamBossDamageGreaterThanWithFormationActorCount) ? _0024nU._0024UZC(battleTeamPlayer._0024IIA()) : _0024nU._0024uZC(battleTeamPlayer._0024IIA())) >= achievementCondition.ConditionParam4.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024JVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorDontBeHurt && !_0024nU._0024RBd(achievementCondition.ConditionParam1.get_Item(0)))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024kVA(BattleAchievement _1, int _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorAttachBuf || achievementCondition.ConditionParam1.Count <= 0 || achievementCondition.ConditionParam2.Count <= 0 || achievementCondition.ConditionParam4.Count <= 0 || achievementCondition.ConditionParam1.get_Item(0) != _1)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < achievementCondition.ConditionParam2.Count; i++)
		{
			if (achievementCondition.ConditionParam2.get_Item(i) == _1)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			if (achievementCondition.ConditionParam4.get_Item(0) != 0)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isFail = true;
			}
		}
	}

	private void _0024KVA(BattleAchievement _1, BattleActorChar _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorReachZoneBeforeTurn)
		{
			return;
		}
		if (_0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isFail = true;
		}
		else if (_1._0024EbC() == achievementCondition.ConditionParam1.get_Item(0))
		{
			Grid2D curLocation = _1._0024pbC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024lVA(BattleAchievement _1, BattleActorChar _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorReachZoneBeforeTurn)
		{
			return;
		}
		if (_0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isFail = true;
		}
		else if (_1._0024kbC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0))
		{
			Grid2D curLocation = _1._0024pbC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024LVA(BattleAchievement _1, BattleActorChar _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorDontReachZoneBeforeTurn)
		{
			return;
		}
		if (!_1.m_isFail && (_0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(0) || (m_owner._0024SyC()._0024jVC() && _0024MU._0024gUC() <= achievementCondition.ConditionParam2.get_Item(0))))
		{
			_1.m_isMatch = true;
		}
		else if (_1._0024EbC() == achievementCondition.ConditionParam1.get_Item(0) && _0024MU._0024gUC() <= achievementCondition.ConditionParam2.get_Item(0))
		{
			Grid2D curLocation = _1._0024pbC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				_1.m_isFail = true;
			}
		}
	}

	private void _0024mVA(BattleAchievement _1, BattleActorChar _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorDontReachZoneBeforeTurn)
		{
			return;
		}
		if (!_1.m_isFail && (_0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(0) || (m_owner._0024SyC()._0024jVC() && _0024MU._0024gUC() <= achievementCondition.ConditionParam2.get_Item(0))))
		{
			_1.m_isMatch = true;
		}
		else if (_1._0024kbC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0) && _0024MU._0024gUC() <= achievementCondition.ConditionParam2.get_Item(0))
		{
			Grid2D curLocation = _1._0024pbC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				_1.m_isFail = true;
			}
		}
	}

	private void _0024MVA(BattleAchievement _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ChooseDialogConfirm && !_1.m_isFail && achievementCondition.ConditionParam1.get_Item(0) == _1)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024nVA(BattleAchievement _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_MultiTriggerTotalTriggerTimes || _1.m_isFail)
		{
			return;
		}
		if (_0024MU._0024gUC() > achievementCondition.ConditionParam4.get_Item(0))
		{
			_1.m_isFail = true;
			return;
		}
		if (achievementCondition.ConditionParam1.Contains(_1))
		{
			_1._0024BwA(0);
		}
		if (_1._0024AwA(0) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024NVA(BattleAchievement _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTriggerTotalTriggerTimesLessBeforeTurn && !_1.m_isFail && _0024MU._0024gUC() <= achievementCondition.ConditionParam4.get_Item(0))
		{
			if (achievementCondition.ConditionParam1.Contains(_1))
			{
				_1._0024BwA(0);
			}
			if (_1._0024AwA(0) >= achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isFail = true;
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024oVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharFlagCountGreaterEqual || _1.m_isFail)
		{
			return;
		}
		if (achievementCondition.ConditionParam2.Count > 1 && _0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(1))
		{
			_1.m_isFail = true;
			return;
		}
		int num = 0;
		if (achievementCondition.ConditionParam4.Count == 0)
		{
			num += m_owner._0024XyC()._0024UBd(0, achievementCondition.ConditionParam1.get_Item(0));
		}
		else
		{
			for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
			{
				num += m_owner._0024XyC()._0024UBd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
			}
		}
		_1.m_isMatch = num >= achievementCondition.ConditionParam2.get_Item(0);
	}

	private void _0024OVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharFlagCountLessEqual || _1.m_isFail || (achievementCondition.ConditionParam2.Count > 1 && _0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(1)))
		{
			return;
		}
		int num = 0;
		if (achievementCondition.ConditionParam4.Count == 0)
		{
			num += m_owner._0024XyC()._0024UBd(0, achievementCondition.ConditionParam1.get_Item(0));
		}
		else
		{
			for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
			{
				num += m_owner._0024XyC()._0024UBd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
			}
		}
		if (num > achievementCondition.ConditionParam2.get_Item(0))
		{
			_1.m_isFail = true;
		}
	}

	private void _0024pVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorFlagCountGreaterEqual || _1.m_isFail)
		{
			return;
		}
		if (achievementCondition.ConditionParam2.Count > 1 && _0024MU._0024gUC() > achievementCondition.ConditionParam2.get_Item(1))
		{
			_1.m_isFail = true;
			return;
		}
		int num = 0;
		for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
		{
			num += m_owner._0024XyC()._0024VBd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
		}
		_1.m_isMatch = num >= achievementCondition.ConditionParam2.get_Item(0);
	}

	private void _0024PVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorFlagCountLessEqual && !_1.m_isFail && (achievementCondition.ConditionParam2.Count <= 1 || _0024MU._0024gUC() <= achievementCondition.ConditionParam2.get_Item(1)))
		{
			int num = 0;
			for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
			{
				num += m_owner._0024XyC()._0024VBd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
			}
			if (num > achievementCondition.ConditionParam2.get_Item(0))
			{
				_1.m_isFail = true;
			}
		}
	}

	private void _0024qVA(BattleAchievement _1, BattleActorChar _1, BattleActorChar _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamKillCharacterCount || _1.m_isFail || !achievementCondition.ConditionParam1.Contains((int)_1._0024kbC()) || !achievementCondition.ConditionParam2.Contains(_1._0024QeC()))
		{
			return;
		}
		for (int i = 0; i < achievementCondition.ConditionParam1.Count && i < achievementCondition.ConditionParam2.Count; i++)
		{
			if (achievementCondition.ConditionParam1.get_Item(i) == (int)_1._0024kbC() && achievementCondition.ConditionParam2.get_Item(i) == _1._0024QeC())
			{
				_1._0024bwA(i, _1._0024AwA(i) + 1);
			}
		}
		bool flag = true;
		for (int j = 0; j < achievementCondition.ConditionParam4.Count; j++)
		{
			if (_1._0024AwA(j) < achievementCondition.ConditionParam4.get_Item(j))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024QVA(BattleAchievement _1, BattleActorChar _1, BattleActorChar _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamKillCharacterCountCalcMode2 && !_1.m_isFail && achievementCondition.ConditionParam1.Contains((int)_1._0024kbC()) && achievementCondition.ConditionParam2.Contains(_1._0024QeC()))
		{
			_1._0024bwA(0, _1._0024AwA(0) + 1);
			if (_1._0024AwA(0) >= achievementCondition.ConditionParam4.get_Item(0))
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024rVA(BattleAchievement _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterAliveCount || _1.m_isFail)
		{
			return;
		}
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			int num = 0;
			int num2 = achievementCondition.ConditionParam1.get_Item(i);
			foreach (BattleActorChar item in _0024mU._0024NqC())
			{
				if (item._0024QeC() == num2 && !item._0024QbC())
				{
					num++;
				}
			}
			_1._0024bwA(i, num);
		}
		bool flag = true;
		for (int j = 0; j < achievementCondition.ConditionParam2.Count; j++)
		{
			if (_1._0024AwA(j) < achievementCondition.ConditionParam2.get_Item(j))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024RVA(BattleAchievement _1, int _1, int _1)
	{
		if (_1.m_isFail || _1.m_isMatch)
		{
			return;
		}
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamTypeAttachBuf || achievementCondition.ConditionParam1.Count <= 0 || achievementCondition.ConditionParam2.Count <= 0 || achievementCondition.ConditionParam4.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024mU._0024LqC(_1);
		if (battleActorBase == null || battleActorBase._0024QbC() || !achievementCondition.ConditionParam1.Contains((int)battleActorBase._0024kbC()) || !achievementCondition.ConditionParam2.Contains(_1) || _1._0024ZVA(_1))
		{
			return;
		}
		_1._0024zVA(_1);
		int num = 0;
		for (int i = 0; i < _1._0024YVA(); i++)
		{
			if (_1._0024AwA(i) != 0)
			{
				num++;
			}
		}
		if (num >= achievementCondition.ConditionParam4.get_Item(0))
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024sVA(BattleAchievement _1, int _1, int _1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = _1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CampActorAttachBuf || achievementCondition.ConditionParam1.Count <= 0 || achievementCondition.ConditionParam2.Count <= 0 || achievementCondition.ConditionParam4.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024mU._0024LqC(_1);
		if (battleActorBase != null && !battleActorBase._0024QbC() && achievementCondition.ConditionParam1.Contains((int)battleActorBase._0024kbC()) && achievementCondition.ConditionParam2.Contains(_1))
		{
			if (achievementCondition.ConditionParam4.get_Item(0) == 1)
			{
				_1.m_isMatch = true;
			}
			else if (achievementCondition.ConditionParam4.get_Item(0) == 0)
			{
				_1.m_isFail = true;
			}
		}
	}

	private void _0024SVA()
	{
		foreach (BattleAchievement item in _0024oU)
		{
			item.m_isMatch = false;
		}
	}
}
