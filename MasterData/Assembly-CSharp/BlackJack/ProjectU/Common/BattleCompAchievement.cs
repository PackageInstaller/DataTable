using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompAchievement : BattleCompBase, IBattleCompAchievement, IBattleCompBase, IBattleEventProcessor
{
	private IBattleCompActorContainer _0024bv;

	private IBattleCompFightBase _0024Bv;

	private IBattleCompStat _0024cv;

	private IBattleCompRecord _0024Cv;

	private List<BattleAchievement> _0024dv = new List<BattleAchievement>();

	private List<int> _0024Dv = new List<int>();

	private Func<BattleActorChar, bool> _0024ev = (BattleActorChar battleActorChar) =>
	{
		if (battleActorChar == null)
		{
			return false;
		}
		return battleActorChar._0024vgC() == BattleActorSourceType.Init || battleActorChar._0024vgC() == BattleActorSourceType.Formation;
	};

	private Func<BattleActorChar, bool> _0024Ev = (BattleActorChar battleActorChar) => battleActorChar != null && battleActorChar._0024vgC() == BattleActorSourceType.Formation;

	public BattleCompAchievement(IBattleCompOwner p1, List<int> p2)
		: base(p1)
	{
		if (p2 != null)
		{
			_0024Dv.AddRange(p2);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024bv = m_owner._0024tDd();
		_0024Bv = m_owner._0024VDd();
		_0024cv = m_owner._0024Bed();
		_0024Cv = m_owner._0024xDd();
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in m_compBasicCtx._0024yeC().BattleAchievementInfos)
		{
			if (!_0024Dv.Contains(battleAchievementInfo.ID))
			{
				BattleAchievement battleAchievement = new BattleAchievement();
				battleAchievement.m_achievementId = battleAchievementInfo.ID;
				battleAchievement.m_confInfo = battleAchievementInfo;
				_0024dv.Add(battleAchievement);
			}
		}
		return true;
	}

	public virtual IEnumerable<int> _0024idd()
	{
		foreach (BattleAchievement item in _0024dv)
		{
			if (item._0024YwA())
			{
				yield return item.m_achievementId;
			}
		}
	}

	public List<int> _0024Idd()
	{
		return _0024Dv;
	}

	public bool _0024jdd(int p1)
	{
		return _0024Dv.Contains(p1);
	}

	public int _0024Jdd(IEnumerable<int> p1)
	{
		return p1.Count((int p2) => _0024jdd(p2));
	}

	public virtual void _0024lVC(BattleEvent p1)
	{
		foreach (BattleAchievement item in _0024dv)
		{
			_0024RVA(item, p1);
			if (p1._0024bzA() == BattleEventType.BattleEventType_OnWin && item._0024YwA() && !_0024Cv._0024YBd().m_achievements.Contains(item.m_achievementId))
			{
				_0024Cv._0024YBd().m_achievements.Add(item.m_achievementId);
			}
		}
	}

	protected bool _0024RVA(BattleAchievement p1, BattleEvent p2)
	{
		if (p1.m_isMatch || p1.m_isFail)
		{
			return false;
		}
		switch (p2._0024bzA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024wVA(p1);
			_0024YVA(p1);
			_0024zVA(p1);
			_0024ZVA(p1);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = p2 as BattleEventOnActorDie;
			int p3 = battleEventOnActorDie.DeadActor._0024wgC();
			_0024TVA(p1, p3);
			_0024uVA(p1);
			_0024UVA(p1);
			_0024vVA(p1, p3);
			BattleActorChar attackActor = battleEventOnActorDie.AttackActor;
			if (attackActor != null)
			{
				int num = attackActor._0024wgC();
				_0024sVA(p1, p3, num);
				_0024VVA(p1, num);
				_0024LwA(p1, attackActor, battleEventOnActorDie.DeadActor);
				_0024mwA(p1, attackActor, battleEventOnActorDie.DeadActor);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorMove:
		{
			BattleActorChar actor = (p2 as BattleEventOnActorMove).Actor;
			_0024gwA(p1, actor);
			_0024GwA(p1, actor);
			_0024hwA(p1, actor);
			_0024HwA(p1, actor);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnHit:
		{
			DamageInfo damageInfo = (p2 as BattleEventOnActorOnHit).DamageInfo;
			_0024bwA(p1, damageInfo);
			_0024BwA(p1, damageInfo);
			_0024dwA(p1, damageInfo);
			_0024DwA(p1, damageInfo);
			_0024ewA(p1, damageInfo);
			_0024EwA(p1, damageInfo);
			break;
		}
		case BattleEventType.BattleEventType_OnWin:
			_0024SVA(p1);
			_0024tVA(p1);
			_0024WVA(p1);
			_0024xVA(p1);
			_0024fwA(p1);
			_0024XVA(p1);
			_0024yVA(p1);
			_0024awA(p1);
			_0024AwA(p1);
			_0024JwA(p1);
			_0024kwA(p1);
			_0024KwA(p1);
			_0024lwA(p1);
			_0024MwA(p1);
			break;
		case BattleEventType.BattleEventType_OnLose:
			_0024owA();
			break;
		case BattleEventType.BattleEventType_ChooseDialogConfirm:
		{
			int chooseItemId = (p2 as BattleEventChooseDialogConfirm).ChooseItemId;
			_0024iwA(p1, chooseItemId);
			break;
		}
		case BattleEventType.BattleEventType_BufAttach:
		{
			BattleEventBufAttach obj = p2 as BattleEventBufAttach;
			int actorId = obj.ActorId;
			int bufId = obj.BufId;
			_0024FwA(p1, actorId, bufId);
			_0024nwA(p1, actorId, bufId);
			_0024NwA(p1, actorId, bufId);
			break;
		}
		case BattleEventType.BattleEventType_TriggerBeTriggered:
			if (p2 is BattleEventTriggerBeTriggered battleEventTriggerBeTriggered)
			{
				_0024IwA(p1, battleEventTriggerBeTriggered.TriggerId);
				_0024jwA(p1, battleEventTriggerBeTriggered.TriggerId);
			}
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			_0024CwA(p1);
			break;
		}
		if (p1.m_isMatch)
		{
			DebugUtility._0024VDb("UpdateAchievementOnEvent achievement id={0} match", p1.m_achievementId);
		}
		return p1.m_isMatch;
	}

	private void _0024sVA(BattleAchievement p1, int p2, int p3)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorKillActor || p3 != achievementCondition.ConditionParam2.get_Item(0))
		{
			return;
		}
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			if (p2 == achievementCondition.ConditionParam1.get_Item(i))
			{
				p1.m_isMatch = true;
				break;
			}
		}
	}

	private void _0024SVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_WinBeforeTurn && _0024Bv._0024jad() <= achievementCondition.ConditionParam1.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024tVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_DeadActorCountLessThan && _0024cv._0024shd(BattleTeamType.TeamA, _0024Ev) <= achievementCondition.ConditionParam1.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024TVA(BattleAchievement p1, int p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_KillActorBeforeTurn)
		{
			if (_0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isFail = true;
			}
			else if (p2 == achievementCondition.ConditionParam1.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024uVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_KillActorCountBeforeTurn)
		{
			return;
		}
		if (_0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isFail = true;
			return;
		}
		BattleTeamType p2 = (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0);
		if (_0024cv._0024shd(p2) >= achievementCondition.ConditionParam4.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024UVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_KillActorCountByTeamIDBeforeTurn)
		{
			return;
		}
		if (_0024Bv._0024jad() > achievementCondition.ConditionParam4.get_Item(0))
		{
			p1.m_isFail = true;
			return;
		}
		int teamID = achievementCondition.ConditionParam1.get_Item(0);
		if (_0024cv._0024uhd((BattleActorChar battleActorChar) => battleActorChar._0024bGC() == teamID) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024vVA(BattleAchievement p1, int p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorsDeadInATurn)
		{
			return;
		}
		if (p1._0024uwA() == 0)
		{
			p1._0024VwA();
			p1._0024UwA(_0024Bv._0024jad());
		}
		if (_0024Bv._0024jad() != p1._0024wwA(0))
		{
			p1._0024VwA();
			p1._0024UwA(_0024Bv._0024jad());
		}
		p1._0024UwA(p2);
		RepeatedField<int> conditionParam = achievementCondition.ConditionParam1;
		int num = 0;
		for (int i = 1; i < p1._0024uwA(); i++)
		{
			int num2 = p1._0024wwA(i);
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
			p1.m_isMatch = true;
		}
	}

	private void _0024VVA(BattleAchievement p1, int p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorKillCountBeforeTurn)
		{
			return;
		}
		if (_0024Bv._0024jad() > achievementCondition.ConditionParam4.get_Item(0))
		{
			p1.m_isFail = true;
			return;
		}
		if (achievementCondition.ConditionParam1.get_Item(0) == p2)
		{
			p1._0024xwA(0);
		}
		if (p1._0024wwA(0) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024wVA(BattleAchievement p1)
	{
		if (p1.m_confInfo.AchievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_FormationActorCountLessThan)
		{
			int num = m_owner._0024TDd()._0024SyC(BattleTeamType.TeamA);
			int num2 = p1.m_confInfo.AchievementCondition.ConditionParam1.get_Item(0);
			if (num <= num2)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isFail = true;
			}
		}
	}

	private void _0024WVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorAlive)
		{
			return;
		}
		p1.m_isMatch = true;
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			if (_0024cv._0024vhd(achievementCondition.ConditionParam1.get_Item(i)))
			{
				p1.m_isMatch = false;
				break;
			}
		}
	}

	private void _0024xVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorDead)
		{
			return;
		}
		p1.m_isMatch = true;
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			if (!_0024cv._0024vhd(achievementCondition.ConditionParam1.get_Item(i)))
			{
				p1.m_isMatch = false;
				break;
			}
		}
	}

	private void _0024XVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCount && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCountGreaterEqual)
		{
			return;
		}
		BattleTeamBase battleTeamBase = m_owner._0024tDd()._0024MVC(achievementCondition.ConditionParam1.get_Item(0));
		if (battleTeamBase == null)
		{
			p1.m_isMatch = true;
			return;
		}
		bool flag = achievementCondition.ConditionParam4.Count > 0 && achievementCondition.ConditionParam4.get_Item(0) == 1;
		int num = 0;
		foreach (BattleActorBase item in battleTeamBase._0024yHA())
		{
			if ((flag || item._0024vgC() != BattleActorSourceType.Summon) && !item._0024iGC())
			{
				num++;
			}
		}
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCount)
		{
			if (num <= achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
		else if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamActorAliveCountGreaterEqual && num >= achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024yVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CampActorAliveCount)
		{
			return;
		}
		p1.m_isMatch = true;
		IEnumerable<BattleTeamBase> enumerable = m_owner._0024tDd()._0024KVC((BattleTeamType)achievementCondition.ConditionParam1.get_Item(0));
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
			foreach (BattleActorBase item2 in item._0024yHA())
			{
				if ((flag || item2._0024vgC() != BattleActorSourceType.Summon) && !item2._0024iGC())
				{
					num++;
					if (num > achievementCondition.ConditionParam2.get_Item(0))
					{
						p1.m_isMatch = false;
						return;
					}
				}
			}
		}
	}

	private void _0024YVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_FormationActorsWithoutSign)
		{
			return;
		}
		foreach (BattleActorChar item in _0024bv._0024QVC())
		{
			if (item._0024vgC() == BattleActorSourceType.Formation && item._0024BGC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0) && item._0024XgC() == (ActorSign)achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isFail = true;
			}
		}
		if (!p1.m_isFail)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024zVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_FormationActorsWithoutCareer)
		{
			return;
		}
		foreach (BattleActorChar item in _0024bv._0024QVC())
		{
			if (item._0024vgC() == BattleActorSourceType.Formation && item._0024BGC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0) && item._0024ZgC() == (CareerType)achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isFail = true;
			}
		}
		if (!p1.m_isFail)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024ZVA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamDamageGreaterThanWithFormationActorCount || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamBossDamageGreaterThanWithFormationActorCount)
		{
			int p2 = m_owner._0024TDd()._0024SyC(BattleTeamType.TeamA);
			int p3 = achievementCondition.ConditionParam1.get_Item(0);
			if (!PropertyCompare._0024mf(achievementCondition.ConditionParam2.get_Item(0), p2, p3))
			{
				p1.m_isFail = true;
			}
		}
	}

	private void _0024awA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorHpPercentGreaterThanWhenBattleEnd)
		{
			BattleActorBase battleActorBase = _0024bv._0024OVC(achievementCondition.ConditionParam1.get_Item(0));
			if (battleActorBase != null && battleActorBase.GetHpPercent() >= achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024AwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorHpPercentLessThanWhenBattleEnd)
		{
			BattleActorBase battleActorBase = _0024bv._0024OVC(achievementCondition.ConditionParam1.get_Item(0));
			if (battleActorBase != null && battleActorBase.GetHpPercent() <= achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024bwA(BattleAchievement p1, DamageInfo p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorHurtPercentStat)
		{
			return;
		}
		if (achievementCondition.ConditionParam4.get_Item(0) > 0 && _0024Bv._0024jad() > achievementCondition.ConditionParam4.get_Item(0))
		{
			p1.m_isFail = true;
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		bool flag = true;
		if (p2.m_srcActor != null)
		{
			flag = !BattleTeamTypeRelationship._0024bYA(p2.m_srcActor, p2.m_destActor);
		}
		if ((num == p2.m_destActor._0024wgC()) & flag)
		{
			p1._0024xwA(0, p2.m_damage);
			if (p1._0024wwA(0) * 100 / p2.m_destActor._0024UGC() >= achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024BwA(BattleAchievement p1, DamageInfo p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleDamageGreaterThan && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleBossDamageGreaterThan) || !(p2.m_srcActor is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		if (num != 0 && battleActorChar._0024IJC() != num)
		{
			return;
		}
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleBossDamageGreaterThan)
		{
			BattleActorChar battleActorChar2 = p2.m_destActor as BattleActorChar;
			if (battleActorChar2 == null)
			{
				return;
			}
			for (BattleActorChar battleActorChar3 = battleActorChar2._0024aI(); battleActorChar3 != null; battleActorChar3 = battleActorChar2._0024aI())
			{
				battleActorChar2 = battleActorChar3;
			}
			if (!battleActorChar2._0024Hi() || battleActorChar2._0024sKC() == battleActorChar._0024sKC())
			{
				return;
			}
		}
		_0024cwA(p1, p2, out var p3);
		if (((p3 >= 0) ? p1._0024wwA(p3) : p2.AllDamage) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024cwA(BattleAchievement p1, DamageInfo p2, out int p3)
	{
		p3 = -1;
		if (p2.m_sourceInfo == null || p2.m_sourceInfo.m_srcType != DamageSourceType.Skill || p2.m_srcActor == null || p2.m_destActor == null)
		{
			return;
		}
		int num = p2.m_srcActor._0024wgC();
		int num2 = p2.m_destActor._0024wgC();
		int num3 = -1;
		for (int i = 0; i < 15; i += 3)
		{
			int num4 = p1._0024wwA(i);
			int num5 = p1._0024wwA(i + 1);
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
				if (p1._0024wwA(j) == 0)
				{
					num3 = j;
					p1._0024WwA(num3, num);
					p1._0024WwA(num3 + 1, num2);
					break;
				}
			}
		}
		if (num3 >= 0)
		{
			p3 = num3 + 2;
			p1._0024xwA(p3, p2.AllDamage);
		}
	}

	private void _0024CwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleDamageGreaterThan || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterSingleBossDamageGreaterThan)
		{
			p1._0024VwA();
		}
	}

	private void _0024dwA(BattleAchievement p1, DamageInfo p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterTotalDamageGreaterThan && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterTotalBossDamageGreaterThan) || !(p2.m_srcActor is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		if (num == 0 || battleActorChar._0024IJC() == num)
		{
			int p3;
			if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharacterTotalBossDamageGreaterThan)
			{
				p3 = _0024cv._0024gHd(battleActorChar);
			}
			else
			{
				_0024cv._0024fHd(battleActorChar, out p3, out var _);
			}
			if (p3 >= achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024DwA(BattleAchievement p1, DamageInfo p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_SingleTurnTeamDamageGreaterThan && achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_SingleTurnTeamBossDamageGreaterThan) || !(p2.m_srcActor is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = achievementCondition.ConditionParam1.get_Item(0);
		if (num >= 0 && num != _0024Bv._0024jad())
		{
			return;
		}
		int num2;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_SingleTurnTeamBossDamageGreaterThan)
		{
			if (num < 0)
			{
				num = _0024Bv._0024jad();
			}
			num2 = _0024cv._0024GHd(battleActorChar._0024sKC(), num, num);
		}
		else
		{
			num2 = _0024cv._0024FHd(battleActorChar._0024sKC(), num, num);
		}
		if (num2 >= achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024ewA(BattleAchievement p1, DamageInfo p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTurnTeamDamageGreaterThan || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTurnTeamBossDamageGreaterThan) && p2.m_srcActor is BattleActorChar battleActorChar)
		{
			int p3 = achievementCondition.ConditionParam1.get_Item(0);
			int p4 = achievementCondition.ConditionParam2.get_Item(0);
			if (((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTurnTeamBossDamageGreaterThan) ? _0024cv._0024GHd(battleActorChar._0024sKC(), p3, p4) : _0024cv._0024FHd(battleActorChar._0024sKC(), p3, p4)) >= achievementCondition.ConditionParam4.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024EwA(BattleAchievement p1, DamageInfo p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if ((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamDamageGreaterThanWithFormationActorCount || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamBossDamageGreaterThanWithFormationActorCount) && p2.m_srcActor is BattleActorChar battleActorChar && battleActorChar._0024cGC() is BattleTeamPlayer battleTeamPlayer && ((achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamBossDamageGreaterThanWithFormationActorCount) ? _0024cv._0024Yfd(battleTeamPlayer._0024uIA()) : _0024cv._0024yfd(battleTeamPlayer._0024uIA())) >= achievementCondition.ConditionParam4.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024fwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorDontBeHurt && !_0024cv._0024Vhd(achievementCondition.ConditionParam1.get_Item(0)))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024FwA(BattleAchievement p1, int p2, int p3)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorAttachBuf || achievementCondition.ConditionParam1.Count <= 0 || achievementCondition.ConditionParam2.Count <= 0 || achievementCondition.ConditionParam4.Count <= 0 || achievementCondition.ConditionParam1.get_Item(0) != p2)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < achievementCondition.ConditionParam2.Count; i++)
		{
			if (achievementCondition.ConditionParam2.get_Item(i) == p3)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			if (achievementCondition.ConditionParam4.get_Item(0) != 0)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isFail = true;
			}
		}
	}

	private void _0024gwA(BattleAchievement p1, BattleActorChar p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorReachZoneBeforeTurn)
		{
			return;
		}
		if (_0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isFail = true;
		}
		else if (p2._0024wgC() == achievementCondition.ConditionParam1.get_Item(0))
		{
			Grid2D curLocation = p2._0024GGC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024GwA(BattleAchievement p1, BattleActorChar p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorReachZoneBeforeTurn)
		{
			return;
		}
		if (_0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isFail = true;
		}
		else if (p2._0024BGC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0))
		{
			Grid2D curLocation = p2._0024GGC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024hwA(BattleAchievement p1, BattleActorChar p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorDontReachZoneBeforeTurn)
		{
			return;
		}
		if (!p1.m_isFail && (_0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(0) || (m_owner._0024WDd()._0024mbd() && _0024Bv._0024jad() <= achievementCondition.ConditionParam2.get_Item(0))))
		{
			p1.m_isMatch = true;
		}
		else if (p2._0024wgC() == achievementCondition.ConditionParam1.get_Item(0) && _0024Bv._0024jad() <= achievementCondition.ConditionParam2.get_Item(0))
		{
			Grid2D curLocation = p2._0024GGC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				p1.m_isFail = true;
			}
		}
	}

	private void _0024HwA(BattleAchievement p1, BattleActorChar p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamActorDontReachZoneBeforeTurn)
		{
			return;
		}
		if (!p1.m_isFail && (_0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(0) || (m_owner._0024WDd()._0024mbd() && _0024Bv._0024jad() <= achievementCondition.ConditionParam2.get_Item(0))))
		{
			p1.m_isMatch = true;
		}
		else if (p2._0024BGC() == (BattleTeamType)achievementCondition.ConditionParam1.get_Item(0) && _0024Bv._0024jad() <= achievementCondition.ConditionParam2.get_Item(0))
		{
			Grid2D curLocation = p2._0024GGC();
			if (achievementCondition.ConditionParam3.Exists((GridPosition gridPosition) => gridPosition.X == curLocation.m_x && gridPosition.Y == curLocation.m_y))
			{
				p1.m_isFail = true;
			}
		}
	}

	private void _0024iwA(BattleAchievement p1, int p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ChooseDialogConfirm && !p1.m_isFail && achievementCondition.ConditionParam1.get_Item(0) == p2)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024IwA(BattleAchievement p1, int p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_MultiTriggerTotalTriggerTimes || p1.m_isFail)
		{
			return;
		}
		if (_0024Bv._0024jad() > achievementCondition.ConditionParam4.get_Item(0))
		{
			p1.m_isFail = true;
			return;
		}
		if (achievementCondition.ConditionParam1.Contains(p2))
		{
			p1._0024xwA(0);
		}
		if (p1._0024wwA(0) >= achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024jwA(BattleAchievement p1, int p2)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTriggerTotalTriggerTimesLessBeforeTurn && !p1.m_isFail && _0024Bv._0024jad() <= achievementCondition.ConditionParam4.get_Item(0))
		{
			if (achievementCondition.ConditionParam1.Contains(p2))
			{
				p1._0024xwA(0);
			}
			if (p1._0024wwA(0) >= achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isFail = true;
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024JwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharFlagCountGreaterEqual || p1.m_isFail)
		{
			return;
		}
		if (achievementCondition.ConditionParam2.Count > 1 && _0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(1))
		{
			p1.m_isFail = true;
			return;
		}
		int num = 0;
		if (achievementCondition.ConditionParam4.Count == 0)
		{
			num += m_owner._0024Bed()._0024Yhd(0, achievementCondition.ConditionParam1.get_Item(0));
		}
		else
		{
			for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
			{
				num += m_owner._0024Bed()._0024Yhd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
			}
		}
		p1.m_isMatch = num >= achievementCondition.ConditionParam2.get_Item(0);
	}

	private void _0024kwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharFlagCountLessEqual || p1.m_isFail || (achievementCondition.ConditionParam2.Count > 1 && _0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(1)))
		{
			return;
		}
		int num = 0;
		if (achievementCondition.ConditionParam4.Count == 0)
		{
			num += m_owner._0024Bed()._0024Yhd(0, achievementCondition.ConditionParam1.get_Item(0));
		}
		else
		{
			for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
			{
				num += m_owner._0024Bed()._0024Yhd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
			}
		}
		if (num > achievementCondition.ConditionParam2.get_Item(0))
		{
			p1.m_isFail = true;
		}
	}

	private void _0024KwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_ActorFlagCountGreaterEqual || p1.m_isFail)
		{
			return;
		}
		if (achievementCondition.ConditionParam2.Count > 1 && _0024Bv._0024jad() > achievementCondition.ConditionParam2.get_Item(1))
		{
			p1.m_isFail = true;
			return;
		}
		int num = 0;
		for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
		{
			num += m_owner._0024Bed()._0024Zhd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
		}
		p1.m_isMatch = num >= achievementCondition.ConditionParam2.get_Item(0);
	}

	private void _0024lwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorFlagCountLessEqual && !p1.m_isFail && (achievementCondition.ConditionParam2.Count <= 1 || _0024Bv._0024jad() <= achievementCondition.ConditionParam2.get_Item(1)))
		{
			int num = 0;
			for (int i = 0; i < achievementCondition.ConditionParam4.Count; i++)
			{
				num += m_owner._0024Bed()._0024Zhd(achievementCondition.ConditionParam4.get_Item(i), achievementCondition.ConditionParam1.get_Item(0));
			}
			if (num > achievementCondition.ConditionParam2.get_Item(0))
			{
				p1.m_isFail = true;
			}
		}
	}

	private void _0024LwA(BattleAchievement p1, BattleActorChar p2, BattleActorChar p3)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamKillCharacterCount || p1.m_isFail || !achievementCondition.ConditionParam1.Contains((int)p2._0024BGC()) || !achievementCondition.ConditionParam2.Contains(p3._0024IJC()))
		{
			return;
		}
		for (int i = 0; i < achievementCondition.ConditionParam1.Count && i < achievementCondition.ConditionParam2.Count; i++)
		{
			if (achievementCondition.ConditionParam1.get_Item(i) == (int)p2._0024BGC() && achievementCondition.ConditionParam2.get_Item(i) == p3._0024IJC())
			{
				p1._0024WwA(i, p1._0024wwA(i) + 1);
			}
		}
		bool flag = true;
		for (int j = 0; j < achievementCondition.ConditionParam4.Count; j++)
		{
			if (p1._0024wwA(j) < achievementCondition.ConditionParam4.get_Item(j))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024mwA(BattleAchievement p1, BattleActorChar p2, BattleActorChar p3)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_TeamKillCharacterCountCalcMode2 && !p1.m_isFail && achievementCondition.ConditionParam1.Contains((int)p2._0024BGC()) && achievementCondition.ConditionParam2.Contains(p3._0024IJC()))
		{
			p1._0024WwA(0, p1._0024wwA(0) + 1);
			if (p1._0024wwA(0) >= achievementCondition.ConditionParam4.get_Item(0))
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024MwA(BattleAchievement p1)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CharacterAliveCount || p1.m_isFail)
		{
			return;
		}
		for (int i = 0; i < achievementCondition.ConditionParam1.Count; i++)
		{
			int num = 0;
			int num2 = achievementCondition.ConditionParam1.get_Item(i);
			foreach (BattleActorChar item in _0024bv._0024QVC())
			{
				if (item._0024IJC() == num2 && !item._0024iGC())
				{
					num++;
				}
			}
			p1._0024WwA(i, num);
		}
		bool flag = true;
		for (int j = 0; j < achievementCondition.ConditionParam2.Count; j++)
		{
			if (p1._0024wwA(j) < achievementCondition.ConditionParam2.get_Item(j))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024nwA(BattleAchievement p1, int p2, int p3)
	{
		if (p1.m_isFail || p1.m_isMatch)
		{
			return;
		}
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_TeamTypeAttachBuf || achievementCondition.ConditionParam1.Count <= 0 || achievementCondition.ConditionParam2.Count <= 0 || achievementCondition.ConditionParam4.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024bv._0024OVC(p2);
		if (battleActorBase == null || battleActorBase._0024iGC() || !achievementCondition.ConditionParam1.Contains((int)battleActorBase._0024BGC()) || !achievementCondition.ConditionParam2.Contains(p3) || p1._0024vwA(p2))
		{
			return;
		}
		p1._0024UwA(p2);
		int num = 0;
		for (int i = 0; i < p1._0024uwA(); i++)
		{
			if (p1._0024wwA(i) != 0)
			{
				num++;
			}
		}
		if (num >= achievementCondition.ConditionParam4.get_Item(0))
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024NwA(BattleAchievement p1, int p2, int p3)
	{
		ConfigDataBattleAchievementCondition achievementCondition = p1.m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType != BattleAchievementConditionType.BattleAchievementConditionType_CampActorAttachBuf || achievementCondition.ConditionParam1.Count <= 0 || achievementCondition.ConditionParam2.Count <= 0 || achievementCondition.ConditionParam4.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024bv._0024OVC(p2);
		if (battleActorBase != null && !battleActorBase._0024iGC() && achievementCondition.ConditionParam1.Contains((int)battleActorBase._0024BGC()) && achievementCondition.ConditionParam2.Contains(p3))
		{
			if (achievementCondition.ConditionParam4.get_Item(0) == 1)
			{
				p1.m_isMatch = true;
			}
			else if (achievementCondition.ConditionParam4.get_Item(0) == 0)
			{
				p1.m_isFail = true;
			}
		}
	}

	private void _0024owA()
	{
		foreach (BattleAchievement item in _0024dv)
		{
			item.m_isMatch = false;
		}
	}
}
