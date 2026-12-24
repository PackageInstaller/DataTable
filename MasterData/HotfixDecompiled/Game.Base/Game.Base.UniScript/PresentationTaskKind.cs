namespace Game.Base.UniScript
{
	public enum PresentationTaskKind
	{
		[Name("相机震动", 0)]
		AT_CameraShake = 329,
		[Name("关闭UI", 0)]
		AT_CloseUI = 330,
		[Name("延迟切换相机机位", 0)]
		AT_DelaySwitchCameraTemplate = 331,
		[Name("触发特效事件", 0)]
		AT_EffectEvent = 332,
		[Name("残影", 0)]
		AT_GhostEffect = 333,
		[Name("隐藏主场景", 0)]
		AT_HideWorld = 334,
		[Name("运动模糊", 0)]
		AT_MotionBlur = 335,
		[Name("播放Cutscene", 0)]
		AT_PlayCutscene = 336,
		[Name("播放特效", 0)]
		AT_PlayEffect = 337,
		[Name("播放结算Cutscene", 0)]
		AT_PlayGameEndCutscene = 338,
		[Name("播放Round特效", 0)]
		AT_PlayRoundEffect = 339,
		[Name("播放Unity Timeline", 0)]
		AT_PlayUnityTimeline = 340,
		[Name("径向模糊", 0)]
		AT_RadialBlur = 341,
		[Name("GameObject显隐开关", 0)]
		AT_ShowGameObject = 342,
		[Name("设置过场对话文本（旧）", 0)]
		AT_ShowScreenMaskText = 343,
		[Name("显示UI", 0)]
		AT_ShowUI = 345,
		[Name("显示主场景", 0)]
		AT_ShowWorld = 346,
		[Name("切换相机机位", 0)]
		AT_SwitchCameraTemplate = 347,
		[Name("镜头组内切换机位", 0)]
		AT_SwitchCamerInSequence = 348,
		[Name("开关UI", 0)]
		AT_SwitchUI = 350,
		[Name("设置跳字", 0)]
		AT_SetJumpText = 360,
		[Name("关闭破防UI", 0)]
		AT_CloseBreakingDefense = 361,
		[Name("展示破防UI", 0)]
		AT_ShowBreakingDefense = 362,
		[Name("切换 PVP 开场双镜头", 0)]
		AT_SwitchPVPOpeningCamera = 363,
		[Name("激活战斗技能UI", 0)]
		AT_BattleSkillUIItemActive = 364,
		[Name("战斗技能UI切状态(展示到屏幕上方显示描述)", 0)]
		AT_BattleSkillUIItemSetState = 365,
		[Name("创建或销毁战斗技能UI", 0)]
		AT_BattleSkillUIItemSwitch = 366,
		[Name("调整当前相机FOV", 0)]
		AT_ChangeCurCameraFOV = 368,
		[Name("调用剧情", 0)]
		AT_PlayStory = 374,
		[Name("设置战前UI状态", 0)]
		AT_SetPreBattleUIState = 379,
		[Name("触发UI事件", 0)]
		AT_DispatchUIEvent = 380,
		[Name("改变Scale", 0)]
		AT_ChangeScale = 381,
		[Name("平面反射", 0)]
		AT_PlanarReflection = 383,
		[Name("播放受击特效 [废弃]", 0)]
		AT_PlayHurtEffect = 398,
		[Name("战斗场景变色", 0)]
		AT_SetBattleSceneHelper = 400,
		[Name("战斗剧情的右侧UI", 0)]
		AT_PreBattleSystemUI = 413,
		[Name("移动主场景到战斗中心", 0)]
		AT_MoveWorldToBattleCenter = 414,
		[Name("切换战前页面角色相机", 0)]
		AT_SwitchPrebattleCamera = 418,
		[Name("显示隐藏战斗队伍详情入口", 0)]
		AT_SwitchTeamInfoDetailEntrancePanel = 419,
		[Name("弹出拍脸图", 0)]
		AT_ShowFacePopup = 420,
		[Name("设置字幕（新）", 0)]
		AT_ShowScreenSubtitles = 422,
		[Name("展示后处理效果", 0)]
		AT_ShowPostProcess = 423,
		[Name("战斗技能UI 设置技能是否激活（true 是激活 false是失效置灰显示）", 0)]
		AT_BattleSkillUIItemSetActive = 426,
		[Name("战斗技能UI持续触发效果开关", 0)]
		AT_BattleSkillUIItemTriggerSwitch = 427,
		[Name("设置假显示状态", 0)]
		AT_SetFakeViewState = 428,
		[Name("设置战前剧情结束", 0)]
		AT_SetPreBattleStroyEnd = 430,
		[Name("播放Wwise音频", 0)]
		AT_PlayWwise = 431,
		[Name("设置优势倾斜", 0)]
		AT_AdvantageDutch = 433,
		[Name("战斗结算表演开始", 0)]
		AT_BattleSettlePerformanceStart = 440,
		[Name("开启结算僵持阶段", 0)]
		AT_OpenBattleSettlementBrutalStage = 443,
		[Name("替换角色材质", 0)]
		AT_ChangeCharMaterial = 446,
		[Name("播放战斗记忆", 0)]
		AT_PlayBattleMemory = 449,
		[Name("立即关闭大拼刀开场UI", 0)]
		AT_CloseBattleAgainstOpening = 450,
		[Name("角色武器显隐", 0)]
		AT_SetCharRenderEnable = 455,
		[Name("触发新手引导", 0)]
		AT_TriggerNewbieGuide = 457
	}
}
