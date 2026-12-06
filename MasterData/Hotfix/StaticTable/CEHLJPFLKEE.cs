using System.ComponentModel;

public enum CEHLJPFLKEE
{
	Unknown = 0,
	[Description("持有者阵营回合开始")]
	OwnerRoundStart = 1,
	[Description("持有者阵营回合结束")]
	OwnerRoundEnd = 2,
	[Description("大回合开始")]
	BeforeFirstCampRoundStart = 3,
	[Description("大回合结束")]
	AfterLastCampRoundEnd = 4,
	[Description("任意阵营回合开始时")]
	AnyStageRoundStart = 5,
	[Description("任意阵营回合结束时")]
	AnyStageRoundEnd = 6,
	[Description("战斗开始")]
	BattleStart = 7,
	[Description("buff自己出生或叠加时")]
	BuffSelfBorn = 10,
	[Description("buff自己消亡时")]
	BuffSelfDead = 11,
	[Description("角色移动前")]
	MoveStart = 12,
	[Description("角色移动后")]
	MoveEnd = 13,
	[Description("属性变动时")]
	PropChange = 14,
	[Description("待机后")]
	AfterPlayerStandy = 15,
	[Description("单位出生 角色出生")]
	RoleBorn = 16,
	[Description("单位行动结束 角色行动结束")]
	RoleActionDone = 17,
	[Description("停留时（2类行动结束，仅用于再动）")]
	RoundEndStayState = 18,
	[Description("指定类型或IDbuff出生时")]
	EachBuffBirth = 19,
	[Description("指定类型或IDbuff消亡前")]
	EachBuffDead = 20,
	[Description("技能前(合法目标都触发监听)")]
	AbilityUseBefore = 21,
	[Description("技能后(合法目标都触发监听)")]
	AbilityUseAfter = 22,
	[Description("掩体破坏")]
	CoverDestruction = 23,
	[Description("触发稳态崩溃时")]
	OnRoleSuppress = 24,
	[Description("死亡前（死亡前不能作为真正的死亡）")]
	RoleDeadBefore = 25,
	[Description("死亡后")]
	RoleDeadAfter = 26,
	[Description("伤害后")]
	OnRoleHurt = 27,
	[Description("一次技能后，不判定目标")]
	AbilityUseAfterOnce = 28,
	[Description("单位实体切换")]
	RoleEntityChange = 29,
	[Description("buff被驱散时")]
	BuffDispel = 30,
	[Description("稳态伤害时")]
	OnRoleWillHurt = 31,
	[Description("治疗时")]
	OnRoleHeal = 32,
	[Description("稳态恢复时")]
	OnRoleWillHeal = 33,
	[Description("位移结束时（机械装置）")]
	OnDisplacementEnd = 34,
	[Description("擦伤时判定")]
	OnDodgeHurt = 35,
	[Description("一次技能前，不判定目标")]
	AbilityUseBeforeOnce = 36,
	[Description("进入战斗时")]
	OnEnterBattleState = 37,
	[Description("个人回合结束")]
	OnRoleRoundOver = 38,
	[Description("造成克制时")]
	OnElementRestraint = 39,
	[Description("指定类型或IDbuff消亡后")]
	EachBuffDeadAfter = 40,
	[Description("部件摧毁之前")]
	PartDestructBefore = 41,
	[Description("部件摧毁之后")]
	PartDestructAfter = 42,
	[Description("稳态伤害前")]
	WillHurtBefore = 43,
	[Description("施加位移效果后")]
	OnTranslateApply = 44,
	[Description("位移成功后")]
	OnTranslateSucceed = 45,
	[Description("Buff转移成功后")]
	OnBuffTransmit = 46,
	[Description("伤害前")]
	HurtBefore = 47,
	[Description("寄存停留时(交互物)")]
	RoleStepStayState = 48,
	[Description("武器弱点克制时")]
	OnWeaponElementRestraint = 49,
	[Description("指定buff施加前")]
	BuffAddBefore = 50,
	[Description("传送指定距离后")]
	OnTranslateDistance = 51,
	[Description("造成致命伤害时")]
	OnDeadlyHurt = 52,
	[Description("免疫后")]
	OnRoleHurtImmunity = 53,
	[Description("护盾消亡后")]
	OnShieldDestroy = 54,
	[Description("再动开始后")]
	OnReAction = 55,
	[Description("行动结束前")]
	BeforeRoleRoundOver = 56,
	[Description("停留前前")]
	BeforeRoleStay = 57,
	[Description("行动结束发起前")]
	BeforeRoleRoundOverState = 58,
	[Description("清除法术场后")]
	OnMagicFieldClear = 59,
	[Description("一次技能前，不判定目标")]
	AbilityUseBeforeOnceNew = 60,
	[Description("属性变化时,可计溢出值")]
	PropChangeOverflow = 61,
	[Description("治疗前")]
	HealBefore = 62,
	[Description("伤害后的后")]
	OnAfterRoleHurt = 63,
	[Description("指定Buff被结算时")]
	ProcessSpecifyBuff = 64,
	[Description("位移碰撞时")]
	OnTranslateCollision = 65,
	[Description("单位出生事件后")]
	EntityBornEventAfter = 67,
	[Description("一次完整的buff驱散")]
	CompleteBuffDispel = 68,
	[Description("法术场覆盖后")]
	OnMagicFieldCover = 69,
	[Description("法术场创建后")]
	OnMagicFieldCreated = 70,
	[Description("伤害前之前")]
	HurtBeforeBefore = 71,
	[Description("生命段被消耗")]
	HpSegmentConsumed = 72
}
