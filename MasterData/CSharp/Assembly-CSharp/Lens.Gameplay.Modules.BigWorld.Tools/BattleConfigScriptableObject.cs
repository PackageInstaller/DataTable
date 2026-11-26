using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools;

[Serializable]
public class BattleConfigScriptableObject : ScriptableObject
{
	[Serializable]
	public struct BurstEffects
	{
		public List<BurstEffect> burstEffects;
	}

	[Serializable]
	public struct BurstEffect
	{
		public int id;

		public float burstDuration;

		public float burstFrePow;

		public float burstHardness;

		[ColorUsage(true, true)]
		public Color burstFreColor;
	}

	[Foldout("AI", false)]
	[Rename("宠物受到攻击记录保存时长")]
	[Tooltip("单位：秒")]
	public float petAISelfTakenDamagedRecordDuration = 10f;

	[Foldout("AI", false)]
	[Rename("宠物保存玩家伤害记录时长")]
	[Tooltip("单位：秒")]
	public float petAIRecordHeroDamagedEntityDuration = 10f;

	[Foldout("AI", false)]
	[Rename("默认进攻token上限")]
	public int aiDefaultMaximumAttackToken = 7;

	[Foldout("AI", false)]
	[Rename("进攻Token刷新间隔")]
	public float aiAttackTokenRefreshInterval = 1f;

	[Foldout("AI", false)]
	[Rename("默认近战token上限")]
	public int aiDefaultMaximumMeleeSkillToken = 7;

	[Foldout("AI", false)]
	[Rename("开始战斗默认近战token初始值")]
	public int aiStartBattleDefaultMeleeSkillToken = -1;

	[Foldout("AI", false)]
	[Rename("默认非近战token上限")]
	public int aiDefaultMaximumNonMeleeSkillToken = 10;

	[Foldout("AI", false)]
	[Rename("开始战斗默认非近战token初始值")]
	public int aiStartBattleDefaultNonMeleeSkillToken = -1;

	[Foldout("AI", false)]
	[Rename("默认总token上限")]
	public int aiDefaultMaximumTotalSkillToken = 10;

	[Foldout("AI", false)]
	[Rename("默认Boss类token上限")]
	public int aiDefaultMaximumBossSkillToken = 10;

	[Foldout("AI", false)]
	[Rename("开始战斗默认Boss类token初始值")]
	public int aiStartBattleDefaultBossSkillToken = -1;

	[Foldout("AI", false)]
	[Rename("反击值增长持续时间(毫秒)")]
	public int aiCAValueIncDuration = 5;

	[Foldout("AI", false)]
	[Rename("反击值维持持续时间(毫秒)")]
	public int aiCAValueKeepDuration = 2;

	[Foldout("AI", false)]
	[Rename("反击值减少速度(每秒)")]
	public float aiCAValueDecSpeed = 10f;

	[Foldout("AI", false)]
	[Rename("反击阈值浮动百分比")]
	public int aiCARandomRange = 30;

	[Foldout("AI", false)]
	[Rename("技能Token全局回复速度(秒/点)")]
	public float aiSkillTokenRecoverSpeed = 10f;

	[Foldout("AI", false)]
	[Rename("Boss类Token全局回复速度(秒/点)")]
	public float aiBossSkillTokenRecoverSpeed = 10f;

	[Foldout("AI", false)]
	[Rename("Boss类Token全局回复比例")]
	public float aiBossSkillTokenRecoverPercent;

	[Foldout("AI", false)]
	[Rename("玩家威胁值初始值")]
	public int playerEntityThreat = 50;

	[Foldout("AI", false)]
	[Rename("攻击威胁值添加值(权重A)")]
	public float entityAttackThreatA = 1f;

	[Foldout("AI", false)]
	[Rename("攻击威胁值添加值(权重B)")]
	public float entityAttackThreatB;

	[Foldout("AI", false)]
	[Rename("攻击威胁值添加值(权重C)")]
	public float entityAttackThreatC = 300f;

	[Foldout("AI", false)]
	[Rename("威胁值减少值(权重Z)")]
	public float entityRecycleThreatZ = 20f;

	[Foldout("AI", false)]
	[Rename("敌人攻击威胁值保持时间")]
	public int aiEnemyThreatRecycleTime = 3;

	[Foldout("AI", false)]
	[Rename("WalkRun切换系数")]
	public float walkRunSpeedChangeRate = 0.2f;

	[Foldout("AI", false)]
	[Rename("WalkRun缓冲系数")]
	public float walkRunSpeedBufferRate;

	[Foldout("击飞倒地", false)]
	[Rename("倒地时长(秒)")]
	public float downTime = 2f;

	[Foldout("击飞倒地", false)]
	[Rename("起身不可控制时长(秒)")]
	public float standUpTime = 1f;

	[Foldout("击飞倒地", false)]
	[Rename("起身时不可闪避时长(秒)")]
	public float standUpDisableDodgeTime = 1f;

	[Foldout("击飞倒地", false)]
	[Rename("击飞能达到的最高值")]
	public float maxKnockUpHeight = 1.5f;

	[Foldout("击飞倒地", false)]
	[Rename("击飞动画起始时间比例(0-1)")]
	public float knockUpNormalizedTime = 0.1f;

	[Foldout("击飞倒地", false)]
	[Header("受击水平位移随机值")]
	public List<float> hitDistanceRandomRatio = new List<float>();

	[Foldout("击飞倒地", false)]
	[Header("受击竖直位移随机值")]
	public List<float> hitHeightRandomRatio = new List<float>();

	[Foldout("重伤救助", false)]
	[Rename("自动回复速率（百分比/秒）")]
	public float autoRescueSpeed = 5f;

	[Foldout("重伤救助", false)]
	[Rename("自己救助速率（点击）")]
	public float selfRescueSpeed = 2f;

	[Foldout("重伤救助", false)]
	[Rename("自己救助点击CD（秒）")]
	public float selfRescueCd = 0.5f;

	[Foldout("重伤救助", false)]
	[Rename("救助交互距离")]
	public float rescueInteractDistance = 5f;

	[Foldout("重伤救助", false)]
	[Rename("救助交互角度(正面扇形角度)")]
	public float rescueInteractAngle = 120f;

	[Foldout("重伤救助", false)]
	[Rename("他人救助速率（百分比/秒）")]
	public float otherRescueSpeed = 5f;

	[Foldout("局部卡帧", false)]
	[Rename("链权重曲线(默认)")]
	public AnimationCurve localStaggerChainWeightCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f));

	[Foldout("局部卡帧", false)]
	[Rename("时间权重曲线(默认)")]
	public AnimationCurve localStaggerWeightCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f));

	[Foldout("英雄切换", false)]
	[Rename("切换能量上限")]
	public int maximumSwitchEnergy = 10;

	[Foldout("英雄切换", false)]
	[Rename("默认切换能量")]
	public int defaultSwitchEnergy = 3;

	[Foldout("英雄切换", false)]
	[Rename("切换能量恢复速度(秒/个)")]
	public float switchEnergyRecoverTime = 10f;

	[Foldout("英雄切换", false)]
	[Rename("切换离场单位偏移")]
	public Vector3 heroExitSwitchOffset = new Vector3(0f, 0f, 0f);

	[Foldout("英雄切换", false)]
	[Rename("切换入场单位偏移(无入场技时)")]
	public Vector3 heroSwitchOffset = new Vector3(0f, 0f, 0f);

	[Foldout("英雄切换", false)]
	[Rename("切换后无目标时冲刺方向")]
	public Vector3 heroSwitchDirection = new Vector3(0f, 0f, 0f);

	[Foldout("英雄切换", false)]
	[Rename("回复能量时给其他英雄的百分比")]
	public float shareEnergyPercent = 0.5f;

	[Foldout("英雄切换", false)]
	[Rename("英雄宠物回复能量时给其他宠物的百分比")]
	public float petShareEnergyPercent = 0.5f;

	[Foldout("英雄切换", false)]
	[Rename("战斗状态持续时间")]
	public float battleStateDuration = 0.5f;

	[Foldout("英雄切换", false)]
	[Rename("入场冲刺时长(秒)")]
	public float enterDashDuration = 0.5f;

	[Foldout("英雄切换", false)]
	[Rename("离场退出冲刺时长(秒)")]
	public float exitDashDuration = 0.5f;

	[Foldout("英雄切换", false)]
	[Rename("极限切人成功注入元素")]
	public int switchWitchTimeInjectElement;

	[Foldout("英雄切换", false)]
	[Rename("极限切人成功时间减缓时长(秒)")]
	public float switchWitchTimeDuration;

	[Foldout("英雄切换", false)]
	[Rename("极限切人成功时间减缓曲线")]
	public AnimationCurve switchCurveTimeScale = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("英雄切换", false)]
	[Rename("极限切人成功特效")]
	public GameObject switchWitchTimeFx;

	[Foldout("英雄切换", false)]
	[Rename("切换状态时间(毫秒)")]
	public int switchStateTime;

	[Foldout("英雄切换", false)]
	[Rename("切换镜头")]
	public GameObject switchCamera;

	[Foldout("英雄切换", false)]
	[Rename("切换镜头持续时间(毫秒)")]
	public int switchCameraRemainTime;

	[Foldout("英雄切换", false)]
	[Rename("切换镜头淡入时间(毫秒)")]
	public int switchCameraFadeInTime;

	[Foldout("英雄切换", false)]
	[Rename("切换镜头淡入曲线")]
	public AnimationCurve switchCameraFadeInCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("英雄切换", false)]
	[Rename("切换镜头淡出时间(毫秒)")]
	public int switchCameraFadeOutTime;

	[Foldout("英雄切换", false)]
	[Rename("切换镜头淡出曲线")]
	public AnimationCurve switchCameraFadeOutCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("英雄切换", false)]
	[Rename("切换镜头视距")]
	public float switchCameraDistance = 1f;

	[Foldout("英雄切换", false)]
	[Rename("切换镜头俯仰角")]
	public float switchCameraHeightAngle = 1f;

	[Foldout("英雄切换", false)]
	[Rename("切换镜头FOV")]
	public float switchCameraFOV = 1f;

	[Foldout("英雄切换", false)]
	[Rename("切人缓速时间（毫秒）")]
	public float switchTimescaleRemain = 1f;

	[Foldout("英雄切换", false)]
	[Rename("切人缓速曲线")]
	public AnimationCurve switchTimescaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("英雄切换", false)]
	[Rename("切人特效")]
	public string switchEffectName;

	[Foldout("英雄切换", false)]
	[Rename("切人特效持续时间(毫秒)")]
	public float switchEffectRemainTime;

	[Foldout("英雄切换", false)]
	[Rename("切人离场特效")]
	public string switchExitEffectName;

	[Foldout("英雄切换", false)]
	[Rename("切人离场特效持续时间(毫秒)")]
	public float switchExitEffectRemainTime;

	[Foldout("英雄切换", false)]
	[Rename("入场技切人特效")]
	public string enterSKillSwitchEffectName;

	[Foldout("英雄切换", false)]
	[Rename("入场技切人特效持续时间(毫秒)")]
	public float enterSkillSwitchEffectRemainTime;

	[Foldout("英雄切换", false)]
	[Rename("切人入场偏移角度")]
	public List<float> switchEnterAngles;

	[Foldout("跳字", false)]
	[Rename("友方单位跳字是否显示属性颜色")]
	public bool friendDamageTextShowColor = true;

	[Foldout("跳字", false)]
	[Rename("连击计时")]
	public float comboTime = 3f;

	[Foldout("跳字", false)]
	[Rename("连击中断保留时间")]
	public float comboHoldTime = 3f;

	[Foldout("跳字", false)]
	[Rename("失控消耗跳字单个怪物内置CD")]
	public float reverberationConsumeTextCd = 1.2f;

	[Foldout("跳字", false)]
	[Rename("Buff跳字内置CD")]
	public float buffTipsCd = 1.2f;

	[Foldout("跳字", false)]
	[Rename("消耗调谐层数时倍率上升值")]
	public float battleInfoDamageTextNum = 0.05f;

	[Foldout("音效", false)]
	[Rename("场下实体播放语音位置偏移")]
	public float OffFieldAudioOffset;

	[Foldout("音效", false)]
	[Rename("属性克制音效播放CD(毫秒)")]
	public float restraintVantageSfxCd = 100f;

	[Foldout("玩家操作", false)]
	[Rename("受击后不可操作时长(秒)")]
	public float hitProtectedFrame;

	[Foldout("玩家操作", false)]
	[Rename("受击后不可闪避时长(秒)")]
	public float hitEvadeProtectedFrame;

	[Foldout("玩家操作", false)]
	[Rename("大受击后不可操作时长(秒)")]
	public float heavyHitProtectedFrame;

	[Foldout("玩家操作", false)]
	[Rename("大受击后不可闪避时长(秒)")]
	public float heavyHitEvadeProtectedFrame;

	[Foldout("玩家操作", false)]
	[Rename("预输入时间(毫秒)")]
	public int preInputTime;

	[Foldout("玩家操作", false)]
	[Rename("连击移动保护(毫秒)")]
	public int continuousAttackProtectTime;

	[Foldout("玩家操作", false)]
	[Rename("长按技能检查时间(毫秒)")]
	public int longPressSkillCheckTime;

	[Foldout("玩家操作", false)]
	[Rename("极限闪避判断的帧数")]
	public int witchTimeFrame;

	[Foldout("玩家操作", false)]
	[Rename("完美闪避触发间隔（毫秒）")]
	public float witchTimeGap = 1000f;

	[Foldout("玩家操作", false)]
	[Rename("极限闪避成功注入元素")]
	public int witchTimeInjectElement;

	[Foldout("玩家操作", false)]
	[Rename("极限闪避成功时间减缓时长(秒)")]
	public float witchTimeDuration;

	[Foldout("玩家操作", false)]
	[Rename("极限闪避成功时间减缓曲线")]
	public AnimationCurve curveTimeScale = AnimationCurve.Linear(0f, 0.1f, 1f, 1f);

	[Foldout("玩家操作", false)]
	[Rename("极限闪避成功特效")]
	public GameObject witchTimeFx;

	[Foldout("玩家操作", false)]
	[Rename("极限闪A成功特效")]
	public GameObject evadeAttackFx;

	[Foldout("玩家操作", false)]
	[Rename("极限闪A延长时间")]
	public float witchTimeAttackExtendTime;

	[Foldout("玩家操作", false)]
	[Rename("极限闪A成功回复的能量点数值")]
	public float switchTimeAttackRevertSp = 5f;

	[Foldout("玩家操作", false)]
	[Rename("坐骑触发自动移动时间")]
	public float mountAutoMoveTime = 3f;

	[Foldout("移动星结", false)]
	[Rename("卡牌跟随插值速度系数")]
	public float kiboCatchCardFollowSpeed = 5f;

	[Foldout("移动星结", false)]
	[Rename("卡牌跟随坐骑插值速度系数")]
	public float kiboRideCatchCardFollowSpeed = 5f;

	[Foldout("地面坐骑", false)]
	[Rename("在空中长按跳跃该时间后切换飞行坐骑[毫秒]")]
	public int LongPressInTheAirTriggerTimer = 500;

	[Foldout("地面坐骑", false)]
	[Rename("冲刺转跳跃的横向速度倍率")]
	public float SprintJumpSpeedScale = 2.5f;

	[Foldout("地面坐骑", false)]
	[Rename("冲刺转跳跃的上升速度倍率")]
	public float SprintJumpSpeedYScale = 1.5f;

	[Foldout("地面坐骑", false)]
	[Rename("落地继承速度")]
	public bool OpenFallInheritSpeed = true;

	[Foldout("地面坐骑", false)]
	[Rename("落地继承速度的衰减下限速度")]
	public float FallInheritSpeedDecreaseSpeed = 8f;

	[Foldout("地面坐骑", false)]
	[Rename("落地继承速度的衰减倍率")]
	public float FallInheritSpeedDecreaseSpeedRatio = 0.7f;

	[Foldout("地面坐骑", false)]
	[Rename("骑乘动画Offset")]
	public float RideOnAnimationOffset;

	[Foldout("地面坐骑", false)]
	[Rename("骑乘动画过渡时间")]
	public float RideOnAnimationTransitionTime = 0.1f;

	[Foldout("地面坐骑", false)]
	[Rename("坐骑出现特效速度系数")]
	public float RideOnEffectSpeedFactor = 0.5f;

	[Foldout("空中坐骑", false)]
	[Rename("移动死区向上角度")]
	[Tooltip("单位：度")]
	public float AirMountMoveDeadZoneUpAngle;

	[Foldout("空中坐骑", false)]
	[Rename("移动死区向下角度")]
	[Tooltip("单位：度")]
	public float AirMountMoveDeadZoneDownAngle = 30f;

	[Foldout("抓宠", false)]
	[Rename("抓捕用子弹ID")]
	public int catchBulletId;

	[Foldout("抓宠", false)]
	[Rename("抓捕弹回子弹ID")]
	public int catchBackBulletId;

	[Foldout("抓宠", false)]
	[Rename("可抓捕提示特效")]
	public GameObject catchEffect;

	[Foldout("抓宠", false)]
	[Rename("可抓捕提示特效时长(毫秒)")]
	public int catchEffectDuration;

	[Foldout("抓宠", false)]
	[Rename("默认选中第一只角度(角度数)")]
	public float defaultSelectAngle = 60f;

	[Foldout("抓宠", false)]
	[Rename("可抓捕最大范围")]
	public float maxCatchDistance = 20f;

	[Foldout("抓宠", false)]
	[Rename("表演timeline路径")]
	public GameObject catchTimeline;

	[Foldout("抓宠", false)]
	[Rename("无可抓奇波表演timeline路径")]
	public GameObject catchTimelineSimple;

	[Foldout("抓宠", false)]
	[Rename("抓宠CD(万分比)")]
	public int catchCD;

	[Foldout("抓宠", false)]
	[Rename("红色区间")]
	public int catchRedColor;

	[Foldout("抓宠", false)]
	[Rename("黄色区间")]
	public int catchYellowColor;

	[Foldout("抓宠", false)]
	[Rename("绿色区间")]
	public int catchGreenColor;

	[Foldout("抓宠", false)]
	[Rename("抓宠动画Id")]
	public string catchAniId;

	[Foldout("抓宠", false)]
	[Rename("抓宠开始动画名")]
	public string catchStartAniName;

	[Foldout("抓宠", false)]
	[Rename("抓宠循环动画名")]
	public string catchLoopAniName;

	[Foldout("抓宠", false)]
	[Rename("抓宠结束动画名")]
	public string catchEndAniName;

	[Foldout("抓宠", false)]
	[Rename("女主id")]
	public int female_hero_id = 199001;

	[Foldout("抓宠", false)]
	[Rename("男主id")]
	public int male_hero_id = 199002;

	[Foldout("抓宠", false)]
	[Rename("主角女主模型名")]
	public string female_prefab_path = "Character/Prefab/Player/pre_human_biggirl_playgirl.prefab";

	[Foldout("抓宠", false)]
	[Rename("主角男主模型名")]
	public string male_prefab_path = "Character/Prefab/Player/pre_human_boy_player.prefab";

	[Foldout("抓宠", false)]
	[Rename("奇波捕获动效表现(小)提升的进度数值区间")]
	public int[] catchSmallValues;

	[Foldout("抓宠", false)]
	[Rename("奇波捕获动效表现(中)提升的进度数值区间")]
	public int[] catchMiddleValues;

	[Foldout("抓宠", false)]
	[Rename("奇波捕获动效表现(大)提升的进度数值区间")]
	public int[] catchBigeValues;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头prefab资源路径")]
	public string catchCameraPrefabPath;

	[Foldout("抓宠", false)]
	[Rename("战斗镜头切换到抓捕镜头过渡时间(毫秒)")]
	public float catchBattleToCatchCameraDuration;

	[Foldout("抓宠", false)]
	[Rename("进入抓捕镜头的镜头FOV")]
	public float catchCameraFov;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头的肩膀偏移")]
	public Vector3 catchCameraShoulderOffset;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头的手臂长度")]
	public float catchCameraArmLength;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头和follow的距离")]
	public float catchCameraDistance;

	[Foldout("抓宠", false)]
	[Rename("选择镜头的旋转角速度(度/s)")]
	public float catchCameraRotAngleVelocity;

	[Foldout("抓宠", false)]
	[Rename("选择镜头的过渡曲线")]
	public AnimationCurve catchCameraSelectChangeCurve;

	[Foldout("抓宠", false)]
	[Rename("标准体型的特写距离")]
	public float catchStandardSizeFocusDis;

	[Foldout("抓宠", false)]
	[Rename("标准体型的前进镜头距离")]
	public float catchStandardSizeForwardDis;

	[Foldout("抓宠", false)]
	[Rename("标准体型的后退镜头距离")]
	public float catchStandardSizeBackDis;

	[Foldout("抓宠", false)]
	[Rename("标准体型的最后一段镜头前进距离")]
	public float catchStandardSizeLastForwardDis;

	[Foldout("抓宠", false)]
	[Rename("特写镜头推进持续时间(毫秒)")]
	public float catchFocusOnCameraDuration;

	[Foldout("抓宠", false)]
	[Rename("特写镜头曲线")]
	public AnimationCurve catchFocusOnCameraCurve;

	[Foldout("抓宠", false)]
	[Rename("特写镜头摆正曲线")]
	public AnimationCurve catchFocusOnHorizonCameraCurve;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头竖直方向上的旋转偏移量(米)")]
	public float catchCameraVerticalOffset = 1f;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头向前推进时间(毫秒)")]
	public float catchCameraForwardDuration;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头向前推进曲线")]
	public AnimationCurve catchCameraForwardCurve;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头向后推进时间(毫秒)")]
	public float catchCameraBackDuration;

	[Foldout("抓宠", false)]
	[Rename("抓捕镜头向后推进曲线")]
	public AnimationCurve catchCameraBackCurve;

	[Foldout("抓宠", false)]
	[Rename("抓捕最后一段镜头向前推进时间(毫秒)")]
	public float catchCameraLastForwardDuration;

	[Foldout("抓宠", false)]
	[Rename("抓捕最后一段镜头向前推进曲线")]
	public AnimationCurve catchCameraLastForwardCurve;

	[Foldout("抓宠", false)]
	[Rename("抓捕结束镜头回到战斗垂直弧度")]
	public float catchCatchToBattleCameraV;

	[Foldout("抓宠", false)]
	[Rename("抓捕结束镜头回到战斗过渡时长(毫秒)")]
	public float catchCatchToBattleCameraDuration;

	[Foldout("抓宠", false)]
	[Rename("镜头推进虚化时长(毫秒)")]
	public float catchCatchCameraFadeDuration;

	[Foldout("抓宠", false)]
	[Rename("体型比例(万分比,填0走配置表,非0走此参数,紧用作策划调试比例用)")]
	public float catchPetCatchDebugSize;

	[Foldout("宠物", false)]
	[Rename("跟随偏移")]
	public Vector3 petFollowOffset;

	[Foldout("宠物", false)]
	[Rename("入场偏移")]
	public Vector3 petEnterOffset;

	[Foldout("宠物", false)]
	[Rename("离场持续时间")]
	public float petExitDuration;

	[Foldout("宠物", false)]
	[Rename("宠物大招释放开始点")]
	public Vector3 petUltimateCastPoint;

	[Foldout("宠物", false)]
	[Rename("宠物大招释放备选点")]
	public Vector3 petUltimateCastBackupPoint;

	[Foldout("宠物", false)]
	[Rename("宠物大招释放是否贴地")]
	public bool isGrounded = true;

	[Foldout("宠物", false)]
	[Rename("宠物大招时间减缓时长(秒)")]
	public float petUltimateTimeSlowDuration;

	[Foldout("宠物", false)]
	[Rename("宠物大招时间减缓曲线")]
	public AnimationCurve petUltimateTimeSlowCurve;

	[Foldout("宠物", false)]
	[Rename("宠物大招屏蔽玩家所有操作时长")]
	public float petUltimateIgnoreOperateDuration;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头碰撞检测半径")]
	public float petUltimateCehekcRadius;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头运动至目标点时长")]
	public float petUltimateCommonCemeraDuration;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头在目标点静止时长")]
	public float petUltimateCommonCemeraStayTime;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头回归过程时长")]
	public float petUltimateCommonCemeraResumeTime;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头水平方向旋转(度)")]
	public float petUltimateCommonCemeraHRotation;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头水平方向旋转曲线")]
	public AnimationCurve petUltimateCommonCemeraHRotationCurve;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头垂直方向旋转(度)")]
	public float petUltimateCommonCemeraVRotation;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头垂直方向旋转曲线")]
	public AnimationCurve petUltimateCommonCemeraVRotationCurve;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头与目标点距离")]
	public float petUltimateCommonCemeraDis;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头与目标点距离曲线")]
	public AnimationCurve petUltimateCommonCemeraDisCurve;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头注视点偏移量")]
	public Vector3 petUltimateCommonCemeraOffset;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头注视点偏移量曲线")]
	public AnimationCurve petUltimateCommonCemeraOffsetCurve;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜头FOV参数变化")]
	public float petUltimateCommonCemeraFov;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜垂与目标点距离曲线")]
	public AnimationCurve petUltimateCommonCemeraFovCurve;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜回归水平角")]
	public float petUltimateCommonCemeraPOVX;

	[Foldout("宠物", false)]
	[Rename("宠物大招通用运动镜回归俯仰角")]
	public float petUltimateCommonCemeraPOVY;

	[Foldout("宠物", false)]
	[Rename("宠物切换退场溶解时长")]
	public float petSwitchExitDissolveTime;

	[Foldout("宠物", false)]
	[Rename("宠物切换入场特效名(非战斗)")]
	public string petSwitchEnterEffectName;

	[Foldout("宠物", false)]
	[Rename("宠物切换入场特效名(战斗)")]
	public string petSwitchEnterEffectNameInBattle;

	[Foldout("宠物", false)]
	[Rename("宠物大招闪现特效名")]
	public string petUltimateFlashEffectName;

	[Foldout("宠物", false)]
	[Rename("闪现特效持续时间")]
	public float petFlashEffectDuration;

	[Foldout("宠物", false)]
	[Rename("宠物主人血量响应百分比")]
	public int petReponseSkillHpPer;

	[Foldout("宠物", false)]
	[Rename("宠物放出收起CD时间")]
	public float petHideShowCdTime;

	[Foldout("宠物", false)]
	[Rename("宠物收起特效名(z按钮)")]
	public string petHideShowHideEffectName;

	[Foldout("宠物", false)]
	public List<PetFollowOffset> petFollowOffsetCfg;

	[Foldout("镜头", false)]
	[Rename("战斗镜头最近距离")]
	public float battleCameraMiniDistance = 1f;

	[Foldout("镜头", false)]
	[Rename("战斗镜头最远距离")]
	public float battleCameraMaxDistance = 80f;

	[Foldout("镜头", false)]
	[Rename("战斗默认FOV")]
	public float battleFOV = 70f;

	[Foldout("镜头", false)]
	[Rename("战斗默认Distance")]
	public float battleDis = 3.5f;

	[Foldout("镜头", false)]
	[Rename("大世界最大Distance")]
	public float worldCameraMaxDistance = 3.5f;

	[Foldout("镜头", false)]
	[Rename("大世界最小Distance")]
	public float worldCameraMinDistance = 1f;

	[Foldout("镜头", false)]
	[Rename("战斗默认上下旋转角")]
	public Vector2 battleRotateAngleY = new Vector2(-40f, 40f);

	[Foldout("镜头", false)]
	[Rename("镜头混合进入权重")]
	public AnimationCurve cameraMixEnterCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("镜头混合进入时间（毫秒）")]
	public int cameraMixEnterTime = 3;

	[Foldout("镜头", false)]
	[Rename("镜头混合退出权重")]
	public AnimationCurve cameraMixExitCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("镜头混合退出时间（毫秒）")]
	public int cameraMixExitTime = 3;

	[Foldout("镜头", false)]
	[Rename("主镜头默认混合权重")]
	public float mainCameraMixWeight = 0.5f;

	[Foldout("镜头", false)]
	[Rename("技能镜头默认混合权重")]
	public float skillCameraMixWeight = 10f;

	[Foldout("镜头", false)]
	[Rename("group镜头默认混合权重")]
	public float groupCameraMixWeight = 10f;

	[Foldout("镜头", false)]
	[Rename("镜头回正鼠标最小忽略移动")]
	public float cameraResetMouseIgnoreSpeed = 1f;

	[Foldout("镜头", false)]
	[Rename("SkillTimeLine淡出曲线")]
	public AnimationCurve skillTimelineFadeOutCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("SkillTimeLine淡出时间（毫秒）")]
	public float skillTimelineFadeOutTime = 1f;

	[Foldout("镜头", false)]
	[Rename("SkillTimeLine淡出到lookAt相机曲线")]
	public AnimationCurve skillTimelineFadeOutToLookAtCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("SkillTimeLine淡出到lookAt相机时间（毫秒）")]
	public float skillTimelineFadeOutToLookAtTime = 1f;

	[Foldout("镜头", false)]
	[Rename("注视镜头路径")]
	public GameObject lookAtCamera;

	[Foldout("镜头", false)]
	[Rename("注视相机滚轮灵敏度(越小灵敏度越高)")]
	public float lookAtCameraScrollSensitivity = 0.5f;

	[Foldout("镜头", false)]
	[Rename("注视相机看向目标点的速度")]
	public float lookAtCameraLookAtNodeSpeed = 3f;

	[Foldout("镜头", false)]
	[Rename("注视相机最大锁定距离(米)")]
	public float lookAtCameraMaxDistance = 100f;

	[Foldout("镜头", false)]
	[Rename("注视相机Boss锁定距离系数")]
	public float lookAtCameraBossLockDistanceFactor = 2f;

	[Foldout("镜头", false)]
	[Rename("注视相机精英锁定距离系数")]
	public float lookAtCameraEliteLockDistanceFactor = 1.5f;

	[Foldout("镜头", false)]
	[Rename("注视相机锁定扇形半径(米)")]
	public float lookAtCameraSectorRadius = 80f;

	[Foldout("镜头", false)]
	[Rename("注视相机锁定扇形角度")]
	public float lookAtCameraSectorAngel = 30f;

	[Foldout("镜头", false)]
	[Rename("注视相机锁定窄扇形角度")]
	public float lookAtCameraSectorNarrowAngel = 60f;

	[Foldout("镜头", false)]
	[Rename("注视相机锁定圆形半径(米)")]
	public float lookAtCameraCircularRadius = 80f;

	[Foldout("镜头", false)]
	[Rename("注视相机锁定最大仰角")]
	public float lookAtCameraMaxUpAngle = 70f;

	[Foldout("镜头", false)]
	[Rename("注视相机锁定最大俯角")]
	public float lookAtCameraMaxDownAngle = 80f;

	[Foldout("镜头", false)]
	[Rename("注视相机目标选择距离权重")]
	public float lookAtCameraTargetSelectionDistanceWeight = 0.5f;

	[Foldout("镜头", false)]
	[Rename("注视相机目标选择方向权重")]
	public float lookAtCameraTargetSelectionCameraWeight = 0.5f;

	[Foldout("镜头", false)]
	[Rename("注视相机DeadZone值Delay时间（秒）")]
	public float lookAtCameraDeadZoneFadeTime = 0.5f;

	[Foldout("镜头", false)]
	[Rename("注视相机淡入时间（毫秒）")]
	public float lookAtCameraFadeInTime = 1f;

	[Foldout("镜头", false)]
	[Rename("注视相机淡入曲线")]
	public AnimationCurve lookAtCameraFadeInCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("注视相机淡出时间（毫秒）")]
	public float lookAtCameraFadeOutTime = 1f;

	[Foldout("镜头", false)]
	[Rename("注视相机淡出曲线")]
	public AnimationCurve lookAtCameraFadeOutCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("相机回正视距")]
	public float resetDistance;

	[Foldout("镜头", false)]
	[Rename("相机回正左侧水平角度")]
	public float resetLeftAngle;

	[Foldout("镜头", false)]
	[Rename("相机回正右侧水平角度")]
	public float resetRightAngle;

	[Foldout("镜头", false)]
	[Rename("相机回正上侧垂直角度")]
	public float resetUpAngle;

	[Foldout("镜头", false)]
	[Rename("相机回正下测垂直角度")]
	public float resetDownAngle;

	[Foldout("镜头", false)]
	[Rename("相机回正时间(毫秒)")]
	public int resetTime;

	[Foldout("镜头", false)]
	[Rename("相机回正曲线")]
	public AnimationCurve resetCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("相机打断回正时间(毫秒)")]
	public int interruptResetTime;

	[Foldout("镜头", false)]
	[Rename("相机打断回正曲线")]
	public AnimationCurve interruptResetCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("boss主相机淡入时间（秒）")]
	public float bossUnlockCameraFadeInTime = 1f;

	[Foldout("镜头", false)]
	[Rename("boss主相机淡入曲线")]
	public AnimationCurve bossUnlockCameraFadeInCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("boss主相机淡出时间（秒）")]
	public float bossUnlockCameraFadeOutTime = 1f;

	[Foldout("镜头", false)]
	[Rename("boss主相机淡出曲线")]
	public AnimationCurve bossUnlockCameraFadeOutCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("奇波变身相机淡入时间（秒）")]
	public float petTransformCameraFadeInTime = 1f;

	[Foldout("镜头", false)]
	[Rename("奇波变身相机淡入曲线")]
	public AnimationCurve petTransformCameraFadeInCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("奇波变身相机淡出时间（秒）")]
	public float petTransformCameraFadeOutTime = 1f;

	[Foldout("镜头", false)]
	[Rename("奇波变身相机淡出曲线")]
	public AnimationCurve petTransformCameraFadeOutCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Foldout("镜头", false)]
	[Rename("输入打断镜头融合的阈值")]
	public float inputInterruptCameraBlendThreshold = 5f;

	[Foldout("镜头", false)]
	[Rename("视角方向辅助开关")]
	public bool openCameraDirectionAssist = true;

	[Foldout("镜头", false)]
	[Rename("视角方向辅助延迟（秒）")]
	public float cameraDirectionAssistDelay = 2f;

	[Foldout("镜头", false)]
	[Rename("视角方向辅助触发最小角度")]
	public float cameraDirectionAssistMinAngle = 45f;

	[Foldout("镜头", false)]
	[Rename("视角方向辅助触发最大角度")]
	public float cameraDirectionAssistMaxAngle = 135f;

	[Foldout("镜头", false)]
	[Rename("视角方向辅助触发缓冲角度")]
	public float cameraDirectionAssistBufferAngle = 10f;

	[Foldout("镜头", false)]
	[Rename("视角方向辅助回正速度")]
	public float cameraDirectionAssistSpeed = 120f;

	[Foldout("镜头", false)]
	[Rename("视角方向辅助速度插值时间")]
	public float cameraDirectionAssistSpeedLerpTime = 0.25f;

	[Foldout("玩家目标选择倾向", false)]
	[Header("测试")]
	[Rename("测试目标选择倾向")]
	public LockUtility.ETargetSelectionManualPreference targetSelectionManualPreferenceTest;

	[Foldout("玩家目标选择倾向", false)]
	[Header("移动方向优先")]
	[Rename("移动方向优先-距离权重")]
	public float movementPreferenceDistanceWeight = 0.7f;

	[Foldout("玩家目标选择倾向", false)]
	[Rename("移动方向优先-方向权重")]
	public float movementPreferenceDirectionWeight = 0.3f;

	[Foldout("玩家目标选择倾向", false)]
	[Header("相机朝向优先")]
	[Rename("相机朝向优先-距离权重")]
	public float cameraPreferenceDistanceWeight = 0.7f;

	[Foldout("玩家目标选择倾向", false)]
	[Rename("相机朝向优先-方向权重")]
	public float cameraPreferenceDirectionWeight = 0.3f;

	[Foldout("玩家目标选择倾向", false)]
	[Header("距离优先")]
	[Rename("距离优先-距离权重")]
	public float distancePreferenceDistanceWeight = 0.5f;

	[Foldout("玩家目标选择倾向", false)]
	[Rename("距离优先-方向权重")]
	public float distancePreferenceDirectionWeight = 0.3f;

	[Foldout("玩家目标选择倾向", false)]
	[Rename("距离优先-粘性权重")]
	public float distancePreferenceStickyWeight = 0.2f;

	[Foldout("战场枚举配置", false)]
	public List<CommonStrEnum> battleTypeEnumList = new List<CommonStrEnum>();

	[Foldout("战场枚举配置", false)]
	public List<CommonStrEnum> bgmEnumList = new List<CommonStrEnum>();

	[Foldout("战场枚举配置", false)]
	[Rename("触碰空气墙退出时间(毫秒)")]
	public int leaveWallTime = 1000;

	[Foldout("战场枚举配置", false)]
	[Rename("退出触碰空气墙Cd的保护时间(毫秒)")]
	public int wallLeaveProtectTime = 200;

	[Foldout("战场枚举配置", false)]
	[Rename("战场最小范围(无缝后已无使用)")]
	public float battleFieldRadius = 25f;

	[Foldout("战场枚举配置", false)]
	[Rename("强制脱战时间(秒)")]
	public float forceLeaveBattleTime = 3f;

	[Foldout("战场枚举配置", false)]
	[Rename("强制脱战额外距离")]
	public float forceLeaveBattleRadius = 10f;

	[Foldout("战场枚举配置", false)]
	[Rename("显示强制脱战提示的距离追击圈的距离")]
	public float forceLeaveBattleTipRadius = 10f;

	[Foldout("其它", false)]
	[Rename("通用弱点注入元素")]
	public int weakPointInjectElement;

	[Foldout("其它", false)]
	[Rename("全局基础受击优先级")]
	public int globalHitPriority;

	[Foldout("其它", false)]
	[Rename("锁敌重置目标时间")]
	public float lockTargetResetTime;

	[Foldout("其它", false)]
	[Rename("技能过程中距离保持默认值")]
	public float skillMaintainDistanceDefault = 1f;

	[Foldout("其它", false)]
	[Rename("参与击杀时限(秒)")]
	public float participateInKillingTime;

	[Foldout("其它", false)]
	[Rename("共鸣旋转角速度")]
	public float surroundingEffectRotateSpeed = 60f;

	[Foldout("其它", false)]
	[Rename("默认加载的空模型")]
	public string defaultEmptyModelPath;

	[Foldout("其它", false)]
	[Rename("场景变色通用特效")]
	public GameObject sceneDarken;

	[Foldout("其它", false)]
	[Rename("伤害计算公式结果放大倍率")]
	public float miscellaneous;

	[Foldout("其它", false)]
	[Rename("连续受击判定(毫秒)")]
	public float continuousHitGap = 100f;

	[Foldout("其它", false)]
	[Rename("连续受击跳帧")]
	public int continuousHitStartFrame = 5;

	[Foldout("Break", false)]
	[Rename("精英怪抗击力")]
	public float breakEliteInterruptionLevel;

	[Foldout("Break", false)]
	[Rename("精英怪缓速时长(毫秒)")]
	public int breakEliteSlowTime;

	[Foldout("Break", false)]
	[Rename("精英怪缓速曲线")]
	public AnimationCurve breakEliteSlowCurve = AnimationCurve.Linear(0f, 0.1f, 1f, 1f);

	[Foldout("Break", false)]
	[Rename("boss抗击力")]
	public float breakBossInterruptionLevel = 20f;

	[Foldout("Break", false)]
	[Rename("boss缓速时长(毫秒)")]
	public int breakBossSlowTime;

	[Foldout("Break", false)]
	[Rename("boss缓速曲线")]
	public AnimationCurve breakBossSlowCurve = AnimationCurve.Linear(0f, 0.1f, 1f, 1f);

	[Foldout("Break", false)]
	[Rename("FOV")]
	public float breakFOV;

	[Foldout("Break", false)]
	[Rename("持续时间(毫秒)")]
	public int breakRemainTime;

	[Foldout("Break", false)]
	[Rename("淡入时间(毫秒)")]
	public int breakFadeInTime;

	[Foldout("Break", false)]
	[Rename("淡入曲线")]
	public AnimationCurve breakFadeInCurve = AnimationCurve.Linear(0f, 0.1f, 1f, 1f);

	[Foldout("Break", false)]
	[Rename("淡出时间(毫秒)")]
	public int breakFadeOutTime;

	[Foldout("Break", false)]
	[Rename("淡出曲线")]
	public AnimationCurve breakFadeOutCurve = AnimationCurve.Linear(0f, 0.1f, 1f, 1f);

	[Foldout("Break", false)]
	[Rename("Break镜头特效")]
	public GameObject breakCameraEffect;

	[Foldout("Break", false)]
	[Rename("精英怪Break镜头特效")]
	public GameObject breakEliteCameraEffect;

	[Foldout("Break", false)]
	[Rename("精英怪Break特效")]
	public GameObject breakEliteMonsterEffect;

	[Foldout("Break", false)]
	[Rename("Break镜头特效持续时间(毫秒)")]
	public int breakCameraEffectRemainTime;

	[Foldout("Break", false)]
	[Rename("精英怪Break镜头特效持续时间(毫秒)")]
	public int breakEliteCameraEffectRemainTime;

	[Foldout("Break", false)]
	[Rename("精英怪Break特效缩放")]
	public Vector3 breakEliteMonsterEffectScale = Vector3.one;

	[Foldout("Break", false)]
	[Rename("Break Outline特效")]
	public GameObject breakOutlineEffect;

	[Foldout("隐身", false)]
	[Rename("隐身整体颜色")]
	public Color iceTintColor;

	[Foldout("隐身", false)]
	[Rename("隐身时角色贴图的透明度")]
	public float iceAlphaInten;

	[Foldout("隐身", false)]
	[Rename("MatCap贴图强度")]
	public float iceMatCapIntensity;

	[Foldout("隐身", false)]
	[Rename("MatCap贴图颜色")]
	public float iceMatCapTint;

	[Foldout("隐身", false)]
	[Rename("菲涅尔边缘颜色")]
	[ColorUsage(true, true)]
	public Color iceFresnelCol;

	[Foldout("隐身", false)]
	[Rename("菲涅尔边缘强度")]
	public float iceFresnelIntensity;

	[Foldout("隐身", false)]
	[Rename("菲涅尔边缘范围")]
	public float iceFresnelRange;

	[Foldout("隐身", false)]
	[Rename("隐身时半透明度")]
	public float fadeClip = 0.6f;

	[Foldout("闪白", false)]
	public BurstEffects burstEffect;

	[Foldout("遮挡描边", false)]
	[Range(0f, 0.1f)]
	public float occulusionOutlineThickness = 0.05f;

	[Foldout("遮挡描边", false)]
	[ColorUsage(true, true)]
	public Color occulusionOutlineColor;

	[Foldout("战斗遮挡描边", false)]
	public float battleOccludeOutlineWidth = 7.5f;

	[Foldout("战斗遮挡描边", false)]
	[ColorUsage(true, false)]
	public Color battleOccludeOutlineColor;

	[Foldout("血条", false)]
	[Rename("死亡移除时间(秒)")]
	public float deadHpBarRemoveTime;

	[Foldout("血条", false)]
	[Rename("最远显示距离")]
	public float hpBarMaxDisplayDistance = 40f;

	[Foldout("血条", false)]
	[Rename("受伤显示时间")]
	public float hpBarHurtDisplayTime = 1f;

	[Foldout("血条", false)]
	[Rename("最远显示距离(奇波对战)")]
	public float hpBarMaxDisplayDistanceKiBoVersus = 40f;

	[Foldout("血条", false)]
	[Rename("血条元素色")]
	public Color[] hpBarElementColors;

	[NonReorderable]
	public List<PreloadData> battlePreloadDatas = new List<PreloadData>();

	[Foldout("家园3C移动速度", false)]
	[Rename("移动倍率")]
	public float moveSpeed = 1f;

	[Foldout("通用角色3C", false)]
	[Rename("跑步转向角速度曲线")]
	public AnimationCurve runRotateVelocityCurve = new AnimationCurve(new Keyframe(0f, 5f), new Keyframe(350f, 38f));

	[Foldout("宠物合击", false)]
	[Rename("可触发合击距离")]
	public float jointStrikeSkillTriggerDistance = -1f;

	[Foldout("宠物合击", false)]
	[Rename("打断触发合击距离")]
	public float jointStrikeSkillInterruptDistance = -1f;

	[Foldout("宠物合击", false)]
	[Rename("可触发合击高度")]
	public float jointStrikeSkillTriggerHeight = -1f;

	[Foldout("宠物合击", false)]
	[Rename("打断触发合击高度")]
	public float jointStrikeSkillInterruptHeight = -1f;

	[Foldout("宠物合击", false)]
	[Rename("缓速时长")]
	public float jointStrikeSkillSlowTime;

	[Foldout("宠物合击", false)]
	[Rename("缓速曲线")]
	public AnimationCurve jointStrikeSkillSlowCurve = AnimationCurve.Linear(0f, 0.1f, 1f, 1f);

	[Foldout("宠物合击", false)]
	[Rename("缓速特效")]
	public GameObject jointStrikeSkillSlowEffect;

	[Foldout("宠物合击", false)]
	[Rename("缓速特效时长")]
	public float jointStrikeSkillSlowEffectTime;

	[Foldout("宠物合击", false)]
	[Rename("位移通用特效")]
	public GameObject jointStrikeSkillCommonEffect;

	[Foldout("宠物合击", false)]
	[Rename("位移通用特效时长")]
	public float jointStrikeSkillCommonEffectTime;

	[Foldout("宠物合击", false)]
	[Rename("位移时长")]
	public float jointStrikeSkillDisplacementTime;

	[Foldout("宠物合击", false)]
	[Rename("位移曲线")]
	public AnimationCurve jointStrikeSkillDisplacementCurve = AnimationCurve.Linear(0f, 0.1f, 1f, 1f);

	[Foldout("宠物合击", false)]
	[Rename("位移与技能动作融合时长")]
	public float jointStrikeSkillDisplacementAnimBlendTime;

	[Foldout("宠物合击", false)]
	[Rename("宠物相对玩家的角度")]
	public float jointStrikeSkillRelativeAngle;

	[Foldout("宠物合击", false)]
	[Rename("合击落地点高度")]
	public float jointStrikeSkillFindGroundHeight;

	[Foldout("奇波对战", false)]
	[Rename("相机fov")]
	public float kiboBattleCameraFov = 75f;

	[Foldout("奇波对战", false)]
	[Rename("相机视距")]
	public float kiboBattleCameraDistance = 5f;

	[Foldout("奇波对战", false)]
	[Rename("相机垂直角度")]
	public float kiboBattleCameraVertical = 15f;

	[Foldout("奇波对战", false)]
	[Rename("休闲镜头")]
	public List<GameObject> kiboDuelRelaxTimelinePaths = new List<GameObject>();

	[Foldout("奇波对战", false)]
	[Rename("音频关注值更新间隔")]
	public float kiboArenaAudioAttentionUpdateInterval = 1f;

	[Foldout("奇波对战", false)]
	[Rename("音频关注值评分档得分(F-SSS)")]
	public List<float> kiboArenaAudioAttentionGradeScores = new List<float> { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f };

	[Foldout("奇波对战", false)]
	[Rename("音频关注值进化阶段得分(1-4阶)")]
	public List<float> kiboArenaAudioAttentionStageScores = new List<float> { 1f, 2f, 3f, 4f };

	[Foldout("奇波对战", false)]
	[Rename("音频关注值低血阈值")]
	public float kiboArenaAudioAttentionLowHpThreshold = 0.3f;

	[Foldout("奇波对战", false)]
	[Rename("音频关注值低血系数")]
	public float kiboArenaAudioAttentionLowHpMultiplier = 1.5f;

	[Foldout("奇波对战", false)]
	[Rename("红方奇波描边")]
	public GameObject kiboRedCampOutlineEffect;

	[Foldout("奇波对战", false)]
	[Rename("蓝方奇波描边")]
	public GameObject kiboBlueCampOutlineEffect;

	[Foldout("奇波对战", false)]
	[Rename("红色闪光奇波描边")]
	public GameObject kiboRedCampOutlineEffectFlash;

	[Foldout("奇波对战", false)]
	[Rename("蓝方闪光奇波描边")]
	public GameObject kiboBlueCampOutlineEffectFlash;

	[Foldout("奇波对战", false)]
	[Rename("擂台模式跳字缩放")]
	public float arenaDamageTextScale = 1f;

	[Foldout("奇波对战", false)]
	[Rename("擂台模式跳字偏移")]
	public Vector2 arenaDamageTextOffset = Vector2.zero;

	[Foldout("奇波对战", false)]
	[Rename("擂台模式血条偏移")]
	public float arenaHpBarOffset;

	[Foldout("奇波对战", false)]
	[Rename("擂台模式血条基准距离")]
	public float arenaHpBarBaseDistance = 12f;

	[Foldout("奇波对战", false)]
	[Rename("擂台模式击杀慢放系数")]
	public float arenaEndingTimeScale = 0.2f;

	[Foldout("奇波对战", false)]
	[Rename("擂台模式击杀慢放最大时长")]
	public float arenaEndingTimeLength = 3f;

	[Foldout("奇波对战", false)]
	[Rename("鸟瞰旋转输入水平速度(度/秒)")]
	public float birdViewRotateSpeed = 90f;

	[Foldout("奇波对战", false)]
	[Rename("鸟瞰旋转输入高度速度(单位/秒)")]
	public float birdViewHeightSpeed = 10f;

	[Foldout("奇波对战", false)]
	[Rename("鸟瞰旋转缓动水平角速度(度/秒)")]
	public float birdViewEaseRotateSpeed = 120f;

	[Foldout("奇波对战", false)]
	[Rename("鸟瞰旋转缓动高度速度(单位/秒)")]
	public float birdViewEaseHeightSpeed = 15f;

	[Foldout("奇波对战", false)]
	[Rename("鸟瞰滚轮最小缩放比例")]
	public float birdViewMinZoomRatio = 0.5f;

	[Foldout("抱蛋", false)]
	[Rename("绑定蛋帧数")]
	public int bindEggFrameCount;

	[Foldout("抱蛋", false)]
	[Rename("显示UI帧数")]
	public int showEggTakeUpUIFrameCount;

	[Foldout("抱蛋", false)]
	[Rename("liftEnd硬直帧数")]
	public int liftEndLagTimeFrameCount;

	[Foldout("冰冻控制", false)]
	public Texture frozenIceMap;

	[Foldout("冰冻控制", false)]
	public Vector4 frozenIceMapTiling;

	[Foldout("冰冻控制", false)]
	[ColorUsage(true, true)]
	public Color frozenIceTint;

	[Foldout("冰冻控制", false)]
	public float frozenIceAlphaIntensity;

	[Foldout("冰冻控制", false)]
	public Texture frozenMatCap;

	[Foldout("冰冻控制", false)]
	[ColorUsage(true, true)]
	public Color frozenMatCapTint;

	[Foldout("冰冻控制", false)]
	public float frozenMatCapIntensity;

	[Foldout("冰冻控制", false)]
	[ColorUsage(true, true)]
	public Color frozenIceIceMapBColor;

	[Foldout("冰冻控制", false)]
	public float frozenIceSurPower;

	[Foldout("冰冻控制", false)]
	[ColorUsage(true, true)]
	public Color frozenIceIceMapAColor;

	[Foldout("冰冻控制", false)]
	public float frozenIceSurfaceIntensity;

	[Foldout("冰冻控制", false)]
	[ColorUsage(true, true)]
	public Color frozenIceFresnelCol;

	[Foldout("冰冻控制", false)]
	public float frozenIceFresnelIntensity;

	[Foldout("冰冻控制", false)]
	public float frozenIceFresnelRange;

	[Foldout("冰冻控制", false)]
	public float frozenIceBumpScale;

	[Foldout("战斗效果设置", false)]
	[Rename("完美性能设备同时触发受击特效数量")]
	public int combatHitEffectCountForPerfect = 2;

	[Foldout("战斗效果设置", false)]
	[Rename("高性能设备同时触发受击特效数量")]
	public int combatHitEffectCountForHigh = 1;

	[Foldout("战斗效果设置", false)]
	[Rename("中性能设备同时触发受击特效数量")]
	public int combatHitEffectCountForMedium = 1;

	[Foldout("战斗效果设置", false)]
	[Rename("低性能设备同时触发受击特效数量")]
	public int combatHitEffectCountForLow = 1;

	[Foldout("战斗效果设置", false)]
	[Rename("完美性能设备受击特效分帧频率")]
	public int hitFrameCountForPerfect = 1;

	[Foldout("战斗效果设置", false)]
	[Rename("高性能设备受击特效分帧频率")]
	public int hitFrameCountForHigh = 1;

	[Foldout("战斗效果设置", false)]
	[Rename("中性能设备受击特效分帧频率")]
	public int hitFrameCountForMedium = 2;

	[Foldout("战斗效果设置", false)]
	[Rename("低性能设备受击特效分帧频率")]
	public int hitFrameCountForLow = 3;

	[Foldout("战斗效果设置", false)]
	[Rename("完美性能设备子弹命中帧率")]
	public int bulletHitFrameForPerfect = 20;

	[Foldout("战斗效果设置", false)]
	[Rename("高性能设备子弹命中帧率")]
	public int bulletHitFrameForHigh = 20;

	[Foldout("战斗效果设置", false)]
	[Rename("中性能设备子弹命中帧率")]
	public int bulletHitFrameForMedium = 20;

	[Foldout("战斗效果设置", false)]
	[Rename("低美性能设备子弹命中帧率")]
	public int bulletHitFrameForLow = 10;

	[Foldout("坐骑切换镜头融合", false)]
	[Rename("融合时间的上限")]
	public int replaceRideCameraMax = 1000;

	[Foldout("坐骑切换镜头融合", false)]
	[Rename("融合时间的下限")]
	public int replaceRideCameraMin = 500;

	[Foldout("坐骑切换镜头融合", false)]
	[Rename("融合时间系数")]
	public int replaceRideCameraFactor = 80;

	[Foldout("飞行挑战", false)]
	[Rename("冲刺拉开最远距离(米)")]
	public int flightTravelRushDistanceMax = 5;

	[Foldout("飞行挑战", false)]
	[Rename("冲刺拉近最短距离(米)")]
	public int flightTravelRushDistanceMin = 5;

	[Foldout("飞行挑战", false)]
	[Rename("轨道中水平移动速度(米/s)")]
	public int flightTravelHorizontalSpeed = 5;

	[Foldout("骑乘挑战", false)]
	[Rename("轨道中水平移动速度(米/s)")]
	public int coolRunningHorizontalSpeed = 5;

	[Foldout("骑乘挑战", false)]
	[Rename("水平倾斜动画过渡比率")]
	public int coolRunningHorizontalAniRatio = 5;

	[Foldout("骑乘挑战", false)]
	[Rename("跳跃落地媒体包")]
	public string coolRunningJumpLandMediaPack;
}
