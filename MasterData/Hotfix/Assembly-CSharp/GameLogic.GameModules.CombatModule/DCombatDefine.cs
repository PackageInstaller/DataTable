using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public static class DCombatDefine
{
	public enum TempAttributeSign
	{
		ReactionDamageBonus,
		TempAttribute,
		WeakElementBonus
	}

	public enum TempAttributeKey
	{
		None,
		RageBallTeammateRatioBonus,
		RageBallSelfRatioBonus,
		SwitchCDSpeed,
		BurningDamageReduce,
		ShockingDamageReduce,
		BlowingDamageReduce
	}

	public enum SpecialAttributeKey
	{
		None,
		Hp,
		HpRatio,
		Rp,
		RpRatio,
		BonusAttack,
		BonusAttackRatio,
		LostHp,
		LostHpRatio
	}

	public enum OtherAttributeSign
	{
		ElementDamageBonus,
		ElementResist
	}

	public enum BuffAttributeKey
	{
		None,
		Life,
		Count
	}

	public enum State
	{
		Null,
		Think,
		Move,
		Attack,
		Hit,
		Status,
		Fail
	}

	public enum Cmd
	{
		Move = 1,
		Shift,
		Turn,
		Stop,
		Attack,
		Fail,
		Switch,
		Respawn,
		Max
	}

	public enum CmdState
	{
		Exec,
		Sync
	}

	public enum EffectSource
	{
		None,
		Action,
		Hit,
		Buff,
		Scene,
		AI,
		SkillAux
	}

	public enum BulletResult
	{
		Shift,
		State,
		Harm,
		Heal,
		Buff1,
		Buff2,
		Buff3,
		Buff4,
		Rage,
		Slp,
		BuffGroup,
		Staminia
	}

	public enum TargetScheme
	{
		Hostile,
		None,
		Ally,
		Self,
		AllyWOSelf,
		All,
		Specific,
		Aide,
		Lord,
		HostileWONeutral,
		SameTeamAsPlayer,
		HostileExcludeTarget,
		CampRed,
		CampBlue,
		TowardTarget
	}

	public enum BuffType
	{
		Vertigo = 0,
		SpeedUp = 1,
		HpChange = 2,
		Cloaking = 3,
		Armor = 4,
		Invincible = 5,
		Penetration = 6,
		HitStrike = 7,
		AttackCombo = 8,
		ConstFloatHit = 9,
		ShieldPointShell = 10,
		GhostInvincible = 11,
		Burning = 12,
		Shocking = 13,
		HpShell = 14,
		Terminate = 15,
		AttrChange = 16,
		Weaken = 17,
		QTEReady = 18,
		StaminaChange = 19,
		RpChange = 20,
		LockHp = 21,
		Freezing = 22,
		SuckHp = 23,
		ShieldPointChange = 24,
		ChangeBuffTime = 25,
		CombaterTimeScale = 26,
		SkillCdMaxChange = 27,
		SlpChange = 28,
		CombatTimeScale = 29,
		ShieldPointSet = 30,
		EnhanceBuffEffect = 31,
		AddCombatRank = 32,
		CombatRankAddRatio = 33,
		CombatRankAutoDecreaseRatio = 34,
		CombatRankHitDecreaseRatio = 35,
		ShieldWillNotDecrease = 36,
		ShieldWillNotIncrease = 37,
		SetBuffLife = 38,
		SkillCdSpeedUp = 39,
		RageGainToTeamMember = 40,
		SpeedRatio = 41,
		ChangeAttrBasedOnBuffCreatorAttr = 42,
		Stunning = 43,
		LockRp = 44,
		AllowInterrupt = 45,
		CreateBullet = 46,
		CreateBuffGroup = 47,
		Blowing = 48,
		NewImmune = 49,
		HitStrikeBeforeHit = 50,
		TutorialBattle = 51,
		LockHpAtRatio = 52,
		BulletParamChangeByBulletAlias = 53,
		ChangeSkillUsageCount = 54,
		ElementDamage = 55,
		TransferBuffOfAlias = 56,
		ReplaceHitEffect = 57,
		SkillCdTimeChange = 58,
		AddAux = 59,
		AddBuffCount = 60,
		SetMaxCount = 61,
		SkillCostChange = 62,
		ChangeElementEndureRatio = 63,
		Frail = 64,
		Mech = 65,
		Avatar = 66,
		ElementEndure = 67,
		Record = 68,
		HateChange = 69,
		ChangeAttrOnCalc = 70,
		WeightChange = 71,
		CreateLinearEffect = 72,
		SwitchCDChange = 73,
		SwitchCombater = 74,
		HpShellChange = 75,
		ChangeBuffCycle = 76,
		DamageShare = 77,
		LockSlp = 78,
		ElementChange = 79,
		DamageInvalid = 80,
		Void = 126,
		Immune = 127
	}

	public enum BuffOverlay
	{
		Cover,
		Add,
		Extend
	}

	public enum LevelSource
	{
		None,
		BuddyAwaken,
		SkillBranch
	}

	public enum IdLevelSource
	{
		None,
		Skill,
		Plugin,
		Equip,
		Awake
	}

	public enum SkillAuxCond_trigger
	{
		DungeonStart = 1,
		HpShell = 2,
		BeHit = 3,
		AttackHitTarget = 4,
		AttackHitEnemyOfAttackType = 5,
		AttackHitEnemyOfElement = 6,
		AttackHitEnemyOfBuffAlias = 7,
		InFightZone = 8,
		HP = 9,
		RP = 10,
		BeCriticaled = 11,
		AttackCritical = 12,
		SwitchOut = 13,
		SwitchIn = 14,
		Fail = 15,
		Combo = 16,
		ShieldPoint = 17,
		KillbyMeUseBullet = 18,
		KillbyMeUseBuff = 19,
		KillbyMe = 20,
		UseSkillAction = 21,
		AddBuff = 22,
		KillbyMeUseSkillAction = 23,
		AttackHitTargetLetShieldEmpty = 24,
		AttackHitTargetLetShieldEmptyUseSkillAction = 25,
		AttackHitTargetLetShieldEmptyUseBullet = 26,
		CombatRankUp = 27,
		AttackHitEnemyUseBullet = 28,
		AttackerCauseTargetElementReaction = 29,
		AttackerCauseTargetCreateBuffOfAlias = 30,
		MyBuffOfAliasCount = 31,
		AddBuffGroup = 32,
		MyHpDecreaseToZeroWhileLockHp = 33,
		CombatRankDown = 34,
		AttackerCauseTargetElementReactionType = 35,
		TeammateUseSkillType = 36,
		RemoveBuff = 37,
		AttackerCauseTargetCreateBuffGroup = 38,
		AttackerCauseTargetDamage = 39,
		AttackerCauseTargetRecover = 40,
		StaminaCost = 41,
		BeHeal = 42,
		Attribute = 43,
		TeamUseSkillAction = 44,
		AttackerBulletCauseTargetDamage = 45,
		DamageByBullet = 46,
		SkillActionEnd = 47,
		BulletTerm = 48,
		InstigatorRemoveBuff = 49,
		InstigatorAddBuff = 50,
		TargetKilledHasBuff = 68
	}

	public enum SkillAuxCond_status
	{
		InvokerUsingSkillAction = 1,
		InvokerHaveBuff,
		TeamHasType,
		TeamHasElement,
		NotInCombatTimeScale,
		AttackerHostileToDefender,
		SufferUsingSkillAction,
		SufferInAttackState,
		InvokerRpValue,
		InvokerHpValue,
		InvokerShieldValue,
		TargetHpValue,
		TargetShieldValue,
		TargetCharacterHasAlias,
		EnemyNumberNearMe,
		EnemyNumberNearMyTargetEnemy,
		CombatRank,
		SufferHaveBuff,
		BulletResult,
		BulletHitStrikeTrigger,
		MyAttackType,
		MyStaminaValue,
		ElementTypeDifferentNumberInTeam,
		ElementTypeNumberInTeam,
		ElementTypeSameNumberInTeam,
		Valid,
		InvokerUsingSkillActionByType,
		InvokerBuffLayers,
		HpLost,
		MyElementType,
		InvokerCharacterHasAlias,
		Attribute,
		InvokerSlpValue,
		SameElementInTeam,
		SufferBuffLayers,
		AttackTypeSameNumberInTeam
	}

	public enum SkillAuxEffectTarget
	{
		Self,
		Target,
		TargetOfAttackType,
		TargetOfElementType,
		AllAliveTeam,
		AliveTeamOfAttackType,
		AliveTeamOfElementType,
		AliveTeamOfBuddyId,
		WhoAttackMe,
		PlayerTeamOnField,
		AliveTeamOfAlias,
		AliveTeamOther,
		TargetHasBuff
	}

	public enum SkillInvoke
	{
		Press,
		Release,
		State,
		HitStrike,
		AIPress,
		AIRelease,
		Aux,
		AttackCombo,
		Slide
	}

	public enum SkillPhase
	{
		Ready,
		Prepare,
		Attack,
		Finish
	}

	public enum HitType
	{
		Normal,
		Launch,
		Float,
		Enhanced,
		Knockout,
		Raise,
		KnockoutByDot,
		InterruptAttack,
		TerminateSuicide
	}

	public enum HitShiftScheme
	{
		Skill,
		Distance,
		MotionRatio
	}

	public interface IFrameUpdator
	{
		int GetTimeScale();

		void Update(FrameWatch time);

		void Play();

		void Stop();
	}

	public enum BuffEffectTarget
	{
		Self,
		InFieldExceptMe,
		OutField,
		All,
		Aide,
		AllCombatersOfAlias,
		RedCamp,
		BlueCamp,
		Owner,
		Filter,
		Teammate,
		Job
	}

	public enum EffectParam
	{
		EffectNotHideWhenShutdown = 1
	}

	public class FrameWatch
	{
		public long startTime;

		public int phase;

		public bool played;

		public bool inputTargeting;

		public bool serverControl;

		public float time;

		public float deltaTime;

		public float timeUnityTime;

		public float deltaTimeUnityTime;
	}

	public class CombatContext
	{
		public DCombater combater;

		public CharacterAttribute baseAttributes;

		public CharacterAttribute attributes;

		public int attackType;

		public int level;

		public CharacterTag trait;

		public static CombatContext Default => new CombatContext
		{
			baseAttributes = new CharacterAttribute(),
			attributes = new CharacterAttribute()
		};
	}

	public class ThinkParams
	{
		public string watchOnScript;

		public string watchOnFunc;

		public float watchOnTimeInterval;
	}

	public class MoveParams
	{
		public Vector3[] moveDest;

		public bool withRunAction;

		public float moveSpeed;

		public int smooth;

		public bool manual;
	}

	public class AttackParams
	{
		public SkillAction activeSkillAction;

		public SkillAction nextSkillAction;

		public DCombater target;

		public Collider targetHitBody;

		public Vector3 refDir;
	}

	public class HitParams
	{
		public GameData_HitAction hitAction;

		public Vector3 hitDir;

		public bool shiftWhenPause;

		public HitShiftScheme shiftScheme;

		public float shiftParam;

		public bool withRotate;

		public float bulletPauseTime;

		public float bulletPauseTimeScale;

		public string failAction;
	}

	public class StatusParam
	{
		public byte priority;
	}

	public const int HintMemberCount = 5;

	public const byte StatePriority_Null = 0;

	public const byte StatePriority_Think = 1;

	public const byte StatePriority_AutoMove = 4;

	public const byte StatePriority_Move = 5;

	public const byte StatePriority_Attack = 20;

	public const byte StatePriority_Hit = 40;

	public const byte StatePriority_StatusWeak = 40;

	public const byte StatePriority_StatusNormal = 60;

	public const byte StatePriority_StatusVertigo = 61;

	public const byte StatePriority_StatusFloatUp = 62;

	public const byte StatePriority_Fail = 70;

	public const string VoiceCharEncounter = "Prefab/SkillSound/meet_monster_vo";

	public const string VoiceCharSwitch = "Prefab/SkillSound/switch_charactar_vo";

	public const string VoiceCharInSafe = "Prefab/SkillSound/swicth_run_vo";

	public const string VoiceCharHeal = "Prefab/SkillSound/hp_up_vo";

	public const string VoiceStep = "Prefab/SkillSound/footsteps_switch";

	public const float CombatStateLagChange = 0f;

	public const float CombatStateLagChangeSmooth = 0.5f;

	public const float CombatStateLagChangeTime = 3f;

	public const string CutinCamera = "CutinCamera";

	public static Dictionary<int, List<byte>> ValidAuxStatusParams = new Dictionary<int, List<byte>>
	{
		{
			19,
			new List<byte> { 3, 4, 5, 6, 7, 24, 25, 26, 28 }
		},
		{
			20,
			new List<byte> { 3, 4, 5, 6, 7, 24, 25, 26, 28 }
		},
		{
			29,
			new List<byte> { 9 }
		}
	};

	public static Dictionary<CharacterAttribKey, (int, int)> AttrRanges = new Dictionary<CharacterAttribKey, (int, int)>
	{
		{
			CharacterAttribKey.HP,
			(1, int.MaxValue)
		},
		{
			CharacterAttribKey.Attack,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.Defence,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.RP,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.Critical,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.HpBonus,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.AttackBonus,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.DefenceBonus,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.CriticalEffect,
			(10000, int.MaxValue)
		},
		{
			CharacterAttribKey.DamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.NormalSkillDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.HoldSkillDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.TeamSkillDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.OugiSkillDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.SwitchSkillDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.PhysicDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.FireDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.ThunderDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.IceDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.WindDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.SkillDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.ElementMaster,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.ShieldBreak,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.RecoverBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.HealBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.DefenceIgnore,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.PhysicResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.FireResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.ThunderResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.IceResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.WindResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.DamageResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.RpBonus,
			(-10000, 20000)
		},
		{
			CharacterAttribKey.SlpBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.ShieldPoint,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.SlpBase,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.SlpMax,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.BuffFireDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.BuffThunderDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.BuffWindDamageBonus,
			(-10000, int.MaxValue)
		},
		{
			CharacterAttribKey.GoodBuffTimeExtend,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.BadBuffTimeExtend,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.SwitchCD,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.WeakDamageBonus,
			(0, int.MaxValue)
		},
		{
			CharacterAttribKey.FireIgnore,
			(0, 10000)
		},
		{
			CharacterAttribKey.ThunderIgnore,
			(0, 10000)
		},
		{
			CharacterAttribKey.IceIgnore,
			(0, 10000)
		},
		{
			CharacterAttribKey.WindIgnore,
			(0, 10000)
		},
		{
			CharacterAttribKey.BurningResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.ShockingResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.FreezingResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.BlowingResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.FixingResist,
			(-10000, 10000)
		},
		{
			CharacterAttribKey.StaminaBonus,
			(-10000, int.MaxValue)
		}
	};

	public static CharacterAttribKey[] resistTypes = new CharacterAttribKey[5]
	{
		CharacterAttribKey.PhysicResist,
		CharacterAttribKey.FireResist,
		CharacterAttribKey.ThunderResist,
		CharacterAttribKey.IceResist,
		CharacterAttribKey.WindResist
	};

	public static int QPHoldTime => GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_QP_HOLDTIME);

	public static int BuffWeaken => GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_WEAKEN_BUFFID);

	public static int BuffQTEReady => GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_QTEREADY_BUFFID);

	public static int BuffTerminate => GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_TERMINATE_BUFFID);

	public static int ElementShield_CostRatio_Resist => GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ELEMENTSHIELD_COSTRATIO_RESIST);

	public static int ElementShield_CostRatio_Normal => GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ELEMENTSHIELD_COSTRATIO_NORMAL);
}
