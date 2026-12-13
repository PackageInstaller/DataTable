using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LBStaticActorProcessingAchievement : ILBStaticActorProcessingAchievement, IGameEventPipeListener
{
	private readonly CharacterAchievementInfo _0024XYA;

	protected readonly IStaticActorCompAchievement m_owner;

	protected IStaticActorEnv m_actorEnv;

	protected IGamePlayerActorEnv m_playerEnv;

	private readonly ConfigDataCharacterAchievementInfo _0024yYA;

	private HashSet<GameEventIdDefine> _0024YYA = new HashSet<GameEventIdDefine>();

	public LBStaticActorProcessingAchievement(CharacterAchievementInfo _1, IStaticActorCompAchievement _1, IStaticActorEnv _1, IGamePlayerActorEnv _1)
	{
		_0024XYA = _1;
		_0024yYA = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1.AchievementId);
		m_actorEnv = _1;
		m_playerEnv = _1;
		m_owner = _1;
	}

	public virtual bool _0024hKd()
	{
		_0024hQb();
		return true;
	}

	private EventCategory _0024HKd()
	{
		switch (_0024yYA.CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			_0024GQb(GameEventIdDefine.CharacterBattlePowerUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			_0024GQb(GameEventIdDefine.CharacterLevelUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			_0024GQb(GameEventIdDefine.CharacterInnerPowerGradeUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			_0024GQb(GameEventIdDefine.CharacterWeaponLevelUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponGrade:
			_0024GQb(GameEventIdDefine.CharacterWeaponGradeUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
			_0024GQb(GameEventIdDefine.CharacterEquipEnhance);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			_0024GQb(GameEventIdDefine.CharacterStarUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Enchantment:
			_0024GQb(GameEventIdDefine.CharacterEquipEnchantment);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
			_0024GQb(GameEventIdDefine.DelegateMissionCompleted);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			_0024GQb(GameEventIdDefine.AccCharacterDelegateMission);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
			_0024GQb(GameEventIdDefine.CompleteWayPointEvent);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
			_0024GQb(GameEventIdDefine.RiftSectionPass);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			_0024GQb(GameEventIdDefine.AccCharacterRiftWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			_0024GQb(GameEventIdDefine.AccCharacterSecretsWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			_0024GQb(GameEventIdDefine.AccCharacterArenaWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			_0024GQb(GameEventIdDefine.AccCharacterWayPointEvent);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup:
			_0024GQb(GameEventIdDefine.SecretsVictory);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			_0024GQb(GameEventIdDefine.AccCharacterAssociationBattleWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GetSkill:
			_0024GQb(GameEventIdDefine.CharacterLearnSkill);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			_0024GQb(GameEventIdDefine.AccCharacterGuard);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			_0024GQb(GameEventIdDefine.AccCharacterDoubleAttack);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			_0024GQb(GameEventIdDefine.AccCharacterChasingStrike);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			_0024GQb(GameEventIdDefine.AccCharacterAttackFast);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			_0024GQb(GameEventIdDefine.AccCharacterDodge);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			_0024GQb(GameEventIdDefine.AccCharacterCritical);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			_0024GQb(GameEventIdDefine.AccCharacterCooperateAttack);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			_0024GQb(GameEventIdDefine.AccCharacterDamage);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			_0024GQb(GameEventIdDefine.AccCharacterBeDamaged);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			_0024GQb(GameEventIdDefine.AccCharacterHeal);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			_0024GQb(GameEventIdDefine.AccCharacterUseSkill);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			_0024GQb(GameEventIdDefine.AccCharacterTreasureBoxes);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			_0024GQb(GameEventIdDefine.DivineWeaponAchievementDialogComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
			_0024GQb(GameEventIdDefine.DivineWeaponAchievementBattleFinished);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete:
			_0024GQb(GameEventIdDefine.CharacterAchievementReached);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HaveItem:
			_0024GQb(GameEventIdDefine.AddItem);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomePlant:
			_0024GQb(GameEventIdDefine.HomePlantComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeCooking:
			_0024GQb(GameEventIdDefine.HomeCookingComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeTravel:
			_0024GQb(GameEventIdDefine.HomeTravelStart);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift:
			_0024GQb(GameEventIdDefine.GiveGift);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem:
			_0024GQb(GameEventIdDefine.RecoverItem);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
			_0024GQb(GameEventIdDefine.AccCharacterUseSkill);
			break;
		}
		return EventPipeHelper._0024Ehb()._0024ghb(_0024YYA.ToList());
	}

	EventCategory IGameEventPipeListener.GetCategoryMask()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HKd
		return this._0024HKd();
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024YYA.ToList();
	}

	private void _0024iKd(GameEvent _1)
	{
		if (!_0024EKd() && _0024gQb(_1) && _0024YYA.Contains(_1.m_eventId))
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.DelegateMissionCompleted:
				_0024Zqb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.CharacterEquipEnhance:
				_0024bQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.CharacterEquipEnchantment:
				_0024BQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				_0024AQb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.RiftSectionPass:
				_0024aQb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.CharacterLearnSkill:
				_0024cQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.SecretsVictory:
				_0024CQb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.DivineWeaponAchievementBattleFinished:
				_0024dQb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.HomePlantComplete:
				_0024DQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.HomeCookingComplete:
				_0024eQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.HomeTravelStart:
				_0024EQb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.GiveGift:
				_0024fQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.RecoverItem:
				_0024FQb(_1 as GameEventDefault);
				break;
			}
			_0024hQb();
		}
	}

	void IGameEventPipeListener.OnEvent(GameEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iKd
		this._0024iKd(_1);
	}

	private void _0024Zqb(EnumableGameEvent _1)
	{
		switch (_0024HQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
			if (_1.m_p1 == _0024yYA.P1)
			{
				_0024iQb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
			if (_1.m_p1 == _0024yYA.P1 && _1.m_param.Contains(_0024yYA.P2))
			{
				_0024iQb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
			if (_1.m_p1 == _0024yYA.P2 || _1.m_p1 == _0024yYA.P3 || _1.m_p1 == _0024yYA.P4)
			{
				_0024iQb(_0024dKd() + 1);
			}
			break;
		}
	}

	private void _0024aQb(EnumableGameEvent _1)
	{
		switch (_0024HQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
			if (_1.m_p1 == _0024yYA.P1)
			{
				_0024iQb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
		{
			int p = _0024yYA.P1;
			int p2 = _0024yYA.P2;
			if (_1.m_p1 == p && _1.m_param.Contains(p2))
			{
				_0024iQb(1);
			}
			break;
		}
		}
	}

	private void _0024AQb(EnumableGameEvent _1)
	{
		switch (_0024HQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		{
			int p3 = _0024yYA.P1;
			if (_1.m_p1 == p3)
			{
				_0024iQb(1);
			}
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
		{
			int p = _0024yYA.P1;
			int p2 = _0024yYA.P2;
			if (_1.m_p1 == p && _1.m_param != null && _1.m_param.Contains(p2))
			{
				_0024iQb(1);
			}
			break;
		}
		}
	}

	private void _0024bQb(GameEventDefault _1)
	{
	}

	private void _0024BQb(GameEventDefault _1)
	{
		_ = _1.m_p1;
		int p = _1.m_p2;
		if (_0024yYA.P1 == p)
		{
			_0024iQb(1);
		}
	}

	private void _0024cQb(GameEventDefault _1)
	{
	}

	private void _0024CQb(EnumableGameEvent _1)
	{
		if (_0024yYA.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets)
		{
			if (_1.m_p1 == _0024yYA.P1 && _1.m_p2 == _0024yYA.P2)
			{
				_0024iQb(1);
			}
		}
		else if (_0024yYA.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup && _1.m_p1 == _0024yYA.P1 && _1.m_p2 >= _0024yYA.P2 && _1.m_p2 <= _0024yYA.P3)
		{
			_0024iQb(_0024dKd() + 1);
		}
	}

	private void _0024dQb(EnumableGameEvent _1)
	{
		if (_0024yYA.P1 == _1.m_p2)
		{
			_0024iQb(1);
		}
	}

	private void _0024DQb(GameEventDefault _1)
	{
		if (_0024yYA.P1 == _1.m_p1 || _0024yYA.P2 == _1.m_p1)
		{
			_0024iQb(1);
		}
	}

	private void _0024eQb(GameEventDefault _1)
	{
		if (_0024yYA.P1 == _1.m_p1)
		{
			_0024iQb(1);
		}
	}

	private void _0024EQb(EnumableGameEvent _1)
	{
		if (_0024yYA.P1 == _1.m_p1)
		{
			_0024iQb(1);
		}
	}

	private void _0024fQb(GameEventDefault _1)
	{
		int num = _0024dKd();
		if (_0024yYA.P1 == 0)
		{
			_0024iQb(num + _1.m_p3);
		}
		else if (_0024yYA.P1 == _1.m_p2)
		{
			_0024iQb(num + _1.m_p3);
		}
	}

	private void _0024FQb(GameEventDefault _1)
	{
		if (_0024yYA.P1 == _1.m_p2)
		{
			_0024iQb(_0024dKd() + _1.m_p3);
		}
	}

	private bool _0024gQb(GameEvent _1)
	{
		switch (_1.m_eventId)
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
			return (_1 as GameEventDefault).m_p1 == m_actorEnv._0024MIC();
		case GameEventIdDefine.DelegateMissionCompleted:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.SecretsVictory:
		case GameEventIdDefine.AccCharacterAssociationBattleWin:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.HomeTravelStart:
			if (!(_1 is EnumableGameEvent enumableGameEvent))
			{
				DebugUtility._0024rdb("GameEvent is not EnumableGameEvent");
				return false;
			}
			if (enumableGameEvent.m_param != null)
			{
				return enumableGameEvent.m_param.Contains(m_actorEnv._0024MIC());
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

	private void _0024GQb(GameEventIdDefine _1)
	{
		_0024YYA.Add(_1);
	}

	private void _0024hQb()
	{
		if (!_0024EKd() && _0024dKd() >= _0024DKd())
		{
			_0024gKd();
		}
	}

	public int _0024cKd()
	{
		return _0024XYA.AchievementId;
	}

	public ConfigDataCharacterAchievementInfo _0024CKd()
	{
		return _0024yYA;
	}

	public CharacterAchievementCompleteType _0024HQb()
	{
		return _0024yYA.CompleteType;
	}

	public int _0024dKd()
	{
		if (_0024EKd())
		{
			return _0024DKd();
		}
		switch (_0024HQb())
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
			return _0024XYA.Progress;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GetSkill:
			if (!m_actorEnv._0024Qmd(_1: true, _0024yYA.P1))
			{
				return 0;
			}
			return 1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			return m_actorEnv._0024dJC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			return m_actorEnv._0024bFC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			return m_actorEnv._0024VLd((InnerPowerBranch)_0024yYA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			return m_actorEnv._0024XNd();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponGrade:
			return m_actorEnv._0024RiC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			return m_actorEnv._0024BFC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.RiftWin);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.SecretsVictory);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.ArenaWin);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			return (int)m_actorEnv._0024bod(CharStatisticalDataType.WayPointEventFortuitous, _0024yYA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			return (int)m_actorEnv._0024bod(CharStatisticalDataType.DelegateMission, _0024yYA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
		{
			int p2 = _0024yYA.P1;
			if (m_actorEnv._0024yNd(p2))
			{
				return 1;
			}
			return 0;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			return (int)m_actorEnv._0024zNd(StatisticalDataType.CharAssociationBattleWin, _0024yYA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.Guard);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.DoubleAttack);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.ChasingStrike);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.AttackFast);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.Dodge);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.Critical);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.CooperateAttack);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.Damage);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.BeDamaged);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.Heal);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			return (int)m_actorEnv._0024bod(CharStatisticalDataType.UseSkill, _0024yYA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			return (int)m_actorEnv._0024Aod(CharStatisticalDataType.TreasureBoxes);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		{
			int num2 = 0;
			List<int> list2 = new List<int>();
			list2.Add(_0024yYA.P1);
			list2.Add(_0024yYA.P2);
			list2.Add(_0024yYA.P3);
			list2.Add(_0024yYA.P4);
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j) != 0)
				{
					ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement2 = m_owner._0024kKd(list2.get_Item(j));
					if (iLBStaticActorProcessingAchievement2 != null && iLBStaticActorProcessingAchievement2._0024EKd())
					{
						num2++;
					}
				}
			}
			return num2;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HaveItem:
			if (!m_playerEnv._0024MNd(_0024yYA.P1, 1))
			{
				return 0;
			}
			return 1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete:
		{
			List<int> list = new List<int>();
			list.Add(_0024yYA.P1);
			list.Add(_0024yYA.P2);
			list.Add(_0024yYA.P3);
			list.Add(_0024yYA.P4);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) != 0)
				{
					ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = m_owner._0024kKd(list.get_Item(i));
					if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024EKd())
					{
						return 1;
					}
				}
			}
			return 0;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
		{
			int p = _0024yYA.P1;
			ConfigDataSkillGroupInfo configDataSkillGroupInfo = ConfigDataLoader.Instance.GetConfigDataSkillGroupInfo(p);
			int num = 0;
			{
				foreach (int skillId in configDataSkillGroupInfo.SkillIds)
				{
					num += (int)m_actorEnv._0024bod(CharStatisticalDataType.UseSkill, skillId);
				}
				return num;
			}
		}
		default:
			return 0;
		}
	}

	public int _0024DKd()
	{
		switch (_0024HQb())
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
			return _0024yYA.P1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
			return _0024yYA.P2;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup:
			return _0024yYA.P4;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		{
			int num = 0;
			if (_0024yYA.P1 != 0)
			{
				num++;
			}
			if (_0024yYA.P2 != 0)
			{
				num++;
			}
			if (_0024yYA.P3 != 0)
			{
				num++;
			}
			if (_0024yYA.P4 != 0)
			{
				num++;
			}
			return num;
		}
		default:
			return int.MaxValue;
		}
	}

	public int _0024eKd()
	{
		return _0024XYA.ParentAchievementId;
	}

	public bool _0024EKd()
	{
		return _0024XYA.IsCompleted;
	}

	public bool _0024fKd()
	{
		return _0024XYA.IsGetReward;
	}

	public void _0024FKd()
	{
		if (_0024EKd() && !_0024fKd())
		{
			m_owner._0024qKd(_0024cKd());
		}
	}

	public void _0024iQb(int _1)
	{
		if (_0024dKd() != _1)
		{
			m_owner._0024PKd(_0024cKd(), _1);
		}
	}

	public void _0024gKd()
	{
		m_owner._0024pKd(_0024cKd());
	}

	public bool _0024GKd()
	{
		if (_0024EKd())
		{
			return false;
		}
		int num = _0024DKd() - 1;
		if (num < 0)
		{
			num = 0;
		}
		switch (_0024HQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			m_actorEnv._0024cod(m_actorEnv._0024MIC(), CharStatisticalDataType.DelegateMission, _0024yYA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.RiftWin, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.SecretsVictory, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.ArenaWin, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			m_actorEnv._0024cod(m_actorEnv._0024MIC(), CharStatisticalDataType.WayPointEventFortuitous, _0024yYA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			m_actorEnv._0024aod(StatisticalDataType.CharAssociationBattleWin, _0024yYA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.Guard, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.DoubleAttack, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.ChasingStrike, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.AttackFast, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.Dodge, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.Critical, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.CooperateAttack, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.Damage, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.BeDamaged, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.Heal, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			m_actorEnv._0024cod(m_actorEnv._0024MIC(), CharStatisticalDataType.UseSkill, _0024yYA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			m_actorEnv._0024Bod(m_actorEnv._0024MIC(), CharStatisticalDataType.TreasureBoxes, num);
			break;
		}
		return true;
	}
}
