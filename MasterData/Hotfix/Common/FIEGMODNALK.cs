using System.ComponentModel;

internal enum FIEGMODNALK
{
	None = 0,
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
	[Description("在战斗开始消息通知后，buff专用")]
	GetStageStart = 7,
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
	OnHurtBefore = 47,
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
	OnRoleHealBefore = 62,
	[Description("伤害后的后")]
	OnAfterRoleHurt = 63,
	[Description("指定Buff被结算时")]
	ProcessSpecifyBuff = 64,
	[Description("当位移撞到某东西")]
	OnMovementCollisionSth = 65,
	[Description("角色出生事件后")]
	EntityBornEventAfter = 67,
	[Description("一次完整的buff驱散")]
	CompleteBuffDispel = 68,
	[Description("法术场覆盖后")]
	OnMagicFieldCover = 69,
	[Description("法术场创建")]
	OnMagicFieldCreated = 70,
	[Description("伤害前之前")]
	OnHurtBeforeBefore = 71,
	[Description("生命段被消耗")]
	HpSegmentConsumed = 72,
	[Description("战斗准备：(点击关卡页签进入关卡、预部署前)时触发")]
	StageStart = 1001,
	[Description("战斗开始：(预部署完成后正式开战)时触发")]
	StageInto = 1002,
	[Description("战斗开始前，会先告诉其他系统去转储一些pb的数据")]
	StageStartFront = 1003,
	[Description("只发一次的单位血量小于0")]
	ObjectHpLessThanZeroOnce = 1004,
	[Description("每次单位血量小于0")]
	ObjectHpLessThanZero = 1005,
	[Description("装载技能")]
	InstalllAbilities = 1006,
	[Description("施法失败")]
	AbilityCastFailed = 1007,
	[Description("标准施法事件-施法准备,还没有真实结算效果")]
	AbilityCastPreparing = 1008,
	[Description("标准施法事件-施法前,还没有真实结算效果")]
	AbilityCastBefore = 1009,
	[Description("标准施法事件-施法,真实结算效果")]
	AbilityCasting = 1010,
	[Description("标准施法事件-施法后,数值均已经同步")]
	AbilityCastAfter = 1011,
	[Description("敌方出生")]
	EnemyBorn = 1012,
	[Description("位置发生变化前")]
	TranslatBefore = 1013,
	[Description("位置发生变化")]
	Translated = 1014,
	[Description("位置发生变化后")]
	TranslatedAfter = 1015,
	[Description("阵营变化")]
	CampChange = 1016,
	[Description("血量变化")]
	HpChanged = 1017,
	[Description("意志值变化")]
	WillChanged = 1018,
	[Description("进入警戒")]
	IntoAlert = 1019,
	[Description("离开警戒")]
	LeaveAlert = 1020,
	[Description("逻辑处理上移动准备阶段")]
	ProcessMoveBegin = 1021,
	[Description("逻辑处理上移动开始")]
	ProcessMove = 1022,
	[Description("逻辑处理上移动结束")]
	ProcessMoveFinished = 1023,
	[Description("角色移动处理")]
	MoveExecute = 1024,
	[Description("单位自杀")]
	Sys_ObjectSuicide = 1025,
	[Description("单位孵化死亡")]
	Sys_Incubated = 1026,
	[Description("强制单位死亡")]
	Sys_ForceObjectDead = 1027,
	[Description("单位坠入深渊死亡")]
	Sys_DropAbyssDead = 1028,
	[Description("单位确认死亡")]
	Sys_ObjectEnsureDead = 1029,
	[Description("机械单位触发-全类型")]
	MachineTrigger = 1030,
	[Description("机械单位触发-传送带")]
	MachineTrigger_ConveyerBelt = 1031,
	[Description("机械单位触发-垂直梯")]
	MachineTrigger_VerticalLift = 1032,
	[Description("机械单位触发-推拉杆")]
	MachineTrigger_PushRod = 1033,
	[Description("机械单位触发-可变传送带")]
	MachineTrigger_VariableCoveyerBelt = 1034,
	[Description("机械单位触发-巨型脆弱结构")]
	MachineTrigger_FragileCover = 1035,
	[Description("机械单位触发-可变传送带改变")]
	MachineTrigger_VariableCoveyerBeltChange = 1036,
	[Description("机械单位触发-巨型脆弱结构-技能")]
	MachineTrigger_FragileCoverbySkill = 1037,
	[Description("大阵营回合开始")]
	BiggestCampStart = 1038,
	[Description("大阵营回合结束")]
	BiggestCampEnd = 1039,
	[Description("阵营回合结束前")]
	BeforeCampEnd = 1040,
	[Description("每个阵营的单位获得回合之前，阵营获得回合之初")]
	CampRoundStart_Early = 1041,
	[Description("正当回合开始")]
	CampRoundStart_ATST = 1042,
	[Description("角色获得回合前，回合开始")]
	CampRoundStart_Before_ObjectGetRound = 1043,
	[Description("角色获得回合，回合开始")]
	CampRoundStart_ObjectGetRound = 1044,
	[Description("正当结束回合")]
	CampRoundEnd_Early = 1045,
	[Description("正当结束回合")]
	CampRoundEnd_ATST = 1046,
	[Description("角色行动结束-行动结束的command执行")]
	SingleObjectRoundOver = 1047,
	[Description("角色行动结束-行动结束的command执行之后")]
	PostSingleObjectRoundOver = 1048,
	[Description("角色行动结束-停留")]
	SingleObjectRoundOverStay = 1049,
	[Description("角色行动结束-彻底行动结束，是行动的最终结束")]
	SingleObjectCompleteRoundOver = 1050,
	[Description("与交互物交互")]
	AttachInteractiveObject = 1051,
	[Description("单位格子发生变化")]
	ObjectGridTranslated = 1052,
	[Description("停留时清除AP消耗")]
	StayApGetExtraAction = 1053,
	[Description("停留时再动")]
	StayGetExtraAction = 1054,
	[Description("单位撤离")]
	ObjectWithdraw = 1055,
	[Description("单位阵营改变")]
	ObjectChangeStageSide = 1056,
	[Description("回合结束暗区更新")]
	CampRoundEndUpdateDzUSystem = 1057,
	[Description("多部位进入压制")]
	OnMultiPartIntoSuppress = 1058,
	[Description("玩家下发了一个操作行为")]
	PlayerOperationAction = 1059,
	[Description("主部位破坏")]
	Sys_MultiPartDestroy = 1060,
	[Description("子部位破坏")]
	Sys_BodyPartDestroy = 1061,
	[Description("预算开始")]
	Sys_Estimate_Start = 1062,
	[Description("预算结束")]
	Sys_Estimate_End = 1063,
	[Description("手动推送，死亡前（死亡前不能作为真正的死亡），负责转发")]
	ManualRoleDeadBefore = 1064,
	[Description("单位格子发生变化在位置更新后")]
	ObjectGridTranslatedAfterGridOccupy = 1065,
	[Description("增加天气效果")]
	AfterAddWeather = 1066,
	[Description("移除天气效果")]
	AfterRemoveWeather = 1067,
	[Description("Buff改变")]
	BuffChangedMsg = 1100,
	[Description("添加Buff")]
	AddBuff = 1101,
	[Description("移除Buff")]
	DestroyBuff = 1102,
	[Description("替换Buff")]
	ReplaceBuff = 1104,
	[Description("Buff Dispel(Buff扩散)")]
	HandleBuffDispel = 1105,
	AllCampPhaseChangeMsg = 1300,
	AnyStageSidePhaseChangeMsg = 1301,
	StageSideChangedMsg = 1302,
	UnitRoundOverMsg = 1303,
	TerrainChangeMsg = 1304,
	MagicFieldMsg = 1305,
	BattleStartPhaseMsg = 1306,
	UnitDeadMsg = 1307,
	UnitGridChangedMsg = 1308,
	MutantCoverMoveEndMsg = 1309,
	UnitBornMsg = 1310,
	PropertyChangedMsg = 1311,
	CoverDeadMsg = 1312,
	EntityBackTrace = 1313,
	EndLessTowerSpawnFail = 1314,
	OnGetMainFieldAnyStageRoundStart = 1315,
	[Description("创建玩家单位")]
	Sc_Msg_PlayerBorn = 2000,
	[Description("创建敌方单位")]
	Sc_Msg_EnemyBorn = 2001,
	[Description("创建召唤物")]
	Sc_Msg_SummonObjectBorn = 2002,
	[Description("创建镜像")]
	Sc_Msg_MirageCreate = 2003,
	[Description("创建法术场")]
	Sc_Msg_MagicFieldCreate = 2004,
	[Description("创建机械装置")]
	Sc_Msg_MachineCreate = 2005,
	[Description("创建交互物")]
	Sc_Msg_InteractionCreate = 2006,
	[Description("创建区域")]
	Sc_Msg_AreaCreate = 2007,
	[Description("创建掩体")]
	Sc_Msg_DynamicCoverCreate = 2008,
	[Description("创建多部件")]
	Sc_Msg_MultiPartCreate = 2009,
	[Description("创建支援单位")]
	Sc_Msg_SupportUnitCreate = 2010,
	[Description("移动")]
	Sc_Msg_ObjectMove = 2011,
	[Description("日志开始")]
	Log_Msg_Start = 3000,
	[Description("技能日志开始")]
	Log_Msg_Ability_Start = 3100,
	[Description("使用技能-直接使用")]
	Log_Msg_AbilityCast_Manual = 3101,
	[Description("使用技能")]
	Log_Msg_AbilityCast_ByBuff = 3102,
	[Description("技能效果")]
	Log_Msg_Ability_Effects = 3103,
	[Description("Buff效果")]
	Log_Msg_Buff_Effects = 3104,
	[Description("使用技能失败")]
	Log_Msg_AbilityCast_Failed = 3105,
	[Description("condition失败")]
	Log_Msg_Condition_Failed = 3106,
	[Description("技能消耗与冷却")]
	Log_Msg_AbilityCast_Cost = 3107,
	[Description("添加Buff")]
	Log_Msg_Buff_Add = 3200,
	[Description("Buff消亡")]
	Log_Msg_Buff_Destroy = 3201,
	[Description("Buff OnGoing效果")]
	Log_Msg_Buff_Ongoing = 3202,
	[Description("Buff LifeTime变化")]
	Log_Msg_Buff_LifeTime_Or_Tier_Changed = 3203,
	[Description("Buff 释放result 成功")]
	Log_Msg_Buff_Cast_Result_Success = 3204,
	[Description("Buff 释放result 失败")]
	Log_Msg_Buff_Cast_Result_Failed = 3205,
	[Description("Buff 释放技能 成功")]
	Log_Msg_Buff_Cast_Skill_Success = 3206,
	[Description("Buff 释放技能 失败")]
	Log_Msg_Buff_Cast_Skill_Failed = 3207,
	[Description("Buff Trigger判定成功")]
	Log_Msg_Buff_Trigger_Success = 3208,
	[Description("Buff Trigger判定失败")]
	Log_Msg_Buff_Trigger_Fail = 3209,
	[Description("Buff 发生护盾吸收时")]
	Log_Msg_Buff_Absorb_Shield = 3210,
	[Description("Buff 添加失败原因")]
	Log_Msg_Add_Buff_Failed_Reason = 3211,
	[Description("Buff 单个result")]
	Log_Msg_BuffResult_Single = 3212,
	[Description("Buff Trigger最终未通过")]
	Log_Msg_Buff_Trigger_Out = 3213,
	[Description("Buff 伤害Result")]
	Log_Msg_Buff_Result_Hurt = 3250,
	[Description("创建触发器")]
	Log_Msg_Create_Trigger = 3300,
	[Description("触发器暂停")]
	Log_Msg_Trigger_Pause = 3301,
	[Description("触发器恢复")]
	Log_Msg_Trigger_Resume = 3302,
	[Description("成功的事件")]
	Log_Msg_Trigger_Success = 3303,
	[Description("失败的事件")]
	Log_Msg_Trigger_Failed = 3304,
	[Description("日志结束标记")]
	Log_Finish = 3500,
	[Description("子战场-阵营开始")]
	M2S_CampStart = 4000,
	[Description("子战场-单位死亡")]
	M2S_ObjectDead = 4100
}
