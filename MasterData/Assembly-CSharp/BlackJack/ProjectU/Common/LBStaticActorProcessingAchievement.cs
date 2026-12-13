using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LBStaticActorProcessingAchievement : ILBStaticActorProcessingAchievement, IGameEventPipeListener
{
	private readonly CharacterAchievementInfo _0024GxA;

	protected readonly IStaticActorCompAchievement m_owner;

	protected IStaticActorEnv m_actorEnv;

	protected IGamePlayerActorEnv m_playerEnv;

	private readonly ConfigDataCharacterAchievementInfo _0024hxA;

	private HashSet<GameEventIdDefine> _0024HxA = new HashSet<GameEventIdDefine>();

	public LBStaticActorProcessingAchievement(CharacterAchievementInfo _1, IStaticActorCompAchievement _1, IStaticActorEnv _1, IGamePlayerActorEnv _1)
	{
		_0024GxA = _1;
		_0024hxA = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1.AchievementId);
		m_actorEnv = _1;
		m_playerEnv = _1;
		m_owner = _1;
	}

	public virtual bool _0024Egd()
	{
		_0024DQb();
		return true;
	}

	private EventCategory _0024fgd()
	{
		switch (_0024hxA.CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			_0024dQb(GameEventIdDefine.CharacterBattlePowerUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			_0024dQb(GameEventIdDefine.CharacterLevelUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			_0024dQb(GameEventIdDefine.CharacterInnerPowerGradeUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			_0024dQb(GameEventIdDefine.CharacterWeaponLevelUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponGrade:
			_0024dQb(GameEventIdDefine.CharacterWeaponGradeUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
			_0024dQb(GameEventIdDefine.CharacterEquipEnhance);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			_0024dQb(GameEventIdDefine.CharacterStarUp);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Enchantment:
			_0024dQb(GameEventIdDefine.CharacterEquipEnchantment);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
			_0024dQb(GameEventIdDefine.DelegateMissionCompleted);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			_0024dQb(GameEventIdDefine.AccCharacterDelegateMission);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
			_0024dQb(GameEventIdDefine.CompleteWayPointEvent);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
			_0024dQb(GameEventIdDefine.RiftSectionPass);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			_0024dQb(GameEventIdDefine.AccCharacterRiftWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			_0024dQb(GameEventIdDefine.AccCharacterSecretsWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			_0024dQb(GameEventIdDefine.AccCharacterArenaWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			_0024dQb(GameEventIdDefine.AccCharacterWayPointEvent);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup:
			_0024dQb(GameEventIdDefine.SecretsVictory);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			_0024dQb(GameEventIdDefine.AccCharacterAssociationBattleWin);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GetSkill:
			_0024dQb(GameEventIdDefine.CharacterLearnSkill);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			_0024dQb(GameEventIdDefine.AccCharacterGuard);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			_0024dQb(GameEventIdDefine.AccCharacterDoubleAttack);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			_0024dQb(GameEventIdDefine.AccCharacterChasingStrike);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			_0024dQb(GameEventIdDefine.AccCharacterAttackFast);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			_0024dQb(GameEventIdDefine.AccCharacterDodge);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			_0024dQb(GameEventIdDefine.AccCharacterCritical);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			_0024dQb(GameEventIdDefine.AccCharacterCooperateAttack);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			_0024dQb(GameEventIdDefine.AccCharacterDamage);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			_0024dQb(GameEventIdDefine.AccCharacterBeDamaged);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			_0024dQb(GameEventIdDefine.AccCharacterHeal);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			_0024dQb(GameEventIdDefine.AccCharacterUseSkill);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			_0024dQb(GameEventIdDefine.AccCharacterTreasureBoxes);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			_0024dQb(GameEventIdDefine.DivineWeaponAchievementDialogComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
			_0024dQb(GameEventIdDefine.DivineWeaponAchievementBattleFinished);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete:
			_0024dQb(GameEventIdDefine.CharacterAchievementReached);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HaveItem:
			_0024dQb(GameEventIdDefine.AddItem);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomePlant:
			_0024dQb(GameEventIdDefine.HomePlantComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeCooking:
			_0024dQb(GameEventIdDefine.HomeCookingComplete);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeTravel:
			_0024dQb(GameEventIdDefine.HomeTravelStart);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift:
			_0024dQb(GameEventIdDefine.GiveGift);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem:
			_0024dQb(GameEventIdDefine.RecoverItem);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
			_0024dQb(GameEventIdDefine.AccCharacterUseSkill);
			break;
		}
		return EventPipeHelper._0024chb()._0024Dhb(_0024HxA.ToList());
	}

	EventCategory IGameEventPipeListener.GetCategoryMask()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fgd
		return this._0024fgd();
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024HxA.ToList();
	}

	private void _0024Fgd(GameEvent _1)
	{
		if (!_0024cgd() && _0024CQb(_1) && _0024HxA.Contains(_1.m_eventId))
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.DelegateMissionCompleted:
				_0024wqb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.CharacterEquipEnhance:
				_0024Xqb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.CharacterEquipEnchantment:
				_0024yqb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				_0024xqb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.RiftSectionPass:
				_0024Wqb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.CharacterLearnSkill:
				_0024Yqb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.SecretsVictory:
				_0024zqb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.DivineWeaponAchievementBattleFinished:
				_0024Zqb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.HomePlantComplete:
				_0024aQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.HomeCookingComplete:
				_0024AQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.HomeTravelStart:
				_0024bQb(_1 as EnumableGameEvent);
				break;
			case GameEventIdDefine.GiveGift:
				_0024BQb(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.RecoverItem:
				_0024cQb(_1 as GameEventDefault);
				break;
			}
			_0024DQb();
		}
	}

	void IGameEventPipeListener.OnEvent(GameEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fgd
		this._0024Fgd(_1);
	}

	private void _0024wqb(EnumableGameEvent _1)
	{
		switch (_0024eQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
			if (_1.m_p1 == _0024hxA.P1)
			{
				_0024EQb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMissionWithCharId:
			if (_1.m_p1 == _0024hxA.P1 && _1.m_param.Contains(_0024hxA.P2))
			{
				_0024EQb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateGruop:
			if (_1.m_p1 == _0024hxA.P2 || _1.m_p1 == _0024hxA.P3 || _1.m_p1 == _0024hxA.P4)
			{
				_0024EQb(_0024Agd() + 1);
			}
			break;
		}
	}

	private void _0024Wqb(EnumableGameEvent _1)
	{
		switch (_0024eQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
			if (_1.m_p1 == _0024hxA.P1)
			{
				_0024EQb(1);
			}
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
		{
			int p = _0024hxA.P1;
			int p2 = _0024hxA.P2;
			if (_1.m_p1 == p && _1.m_param.Contains(p2))
			{
				_0024EQb(1);
			}
			break;
		}
		}
	}

	private void _0024xqb(EnumableGameEvent _1)
	{
		switch (_0024eQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		{
			int p3 = _0024hxA.P1;
			if (_1.m_p1 == p3)
			{
				_0024EQb(1);
			}
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
		{
			int p = _0024hxA.P1;
			int p2 = _0024hxA.P2;
			if (_1.m_p1 == p && _1.m_param != null && _1.m_param.Contains(p2))
			{
				_0024EQb(1);
			}
			break;
		}
		}
	}

	private void _0024Xqb(GameEventDefault _1)
	{
	}

	private void _0024yqb(GameEventDefault _1)
	{
		_ = _1.m_p1;
		int p = _1.m_p2;
		if (_0024hxA.P1 == p)
		{
			_0024EQb(1);
		}
	}

	private void _0024Yqb(GameEventDefault _1)
	{
	}

	private void _0024zqb(EnumableGameEvent _1)
	{
		if (_0024hxA.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_Secrets)
		{
			if (_1.m_p1 == _0024hxA.P1 && _1.m_p2 == _0024hxA.P2)
			{
				_0024EQb(1);
			}
		}
		else if (_0024hxA.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup && _1.m_p1 == _0024hxA.P1 && _1.m_p2 >= _0024hxA.P2 && _1.m_p2 <= _0024hxA.P3)
		{
			_0024EQb(_0024Agd() + 1);
		}
	}

	private void _0024Zqb(EnumableGameEvent _1)
	{
		if (_0024hxA.P1 == _1.m_p2)
		{
			_0024EQb(1);
		}
	}

	private void _0024aQb(GameEventDefault _1)
	{
		if (_0024hxA.P1 == _1.m_p1 || _0024hxA.P2 == _1.m_p1)
		{
			_0024EQb(1);
		}
	}

	private void _0024AQb(GameEventDefault _1)
	{
		if (_0024hxA.P1 == _1.m_p1)
		{
			_0024EQb(1);
		}
	}

	private void _0024bQb(EnumableGameEvent _1)
	{
		if (_0024hxA.P1 == _1.m_p1)
		{
			_0024EQb(1);
		}
	}

	private void _0024BQb(GameEventDefault _1)
	{
		int num = _0024Agd();
		if (_0024hxA.P1 == 0)
		{
			_0024EQb(num + _1.m_p3);
		}
		else if (_0024hxA.P1 == _1.m_p2)
		{
			_0024EQb(num + _1.m_p3);
		}
	}

	private void _0024cQb(GameEventDefault _1)
	{
		if (_0024hxA.P1 == _1.m_p2)
		{
			_0024EQb(_0024Agd() + _1.m_p3);
		}
	}

	private bool _0024CQb(GameEvent _1)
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
			return (_1 as GameEventDefault).m_p1 == m_actorEnv._0024QeC();
		case GameEventIdDefine.DelegateMissionCompleted:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.SecretsVictory:
		case GameEventIdDefine.AccCharacterAssociationBattleWin:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.HomeTravelStart:
			if (!(_1 is EnumableGameEvent enumableGameEvent))
			{
				DebugUtility._0024Pdb("GameEvent is not EnumableGameEvent");
				return false;
			}
			if (enumableGameEvent.m_param != null)
			{
				return enumableGameEvent.m_param.Contains(m_actorEnv._0024QeC());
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

	private void _0024dQb(GameEventIdDefine _1)
	{
		_0024HxA.Add(_1);
	}

	private void _0024DQb()
	{
		if (!_0024cgd() && _0024Agd() >= _0024bgd())
		{
			_0024Dgd();
		}
	}

	public int _0024ZFd()
	{
		return _0024GxA.AchievementId;
	}

	public ConfigDataCharacterAchievementInfo _0024agd()
	{
		return _0024hxA;
	}

	public CharacterAchievementCompleteType _0024eQb()
	{
		return _0024hxA.CompleteType;
	}

	public int _0024Agd()
	{
		if (_0024cgd())
		{
			return _0024bgd();
		}
		switch (_0024eQb())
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
			return _0024GxA.Progress;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GetSkill:
			if (!m_actorEnv._0024oHd(_1: true, _0024hxA.P1))
			{
				return 0;
			}
			return 1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			return m_actorEnv._0024GfC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			return m_actorEnv._0024fbC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			return m_actorEnv._0024thd((InnerPowerBranch)_0024hxA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			return m_actorEnv._0024Ujd();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponGrade:
			return m_actorEnv._0024wDC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			return m_actorEnv._0024FbC();
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.RiftWin);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.SecretsVictory);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.ArenaWin);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			return (int)m_actorEnv._0024yjd(CharStatisticalDataType.WayPointEventFortuitous, _0024hxA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			return (int)m_actorEnv._0024yjd(CharStatisticalDataType.DelegateMission, _0024hxA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
		{
			int p2 = _0024hxA.P1;
			if (m_actorEnv._0024vjd(p2))
			{
				return 1;
			}
			return 0;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			return (int)m_actorEnv._0024wjd(StatisticalDataType.CharAssociationBattleWin, _0024hxA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.Guard);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.DoubleAttack);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.ChasingStrike);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.AttackFast);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.Dodge);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.Critical);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.CooperateAttack);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.Damage);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.BeDamaged);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.Heal);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			return (int)m_actorEnv._0024yjd(CharStatisticalDataType.UseSkill, _0024hxA.P1);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			return (int)m_actorEnv._0024Xjd(CharStatisticalDataType.TreasureBoxes);
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		{
			int num2 = 0;
			List<int> list2 = new List<int>();
			list2.Add(_0024hxA.P1);
			list2.Add(_0024hxA.P2);
			list2.Add(_0024hxA.P3);
			list2.Add(_0024hxA.P4);
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j) != 0)
				{
					ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement2 = m_owner._0024Hgd(list2.get_Item(j));
					if (iLBStaticActorProcessingAchievement2 != null && iLBStaticActorProcessingAchievement2._0024cgd())
					{
						num2++;
					}
				}
			}
			return num2;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_HaveItem:
			if (!m_playerEnv._0024Jjd(_0024hxA.P1, 1))
			{
				return 0;
			}
			return 1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete:
		{
			List<int> list = new List<int>();
			list.Add(_0024hxA.P1);
			list.Add(_0024hxA.P2);
			list.Add(_0024hxA.P3);
			list.Add(_0024hxA.P4);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) != 0)
				{
					ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = m_owner._0024Hgd(list.get_Item(i));
					if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024cgd())
					{
						return 1;
					}
				}
			}
			return 0;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
		{
			int p = _0024hxA.P1;
			ConfigDataSkillGroupInfo configDataSkillGroupInfo = ConfigDataLoader.Instance.GetConfigDataSkillGroupInfo(p);
			int num = 0;
			{
				foreach (int skillId in configDataSkillGroupInfo.SkillIds)
				{
					num += (int)m_actorEnv._0024yjd(CharStatisticalDataType.UseSkill, skillId);
				}
				return num;
			}
		}
		default:
			return 0;
		}
	}

	public int _0024bgd()
	{
		switch (_0024eQb())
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
			return _0024hxA.P1;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem:
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkillGroup:
			return _0024hxA.P2;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccSecretsGroup:
			return _0024hxA.P4;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete:
		{
			int num = 0;
			if (_0024hxA.P1 != 0)
			{
				num++;
			}
			if (_0024hxA.P2 != 0)
			{
				num++;
			}
			if (_0024hxA.P3 != 0)
			{
				num++;
			}
			if (_0024hxA.P4 != 0)
			{
				num++;
			}
			return num;
		}
		default:
			return int.MaxValue;
		}
	}

	public int _0024Bgd()
	{
		return _0024GxA.ParentAchievementId;
	}

	public bool _0024cgd()
	{
		return _0024GxA.IsCompleted;
	}

	public bool _0024Cgd()
	{
		return _0024GxA.IsGetReward;
	}

	public void _0024dgd()
	{
		if (_0024cgd() && !_0024Cgd())
		{
			m_owner._0024Ngd(_0024ZFd());
		}
	}

	public void _0024EQb(int _1)
	{
		if (_0024Agd() != _1)
		{
			m_owner._0024ngd(_0024ZFd(), _1);
		}
	}

	public void _0024Dgd()
	{
		m_owner._0024Mgd(_0024ZFd());
	}

	public bool _0024egd()
	{
		if (_0024cgd())
		{
			return false;
		}
		int num = _0024bgd() - 1;
		if (num < 0)
		{
			num = 0;
		}
		switch (_0024eQb())
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			m_actorEnv._0024zjd(m_actorEnv._0024QeC(), CharStatisticalDataType.DelegateMission, _0024hxA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.RiftWin, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.SecretsVictory, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.ArenaWin, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			m_actorEnv._0024zjd(m_actorEnv._0024QeC(), CharStatisticalDataType.WayPointEventFortuitous, _0024hxA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBattleWinWithCharId:
			m_actorEnv._0024xjd(StatisticalDataType.CharAssociationBattleWin, _0024hxA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccGuard:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.Guard, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDoubleAttack:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.DoubleAttack, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccChasingStrike:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.ChasingStrike, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccFirstAttack:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.AttackFast, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDodge:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.Dodge, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCritical:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.Critical, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccCooperateAttack:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.CooperateAttack, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDamage:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.Damage, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccBeDamaged:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.BeDamaged, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccHeal:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.Heal, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccUseSkill:
			m_actorEnv._0024zjd(m_actorEnv._0024QeC(), CharStatisticalDataType.UseSkill, _0024hxA.P1, num);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccTreasureBoxes:
			m_actorEnv._0024Yjd(m_actorEnv._0024QeC(), CharStatisticalDataType.TreasureBoxes, num);
			break;
		}
		return true;
	}
}
