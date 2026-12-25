using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LBStaticActorProcessingAchievement : ILBStaticActorProcessingAchievement, IGameEventPipeListener
{
	private readonly CharacterAchievementInfo _0024vzA;

	protected readonly IStaticActorCompAchievement m_owner;

	protected IStaticActorEnv m_actorEnv;

	protected IGamePlayerActorEnv m_playerEnv;

	private readonly ConfigDataCharacterAchievementInfo _0024VzA;

	private HashSet<GameEventIdDefine> _0024wzA = new HashSet<GameEventIdDefine>();

	public LBStaticActorProcessingAchievement(CharacterAchievementInfo p1, IStaticActorCompAchievement p2, IStaticActorEnv p3, IGamePlayerActorEnv p4)
	{
		_0024vzA = p1;
		_0024VzA = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1.AchievementId);
		m_actorEnv = p3;
		m_playerEnv = p4;
		m_owner = p2;
	}

	public virtual bool _0024jLd()
	{
		_0024Orb();
		return true;
	}

	private EventCategory _0024JLd()
	{
		switch (_0024VzA.CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			_0024orb(GameEventIdDefine.CharacterBattlePowerUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			_0024orb(GameEventIdDefine.CharacterLevelUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			_0024orb(GameEventIdDefine.CharacterInnerPowerGradeUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			_0024orb(GameEventIdDefine.CharacterWeaponLevelUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponGrade:
			_0024orb(GameEventIdDefine.CharacterWeaponGradeUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
			_0024orb(GameEventIdDefine.CharacterEquipEnhance);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			_0024orb(GameEventIdDefine.CharacterStarUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Enchantment:
			_0024orb(GameEventIdDefine.CharacterEquipEnchantment);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
			_0024orb(GameEventIdDefine.DelegateMissionCompleted);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			_0024orb(GameEventIdDefine.AccCharacterDelegateMission);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
			_0024orb(GameEventIdDefine.CompleteWayPointEvent);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
			_0024orb(GameEventIdDefine.RiftSectionPass);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			_0024orb(GameEventIdDefine.AccCharacterRiftWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			_0024orb(GameEventIdDefine.AccCharacterSecretsWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			_0024orb(GameEventIdDefine.AccCharacterArenaWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			_0024orb(GameEventIdDefine.AccCharacterWayPointEvent);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup:
			_0024orb(GameEventIdDefine.SecretsVictory);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			_0024orb(GameEventIdDefine.AccCharacterAssociationBattleWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GetSkill:
			_0024orb(GameEventIdDefine.CharacterLearnSkill);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			_0024orb(GameEventIdDefine.AccCharacterGuard);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			_0024orb(GameEventIdDefine.AccCharacterDoubleAttack);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			_0024orb(GameEventIdDefine.AccCharacterChasingStrike);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			_0024orb(GameEventIdDefine.AccCharacterAttackFast);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			_0024orb(GameEventIdDefine.AccCharacterDodge);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			_0024orb(GameEventIdDefine.AccCharacterCritical);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			_0024orb(GameEventIdDefine.AccCharacterCooperateAttack);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			_0024orb(GameEventIdDefine.AccCharacterDamage);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			_0024orb(GameEventIdDefine.AccCharacterBeDamaged);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			_0024orb(GameEventIdDefine.AccCharacterHeal);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			_0024orb(GameEventIdDefine.AccCharacterUseSkill);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			_0024orb(GameEventIdDefine.AccCharacterTreasureBoxes);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			_0024orb(GameEventIdDefine.DivineWeaponAchievementDialogComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
			_0024orb(GameEventIdDefine.DivineWeaponAchievementBattleFinished);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete:
			_0024orb(GameEventIdDefine.CharacterAchievementReached);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HaveItem:
			_0024orb(GameEventIdDefine.AddItem);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomePlant:
			_0024orb(GameEventIdDefine.HomePlantComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeCooking:
			_0024orb(GameEventIdDefine.HomeCookingComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeTravel:
			_0024orb(GameEventIdDefine.HomeTravelStart);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift:
			_0024orb(GameEventIdDefine.GiveGift);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem:
			_0024orb(GameEventIdDefine.RecoverItem);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
			_0024orb(GameEventIdDefine.AccCharacterUseSkill);
			break;
		}
		return EventPipeHelper._0024KHb()._0024mHb(_0024wzA.ToList());
	}

	EventCategory IGameEventPipeListener.GetCategoryMask()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JLd
		return this._0024JLd();
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024wzA.ToList();
	}

	private void _0024kLd(GameEvent p1)
	{
		if (!_0024GLd() && _0024Nrb(p1) && _0024wzA.Contains(p1.m_eventId))
		{
			switch (p1.m_eventId)
			{
			case GameEventIdDefine.DelegateMissionCompleted:
				_0024hrb(p1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.CharacterEquipEnhance:
				_0024Irb(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.CharacterEquipEnchantment:
				_0024jrb(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				_0024irb(p1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.RiftSectionPass:
				_0024Hrb(p1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.CharacterLearnSkill:
				_0024Jrb(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.SecretsVictory:
				_0024krb(p1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.DivineWeaponAchievementBattleFinished:
				_0024Krb(p1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.HomePlantComplete:
				_0024lrb(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.HomeCookingComplete:
				_0024Lrb(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.HomeTravelStart:
				_0024mrb(p1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.GiveGift:
				_0024Mrb(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.RecoverItem:
				_0024nrb(p1 as GameEventDefault);
				break;
			}
			_0024Orb();
		}
	}

	void IGameEventPipeListener.OnEvent(GameEvent p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kLd
		this._0024kLd(p1);
	}

	private void _0024hrb(EnumableGameEvent p1)
	{
		switch (_0024prb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
			if (p1.m_p1 == _0024VzA.P1)
			{
				_0024Prb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
			if (p1.m_p1 == _0024VzA.P1 && p1.m_param.Contains(_0024VzA.P2))
			{
				_0024Prb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
			if (p1.m_p1 == _0024VzA.P2 || p1.m_p1 == _0024VzA.P3 || p1.m_p1 == _0024VzA.P4)
			{
				_0024Prb(_0024fLd() + 1);
			}
			break;
		}
	}

	private void _0024Hrb(EnumableGameEvent p1)
	{
		switch (_0024prb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
			if (p1.m_p1 == _0024VzA.P1)
			{
				_0024Prb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
		{
			int p2 = _0024VzA.P1;
			int p3 = _0024VzA.P2;
			if (p1.m_p1 == p2 && p1.m_param.Contains(p3))
			{
				_0024Prb(1);
			}
			break;
		}
		}
	}

	private void _0024irb(EnumableGameEvent p1)
	{
		switch (_0024prb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		{
			int p4 = _0024VzA.P1;
			if (p1.m_p1 == p4)
			{
				_0024Prb(1);
			}
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
		{
			int p2 = _0024VzA.P1;
			int p3 = _0024VzA.P2;
			if (p1.m_p1 == p2 && p1.m_param != null && p1.m_param.Contains(p3))
			{
				_0024Prb(1);
			}
			break;
		}
		}
	}

	private void _0024Irb(GameEventDefault p1)
	{
	}

	private void _0024jrb(GameEventDefault p1)
	{
		_ = p1.m_p1;
		int p2 = p1.m_p2;
		if (_0024VzA.P1 == p2)
		{
			_0024Prb(1);
		}
	}

	private void _0024Jrb(GameEventDefault p1)
	{
	}

	private void _0024krb(EnumableGameEvent p1)
	{
		if (_0024VzA.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets)
		{
			if (p1.m_p1 == _0024VzA.P1 && p1.m_p2 == _0024VzA.P2)
			{
				_0024Prb(1);
			}
		}
		else if (_0024VzA.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup && p1.m_p1 == _0024VzA.P1 && p1.m_p2 >= _0024VzA.P2 && p1.m_p2 <= _0024VzA.P3)
		{
			_0024Prb(_0024fLd() + 1);
		}
	}

	private void _0024Krb(EnumableGameEvent p1)
	{
		if (_0024VzA.P1 == p1.m_p2)
		{
			_0024Prb(1);
		}
	}

	private void _0024lrb(GameEventDefault p1)
	{
		if (_0024VzA.P1 == p1.m_p1 || _0024VzA.P2 == p1.m_p1)
		{
			_0024Prb(1);
		}
	}

	private void _0024Lrb(GameEventDefault p1)
	{
		if (_0024VzA.P1 == p1.m_p1)
		{
			_0024Prb(1);
		}
	}

	private void _0024mrb(EnumableGameEvent p1)
	{
		if (_0024VzA.P1 == p1.m_p1)
		{
			_0024Prb(1);
		}
	}

	private void _0024Mrb(GameEventDefault p1)
	{
		int num = _0024fLd();
		if (_0024VzA.P1 == 0)
		{
			_0024Prb(num + p1.m_p3);
		}
		else if (_0024VzA.P1 == p1.m_p2)
		{
			_0024Prb(num + p1.m_p3);
		}
	}

	private void _0024nrb(GameEventDefault p1)
	{
		if (_0024VzA.P1 == p1.m_p2)
		{
			_0024Prb(_0024fLd() + p1.m_p3);
		}
	}

	private bool _0024Nrb(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharacterBattlePowerUp:
		case GameEventIdDefine.CharacterLevelUp:
		case GameEventIdDefine.CharacterStarUp:
		case GameEventIdDefine.CharacterEquipEnhance:
		case GameEventIdDefine.CharacterEquipEnchantment:
		case GameEventIdDefine.CharacterWeaponLevelUp:
		case GameEventIdDefine.CharacterInnerPowerGradeUp:
		case GameEventIdDefine.CharacterLearnSkill:
		case GameEventIdDefine.CharacterAchievementReached:
		case GameEventIdDefine.CharacterWeaponGradeUp:
		case GameEventIdDefine.AccCharacterBattle:
		case GameEventIdDefine.AccCharacterDelegateMission:
		case GameEventIdDefine.AccCharacterRiftWin:
		case GameEventIdDefine.AccCharacterArenaWin:
		case GameEventIdDefine.AccCharacterSecretsWin:
		case GameEventIdDefine.AccCharacterWayPointEvent:
		case GameEventIdDefine.AccCharacterGuard:
		case GameEventIdDefine.AccCharacterDoubleAttack:
		case GameEventIdDefine.AccCharacterChasingStrike:
		case GameEventIdDefine.AccCharacterAttackFast:
		case GameEventIdDefine.AccCharacterDodge:
		case GameEventIdDefine.AccCharacterCritical:
		case GameEventIdDefine.AccCharacterCooperateAttack:
		case GameEventIdDefine.AccCharacterDamage:
		case GameEventIdDefine.AccCharacterBeDamaged:
		case GameEventIdDefine.AccCharacterHeal:
		case GameEventIdDefine.AccCharacterUseSkill:
		case GameEventIdDefine.AccCharacterTreasureBoxes:
		case GameEventIdDefine.DivineWeaponAchievementBattleFinished:
		case GameEventIdDefine.DivineWeaponAchievementDialogComplete:
		case GameEventIdDefine.GiveGift:
		case GameEventIdDefine.RecoverItem:
			return (p1 as GameEventDefault).m_p1 == m_actorEnv._0024IJC();
		case GameEventIdDefine.DelegateMissionCompleted:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.SecretsVictory:
		case GameEventIdDefine.AccCharacterAssociationBattleWin:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.HomeTravelStart:
			if (!(p1 is EnumableGameEvent enumableGameEvent))
			{
				DebugUtility._0024WDb("GameEvent is not EnumableGameEvent");
				return false;
			}
			if (enumableGameEvent.m_param != null)
			{
				return enumableGameEvent.m_param.Contains(m_actorEnv._0024IJC());
			}
			return false;
		case GameEventIdDefine.AddItem:
		case GameEventIdDefine.HomeCookingComplete:
		case GameEventIdDefine.HomePlantComplete:
			return true;
		default:
			return false;
		}
	}

	private void _0024orb(GameEventIdDefine p1)
	{
		_0024wzA.Add(p1);
	}

	private void _0024Orb()
	{
		if (!_0024GLd() && _0024fLd() >= _0024FLd())
		{
			_0024iLd();
		}
	}

	public int _0024eLd()
	{
		return _0024vzA.AchievementId;
	}

	public ConfigDataCharacterAchievementInfo _0024ELd()
	{
		return _0024VzA;
	}

	public CharacterAchievementCompleteType _0024prb()
	{
		return _0024VzA.CompleteType;
	}

	public int _0024fLd()
	{
		if (_0024GLd())
		{
			return _0024FLd();
		}
		switch (_0024prb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Enchantment:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomePlant:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeCooking:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeTravel:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem:
			return _0024vzA.Progress;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GetSkill:
			if (!m_actorEnv._0024Snd(p1: true, _0024VzA.P1))
			{
				return 0;
			}
			return 1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			return m_actorEnv._0024AKC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			return m_actorEnv._0024WgC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			return m_actorEnv._0024XMd((InnerPowerBranch)_0024VzA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			return m_actorEnv._0024ZOd();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponGrade:
			return m_actorEnv._0024NjC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			return m_actorEnv._0024xgC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.RiftWin);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.SecretsVictory);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.ArenaWin);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			return (int)m_actorEnv._0024dpd(CharStatisticalDataType.WayPointEventFortuitous, _0024VzA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			return (int)m_actorEnv._0024dpd(CharStatisticalDataType.DelegateMission, _0024VzA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
		{
			int p2 = _0024VzA.P1;
			if (m_actorEnv._0024apd(p2))
			{
				return 1;
			}
			return 0;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			return (int)m_actorEnv._0024bpd(StatisticalDataType.CharAssociationBattleWin, _0024VzA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.Guard);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.DoubleAttack);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.ChasingStrike);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.AttackFast);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.Dodge);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.Critical);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.CooperateAttack);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.Damage);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.BeDamaged);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.Heal);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			return (int)m_actorEnv._0024dpd(CharStatisticalDataType.UseSkill, _0024VzA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			return (int)m_actorEnv._0024Cpd(CharStatisticalDataType.TreasureBoxes);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		{
			int num2 = 0;
			List<int> list2 = new List<int>();
			list2.Add(_0024VzA.P1);
			list2.Add(_0024VzA.P2);
			list2.Add(_0024VzA.P3);
			list2.Add(_0024VzA.P4);
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j) != 0)
				{
					ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement2 = m_owner._0024mLd(list2.get_Item(j));
					if (iLBStaticActorProcessingAchievement2 != null && iLBStaticActorProcessingAchievement2._0024GLd())
					{
						num2++;
					}
				}
			}
			return num2;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HaveItem:
			if (!m_playerEnv._0024OOd(_0024VzA.P1, 1))
			{
				return 0;
			}
			return 1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete:
		{
			List<int> list = new List<int>();
			list.Add(_0024VzA.P1);
			list.Add(_0024VzA.P2);
			list.Add(_0024VzA.P3);
			list.Add(_0024VzA.P4);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) != 0)
				{
					ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = m_owner._0024mLd(list.get_Item(i));
					if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024GLd())
					{
						return 1;
					}
				}
			}
			return 0;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
		{
			int p = _0024VzA.P1;
			ConfigDataSkillGroupInfo configDataSkillGroupInfo = ConfigDataLoader.Instance.GetConfigDataSkillGroupInfo(p);
			int num = 0;
			{
				foreach (int skillId in configDataSkillGroupInfo.SkillIds)
				{
					num += (int)m_actorEnv._0024dpd(CharStatisticalDataType.UseSkill, skillId);
				}
				return num;
			}
		}
		default:
			return 0;
		}
	}

	public int _0024FLd()
	{
		switch (_0024prb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Enchantment:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GetSkill:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HaveItem:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomePlant:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeCooking:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeTravel:
			return 1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponGrade:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
			return _0024VzA.P1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
			return _0024VzA.P2;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup:
			return _0024VzA.P4;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		{
			int num = 0;
			if (_0024VzA.P1 != 0)
			{
				num++;
			}
			if (_0024VzA.P2 != 0)
			{
				num++;
			}
			if (_0024VzA.P3 != 0)
			{
				num++;
			}
			if (_0024VzA.P4 != 0)
			{
				num++;
			}
			return num;
		}
		default:
			return int.MaxValue;
		}
	}

	public int _0024gLd()
	{
		return _0024vzA.ParentAchievementId;
	}

	public bool _0024GLd()
	{
		return _0024vzA.IsCompleted;
	}

	public bool _0024hLd()
	{
		return _0024vzA.IsGetReward;
	}

	public void _0024HLd()
	{
		if (_0024GLd() && !_0024hLd())
		{
			m_owner._0024sLd(_0024eLd());
		}
	}

	public void _0024Prb(int p1)
	{
		if (_0024fLd() != p1)
		{
			m_owner._0024RLd(_0024eLd(), p1);
		}
	}

	public void _0024iLd()
	{
		m_owner._0024rLd(_0024eLd());
	}

	public bool _0024ILd()
	{
		if (_0024GLd())
		{
			return false;
		}
		int num = _0024FLd() - 1;
		if (num < 0)
		{
			num = 0;
		}
		switch (_0024prb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			m_actorEnv._0024epd(m_actorEnv._0024IJC(), CharStatisticalDataType.DelegateMission, _0024VzA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.RiftWin, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.SecretsVictory, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.ArenaWin, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			m_actorEnv._0024epd(m_actorEnv._0024IJC(), CharStatisticalDataType.WayPointEventFortuitous, _0024VzA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			m_actorEnv._0024cpd(StatisticalDataType.CharAssociationBattleWin, _0024VzA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.Guard, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.DoubleAttack, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.ChasingStrike, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.AttackFast, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.Dodge, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.Critical, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.CooperateAttack, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.Damage, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.BeDamaged, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.Heal, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			m_actorEnv._0024epd(m_actorEnv._0024IJC(), CharStatisticalDataType.UseSkill, _0024VzA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			m_actorEnv._0024Dpd(m_actorEnv._0024IJC(), CharStatisticalDataType.TreasureBoxes, num);
			break;
		}
		return true;
	}
}
