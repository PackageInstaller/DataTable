namespace VGame.UniScript.Impl
{
	[FlowNodeHandlerRegistrar]
	public class Game_Battle_Function_HandlerRegistrar : IFlowNodeHandlerRegistrar
	{
		public void Register()
		{
			if (TraceRt.On)
			{
				TraceRt.E0(57568857);
			}
			FlowNodeHandlerRegistry.Register(typeof(CheckInt_EntityBB), () => new CheckInt_EntityBBHandler());
			FlowNodeHandlerRegistry.Register(typeof(Check_bAttacker), () => new Check_bAttackerHandler());
			FlowNodeHandlerRegistry.Register(typeof(Check_bPerform), () => new Check_bPerformHandler());
			FlowNodeHandlerRegistry.Register(typeof(Check_bTurnStart), () => new Check_bTurnStartHandler());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<BattleLogTag>), () => new GetRandomListItemHandler<BattleLogTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<Entity>), () => new GetRandomListItemHandler<Entity>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<Flow>), () => new GetRandomListItemHandler<Flow>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<BehaviourTree.DerivedSerializationData>), () => new GetRandomListItemHandler<BehaviourTree.DerivedSerializationData>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<bool>), () => new GetRandomListItemHandler<bool>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<int>), () => new GetRandomListItemHandler<int>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<long>), () => new GetRandomListItemHandler<long>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<object>), () => new GetRandomListItemHandler<object>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<string>), () => new GetRandomListItemHandler<string>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<FP>), () => new GetRandomListItemHandler<FP>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<TSQuaternion>), () => new GetRandomListItemHandler<TSQuaternion>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<TSRect>), () => new GetRandomListItemHandler<TSRect>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<TSVector2>), () => new GetRandomListItemHandler<TSVector2>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<TSVector4>), () => new GetRandomListItemHandler<TSVector4>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<TSVector>), () => new GetRandomListItemHandler<TSVector>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<AnimationCurve>), () => new GetRandomListItemHandler<AnimationCurve>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<GameObject>), () => new GetRandomListItemHandler<GameObject>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<CT_CheckChess.CheckTagType>), () => new GetRandomListItemHandler<CT_CheckChess.CheckTagType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<BattleSkillType>), () => new GetRandomListItemHandler<BattleSkillType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<DetailBoard>), () => new GetRandomListItemHandler<DetailBoard>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<DetailChess>), () => new GetRandomListItemHandler<DetailChess>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EBreakDefenseStatus>), () => new GetRandomListItemHandler<EBreakDefenseStatus>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EBuffValueState>), () => new GetRandomListItemHandler<EBuffValueState>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EBuffViewState>), () => new GetRandomListItemHandler<EBuffViewState>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EColliderCheckType>), () => new GetRandomListItemHandler<EColliderCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EDamageShareMode>), () => new GetRandomListItemHandler<EDamageShareMode>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EOpStage>), () => new GetRandomListItemHandler<EOpStage>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EPreBattleState>), () => new GetRandomListItemHandler<EPreBattleState>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EPuppetFollowMode>), () => new GetRandomListItemHandler<EPuppetFollowMode>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EUIEvent>), () => new GetRandomListItemHandler<EUIEvent>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<SerializableUnit>), () => new GetRandomListItemHandler<SerializableUnit>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<SimpleBuff>), () => new GetRandomListItemHandler<SimpleBuff>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<StoryVariable>), () => new GetRandomListItemHandler<StoryVariable>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<TeamEntity>), () => new GetRandomListItemHandler<TeamEntity>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<Unit>), () => new GetRandomListItemHandler<Unit>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<eTeamTacticType>), () => new GetRandomListItemHandler<eTeamTacticType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<AT_FoundFlashEx.ESearchTargetType>), () => new GetRandomListItemHandler<AT_FoundFlashEx.ESearchTargetType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ECheckDefenderType>), () => new GetRandomListItemHandler<ECheckDefenderType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EFlashTarget>), () => new GetRandomListItemHandler<EFlashTarget>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ETokenTransferRole>), () => new GetRandomListItemHandler<ETokenTransferRole>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ECellBuff>), () => new GetRandomListItemHandler<ECellBuff>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ECellType>), () => new GetRandomListItemHandler<ECellType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EChessTag>), () => new GetRandomListItemHandler<EChessTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EBuffUIViewType>), () => new GetRandomListItemHandler<EBuffUIViewType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EActionTag>), () => new GetRandomListItemHandler<EActionTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<cfg.action.EActionType>), () => new GetRandomListItemHandler<cfg.action.EActionType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EBPTag>), () => new GetRandomListItemHandler<EBPTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EStateTag>), () => new GetRandomListItemHandler<EStateTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ECharacterTag>), () => new GetRandomListItemHandler<ECharacterTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<IPCharacterEnum>), () => new GetRandomListItemHandler<IPCharacterEnum>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EExpression>), () => new GetRandomListItemHandler<EExpression>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ENumericId>), () => new GetRandomListItemHandler<ENumericId>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ENumericPart>), () => new GetRandomListItemHandler<ENumericPart>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EValueAddType>), () => new GetRandomListItemHandler<EValueAddType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EAgainstTag>), () => new GetRandomListItemHandler<EAgainstTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EPSkillEvent>), () => new GetRandomListItemHandler<EPSkillEvent>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EPSkillEventTag>), () => new GetRandomListItemHandler<EPSkillEventTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ECheckUnitTarget>), () => new GetRandomListItemHandler<ECheckUnitTarget>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ENumericCmpType>), () => new GetRandomListItemHandler<ENumericCmpType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EOwnerType>), () => new GetRandomListItemHandler<EOwnerType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ERoundCheckType>), () => new GetRandomListItemHandler<ERoundCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<CSubSkill>), () => new GetRandomListItemHandler<CSubSkill>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EAttackDirType>), () => new GetRandomListItemHandler<EAttackDirType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EAttackResult>), () => new GetRandomListItemHandler<EAttackResult>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EAttackType>), () => new GetRandomListItemHandler<EAttackType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EDodgeType>), () => new GetRandomListItemHandler<EDodgeType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ETriggerTarget>), () => new GetRandomListItemHandler<ETriggerTarget>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ETokenFlag>), () => new GetRandomListItemHandler<ETokenFlag>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ETokenPartType>), () => new GetRandomListItemHandler<ETokenPartType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<ETokenType>), () => new GetRandomListItemHandler<ETokenType>());
			FlowNodeHandlerRegistry.Register(typeof(GetRandomListItem<EInputKey>), () => new GetRandomListItemHandler<EInputKey>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<BattleLogTag>), () => new GetVariableHandler<BattleLogTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<Entity>), () => new GetVariableHandler<Entity>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<Flow>), () => new GetVariableHandler<Flow>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<BehaviourTree.DerivedSerializationData>), () => new GetVariableHandler<BehaviourTree.DerivedSerializationData>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<bool>), () => new GetVariableHandler<bool>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<int>), () => new GetVariableHandler<int>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<long>), () => new GetVariableHandler<long>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<object>), () => new GetVariableHandler<object>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<string>), () => new GetVariableHandler<string>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<FP>), () => new GetVariableHandler<FP>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<TSQuaternion>), () => new GetVariableHandler<TSQuaternion>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<TSRect>), () => new GetVariableHandler<TSRect>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<TSVector2>), () => new GetVariableHandler<TSVector2>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<TSVector4>), () => new GetVariableHandler<TSVector4>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<TSVector>), () => new GetVariableHandler<TSVector>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<AnimationCurve>), () => new GetVariableHandler<AnimationCurve>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<GameObject>), () => new GetVariableHandler<GameObject>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<CT_CheckChess.CheckTagType>), () => new GetVariableHandler<CT_CheckChess.CheckTagType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<BattleSkillType>), () => new GetVariableHandler<BattleSkillType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<DetailBoard>), () => new GetVariableHandler<DetailBoard>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<DetailChess>), () => new GetVariableHandler<DetailChess>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EBreakDefenseStatus>), () => new GetVariableHandler<EBreakDefenseStatus>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EBuffValueState>), () => new GetVariableHandler<EBuffValueState>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EBuffViewState>), () => new GetVariableHandler<EBuffViewState>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EColliderCheckType>), () => new GetVariableHandler<EColliderCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EDamageShareMode>), () => new GetVariableHandler<EDamageShareMode>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EOpStage>), () => new GetVariableHandler<EOpStage>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EPreBattleState>), () => new GetVariableHandler<EPreBattleState>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EPuppetFollowMode>), () => new GetVariableHandler<EPuppetFollowMode>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EUIEvent>), () => new GetVariableHandler<EUIEvent>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<SerializableUnit>), () => new GetVariableHandler<SerializableUnit>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<SimpleBuff>), () => new GetVariableHandler<SimpleBuff>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<StoryVariable>), () => new GetVariableHandler<StoryVariable>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<TeamEntity>), () => new GetVariableHandler<TeamEntity>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<Unit>), () => new GetVariableHandler<Unit>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<eTeamTacticType>), () => new GetVariableHandler<eTeamTacticType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<AT_FoundFlashEx.ESearchTargetType>), () => new GetVariableHandler<AT_FoundFlashEx.ESearchTargetType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ECheckDefenderType>), () => new GetVariableHandler<ECheckDefenderType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EFlashTarget>), () => new GetVariableHandler<EFlashTarget>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ETokenTransferRole>), () => new GetVariableHandler<ETokenTransferRole>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ECellBuff>), () => new GetVariableHandler<ECellBuff>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ECellType>), () => new GetVariableHandler<ECellType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EChessTag>), () => new GetVariableHandler<EChessTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EBuffUIViewType>), () => new GetVariableHandler<EBuffUIViewType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EActionTag>), () => new GetVariableHandler<EActionTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<cfg.action.EActionType>), () => new GetVariableHandler<cfg.action.EActionType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EBPTag>), () => new GetVariableHandler<EBPTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EStateTag>), () => new GetVariableHandler<EStateTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ECharacterTag>), () => new GetVariableHandler<ECharacterTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<IPCharacterEnum>), () => new GetVariableHandler<IPCharacterEnum>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EExpression>), () => new GetVariableHandler<EExpression>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ENumericId>), () => new GetVariableHandler<ENumericId>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ENumericPart>), () => new GetVariableHandler<ENumericPart>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EValueAddType>), () => new GetVariableHandler<EValueAddType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EAgainstTag>), () => new GetVariableHandler<EAgainstTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EPSkillEvent>), () => new GetVariableHandler<EPSkillEvent>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EPSkillEventTag>), () => new GetVariableHandler<EPSkillEventTag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ECheckUnitTarget>), () => new GetVariableHandler<ECheckUnitTarget>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ENumericCmpType>), () => new GetVariableHandler<ENumericCmpType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EOwnerType>), () => new GetVariableHandler<EOwnerType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ERoundCheckType>), () => new GetVariableHandler<ERoundCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<CSubSkill>), () => new GetVariableHandler<CSubSkill>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EAttackDirType>), () => new GetVariableHandler<EAttackDirType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EAttackResult>), () => new GetVariableHandler<EAttackResult>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EAttackType>), () => new GetVariableHandler<EAttackType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EDodgeType>), () => new GetVariableHandler<EDodgeType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ETriggerTarget>), () => new GetVariableHandler<ETriggerTarget>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ETokenFlag>), () => new GetVariableHandler<ETokenFlag>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ETokenPartType>), () => new GetVariableHandler<ETokenPartType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<ETokenType>), () => new GetVariableHandler<ETokenType>());
			FlowNodeHandlerRegistry.Register(typeof(GetVariable<EInputKey>), () => new GetVariableHandler<EInputKey>());
			FlowNodeHandlerRegistry.Register(typeof(Wait), () => new WaitHandler());
			FlowNodeHandlerRegistry.Register(typeof(WaitForFrames), () => new WaitForFramesHandler());
			FlowNodeHandlerRegistry.Register(typeof(WaitForOneFrame), () => new WaitForOneFrameHandler());
			FlowNodeHandlerRegistry.Register(typeof(Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil), () => new WaitUntilHandler());
			FlowNodeHandlerRegistry.Register(typeof(WaitWhile), () => new WaitWhileHandler());
			FlowNodeHandlerRegistry.Register(typeof(TurnEnd), () => new TurnEndHandler());
			FlowNodeHandlerRegistry.Register(typeof(CLIP_TimelineReference), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_TimelineReferenceHandler();
				}
				TraceRt.E0((300348854));
				goto IL_003a;
			});
			FlowNodeHandlerRegistry.Register(typeof(AT_DispatchPSkillEvent), () => new AT_DispatchPSkillEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(BreakDefenseStateAction), () => new BreakDefenseStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckChess), () => new CT_CheckChessHandler());
			FlowNodeHandlerRegistry.Register(typeof(DeadAction), () => new DeadActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(DodgeStateAction), () => new DodgeStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_AttackHitPost>), () => new FE_EventHandler<Evt_AttackHitPost>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_DefenderHitState>), () => new FE_EventHandler<Evt_DefenderHitState>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_InitBattleFromTimeLine>), () => new FE_EventHandler<Evt_InitBattleFromTimeLine>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_IvokeAllPSkillFinish>), () => new FE_EventHandler<Evt_IvokeAllPSkillFinish>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_PSkillEvent>), () => new FE_EventHandler<Evt_PSkillEvent>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_PSkillInitEvent>), () => new FE_EventHandler<Evt_PSkillInitEvent>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_PSkillUnInitEvent>), () => new FE_EventHandler<Evt_PSkillUnInitEvent>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_PointEvent>), () => new FE_EventHandler<Evt_PointEvent>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_RoundScoreChange>), () => new FE_EventHandler<Evt_RoundScoreChange>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_TeamApChange>), () => new FE_EventHandler<Evt_TeamApChange>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_TeamHpChange>), () => new FE_EventHandler<Evt_TeamHpChange>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_TriggerAddPerform>), () => new FE_EventHandler<Evt_TriggerAddPerform>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_TriggerSpChapter>), () => new FE_EventHandler<Evt_TriggerSpChapter>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_UnitForceBackStageChange>), () => new FE_EventHandler<Evt_UnitForceBackStageChange>());
			FlowNodeHandlerRegistry.Register(typeof(FE_Event<Evt_UnitGuardChange>), () => new FE_EventHandler<Evt_UnitGuardChange>());
			FlowNodeHandlerRegistry.Register(typeof(FloatStateAction), () => new FloatStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_BoardAddCharacterSkill), () => new GS_BoardAddCharacterSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_BoardAddTeamSkill), () => new GS_BoardAddTeamSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetPSkillInfo), () => new GS_GetPSkillInfoHandler());
			FlowNodeHandlerRegistry.Register(typeof(GetUpStateAction), () => new GetUpStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(HurtAction), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new HurtActionHandler();
				}
				TraceRt.E0((472198270));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(LieStateAction), () => new LieStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(ParryStateAction), () => new ParryStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(PerformHurtStateAction), () => new PerformHurtStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(PuppetAttackStateAction), () => new PuppetAttackStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(SimpleBuff), () => new SimpleBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(StiffStateAction), () => new StiffStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwordPlayStateAction), () => new SwordPlayStateActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_AttackHitPost), () => new TG_AttackHitPostHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_BattleEvent), () => new TG_BattlePointEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_BoardBuildEvt), () => new TG_BoardBuildEvtHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_ChessBuildEvt), () => new TG_ChessBuildEvtHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_ColliderUseTokenEvent), () => new TG_ColliderUseTokenEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_Delay), () => new TG_DelayHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_EnterArea), () => new TG_EnterAreaHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_AttackHitPost>), () => new TG_EventHandler<Evt_AttackHitPost>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_DefenderHitState>), () => new TG_EventHandler<Evt_DefenderHitState>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_InitBattleFromTimeLine>), () => new TG_EventHandler<Evt_InitBattleFromTimeLine>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_IvokeAllPSkillFinish>), () => new TG_EventHandler<Evt_IvokeAllPSkillFinish>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_PSkillEvent>), () => new TG_EventHandler<Evt_PSkillEvent>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_PSkillInitEvent>), () => new TG_EventHandler<Evt_PSkillInitEvent>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_PSkillUnInitEvent>), () => new TG_EventHandler<Evt_PSkillUnInitEvent>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_PointEvent>), () => new TG_EventHandler<Evt_PointEvent>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_RoundScoreChange>), () => new TG_EventHandler<Evt_RoundScoreChange>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_TeamApChange>), () => new TG_EventHandler<Evt_TeamApChange>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_TeamHpChange>), () => new TG_EventHandler<Evt_TeamHpChange>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_TriggerAddPerform>), () => new TG_EventHandler<Evt_TriggerAddPerform>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_TriggerSpChapter>), () => new TG_EventHandler<Evt_TriggerSpChapter>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_UnitForceBackStageChange>), () => new TG_EventHandler<Evt_UnitForceBackStageChange>());
			FlowNodeHandlerRegistry.Register(typeof(TG_Event<Evt_UnitGuardChange>), () => new TG_EventHandler<Evt_UnitGuardChange>());
			FlowNodeHandlerRegistry.Register(typeof(TG_FirstAgainst), () => new TG_FirstAgainstHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_IvokeAllPSkillFinish), () => new TG_IvokeAllPSkillFinishHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_OnTokenModifyEvent), () => new TG_OnTokenModifyEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_PSkillEvent), () => new TG_PSkillEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_PSkillInitEvt), () => new TG_PSkillInitEvtHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_PSkillUnInitEvt), () => new TG_PSkillUnInitEvtHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_PreTokenModifyEvent), () => new TG_PreTokenModifyEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_RoundScoreChange), () => new TG_RoundScoreChangeHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_Timer), () => new TG_TimerHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_TokenActiveEvent), () => new TG_TokenActiveEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_TokenCommonEvent), () => new TG_TokenCommonEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_AddPassiveSkill), () => new TS_AddPassiveSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_AddSkill), () => new TS_AddSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ChessAddCharacterFeature), () => new TS_ChessAddCharacterFeatureHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ChessGetInfo), () => new TS_ChessGetInfoHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetActiveFeatureCnt), () => new TS_GetActiveFeatureCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetBoardBuildDetail), () => new TS_GetBoardBuildDetailHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetBuffCellInfo), () => new TS_GetBuffCellInfoHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetCellBuff), () => new TS_GetCellBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetCharacterBoardCore), () => new TS_GetCharacterBoardCoreHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetChessOfType), () => new TS_GetChessOfTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetChessOnBoard), () => new TS_GetChessOnBoardHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetDependentCharacterChess), () => new TS_GetDependentCharacterChessHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetLinkedChess), () => new TS_GetLinkedChessHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetNoCharacterChessCnt), () => new TS_GetNoCharacterChessCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetRelativeEntity), () => new TS_GetRelativeEntityHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTeamIdx), () => new TS_GetTeamIdxHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ReportAchievementValue), () => new TS_ReportAchievementValueHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetChessBuffState), () => new TS_SetChessBuffStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetPSkillBlackboard), () => new TS_SetPSkillBlackboardHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetPSkillShowState), () => new TS_SetPSkillShowStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AddOrSetBuffView), () => new AT_AddOrSetBuffViewHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AddToken), () => new AT_AddTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ChangeSkill_ChangeMain), () => new AT_ChangeSkill_ChangeMainHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ChangeSkill_HiddenOld), () => new AT_ChangeSkill_HiddenOldHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ChangeSkill_ShowNew), () => new AT_ChangeSkill_ShowNewHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ChangeTokenCost), () => new AT_ChangeTokenCostHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_CheckBreakDefense), () => new AT_CheckBreakDefenseHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ClearTargets), () => new AT_ClearTargetsHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_CreateBattleItem), () => new AT_CreateBattleItemHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_DefaultRecoerMana), () => new AT_DefaultRecoerManaHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_DefaultUsePP), () => new AT_DefaultUsePPHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_DestroyAllBattleItem), () => new AT_DestroyAllBattleItemHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_EnableTrack), () => new AT_EnableTrackHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_EnterBattle), () => new AT_EnterBattleHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ExitSpChapter), () => new AT_ExitSpChapterHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_FireFsmEvent), () => new AT_FireFsmEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ForceFacePopupGuide), () => new AT_ForceFacePopupGuideHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_FoundFlash), () => new AT_FoundFlashHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_FoundFlashEx), () => new AT_FoundFlashExHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_FoundFlashEx_Single), () => new AT_FoundFlashEx_SingleHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_HalfTimeEnd), () => new AT_HalfTimeEndHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_HiddenSelf), () => new AT_HiddenSelfHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_InputEvent), () => new AT_InputEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_InputKeyToOtherTeam), () => new AT_InputKeyToOtherTeamHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_InputKeyToSelfTeam), () => new AT_InputKeyToSelfTeamHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_InputPuppetKey), () => new AT_InputPuppetKeyHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_InputPuppetKeyGlobal), () => new AT_InputPuppetKeyGlobalHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_InsertPerform), () => new AT_InsertPerformHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_InsertSpChapter), () => new AT_InsertSpChapterHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ModifyNumeric), () => new AT_ModifyNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ModifySubSkillParams), () => new AT_ModifySubSkillParamsHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_Move), () => new AT_MoveHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_OpEnd), () => new AT_OpEndHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_PauseSelf), () => new AT_PauseSelfHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_PauseUnit), () => new AT_PauseUnitHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_PushEnemy), () => new AT_PushEnemyHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_RemoveBuffView), () => new AT_RemoveBuffViewHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ResetPuppetPos), () => new AT_ResetPuppetPosHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ResetTeamRoundScore), () => new AT_ResetTeamRoundScoreHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_RotationCorrection), () => new AT_RotationCorrectionHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetAnchorLineMaxDis), () => new AT_SetAnchorLineMaxDisHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetBuffValueState), () => new AT_SetBuffValueStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetBuffViewState), () => new AT_SetBuffViewStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetBuffViewValue), () => new AT_SetBuffViewValueHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetExecutant), () => new AT_SetExecutantHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetForceChange), () => new AT_SetForceChangeHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetFrictionAcceleration), () => new AT_SetFrictionAccelerationHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<BattleLogTag>), () => new AT_SetGraphVariableHandler<BattleLogTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<Entity>), () => new AT_SetGraphVariableHandler<Entity>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<Flow>), () => new AT_SetGraphVariableHandler<Flow>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<BehaviourTree.DerivedSerializationData>), () => new AT_SetGraphVariableHandler<BehaviourTree.DerivedSerializationData>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<bool>), () => new AT_SetGraphVariableHandler<bool>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<int>), () => new AT_SetGraphVariableHandler<int>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<long>), () => new AT_SetGraphVariableHandler<long>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<object>), () => new AT_SetGraphVariableHandler<object>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<string>), () => new AT_SetGraphVariableHandler<string>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<FP>), () => new AT_SetGraphVariableHandler<FP>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<TSQuaternion>), () => new AT_SetGraphVariableHandler<TSQuaternion>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<TSRect>), () => new AT_SetGraphVariableHandler<TSRect>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<TSVector2>), () => new AT_SetGraphVariableHandler<TSVector2>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<TSVector4>), () => new AT_SetGraphVariableHandler<TSVector4>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<TSVector>), () => new AT_SetGraphVariableHandler<TSVector>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<AnimationCurve>), () => new AT_SetGraphVariableHandler<AnimationCurve>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<GameObject>), () => new AT_SetGraphVariableHandler<GameObject>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<CT_CheckChess.CheckTagType>), () => new AT_SetGraphVariableHandler<CT_CheckChess.CheckTagType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<BattleSkillType>), () => new AT_SetGraphVariableHandler<BattleSkillType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<DetailBoard>), () => new AT_SetGraphVariableHandler<DetailBoard>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<DetailChess>), () => new AT_SetGraphVariableHandler<DetailChess>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EBreakDefenseStatus>), () => new AT_SetGraphVariableHandler<EBreakDefenseStatus>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EBuffValueState>), () => new AT_SetGraphVariableHandler<EBuffValueState>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EBuffViewState>), () => new AT_SetGraphVariableHandler<EBuffViewState>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EColliderCheckType>), () => new AT_SetGraphVariableHandler<EColliderCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EDamageShareMode>), () => new AT_SetGraphVariableHandler<EDamageShareMode>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EOpStage>), () => new AT_SetGraphVariableHandler<EOpStage>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EPreBattleState>), () => new AT_SetGraphVariableHandler<EPreBattleState>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EPuppetFollowMode>), () => new AT_SetGraphVariableHandler<EPuppetFollowMode>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EUIEvent>), () => new AT_SetGraphVariableHandler<EUIEvent>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<SerializableUnit>), () => new AT_SetGraphVariableHandler<SerializableUnit>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<SimpleBuff>), () => new AT_SetGraphVariableHandler<SimpleBuff>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<StoryVariable>), () => new AT_SetGraphVariableHandler<StoryVariable>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<TeamEntity>), () => new AT_SetGraphVariableHandler<TeamEntity>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<Unit>), () => new AT_SetGraphVariableHandler<Unit>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<eTeamTacticType>), () => new AT_SetGraphVariableHandler<eTeamTacticType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<AT_FoundFlashEx.ESearchTargetType>), () => new AT_SetGraphVariableHandler<AT_FoundFlashEx.ESearchTargetType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ECheckDefenderType>), () => new AT_SetGraphVariableHandler<ECheckDefenderType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EFlashTarget>), () => new AT_SetGraphVariableHandler<EFlashTarget>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ETokenTransferRole>), () => new AT_SetGraphVariableHandler<ETokenTransferRole>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ECellBuff>), () => new AT_SetGraphVariableHandler<ECellBuff>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ECellType>), () => new AT_SetGraphVariableHandler<ECellType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EChessTag>), () => new AT_SetGraphVariableHandler<EChessTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EBuffUIViewType>), () => new AT_SetGraphVariableHandler<EBuffUIViewType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EActionTag>), () => new AT_SetGraphVariableHandler<EActionTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<cfg.action.EActionType>), () => new AT_SetGraphVariableHandler<cfg.action.EActionType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EBPTag>), () => new AT_SetGraphVariableHandler<EBPTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EStateTag>), () => new AT_SetGraphVariableHandler<EStateTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ECharacterTag>), () => new AT_SetGraphVariableHandler<ECharacterTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<IPCharacterEnum>), () => new AT_SetGraphVariableHandler<IPCharacterEnum>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EExpression>), () => new AT_SetGraphVariableHandler<EExpression>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ENumericId>), () => new AT_SetGraphVariableHandler<ENumericId>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ENumericPart>), () => new AT_SetGraphVariableHandler<ENumericPart>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EValueAddType>), () => new AT_SetGraphVariableHandler<EValueAddType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EAgainstTag>), () => new AT_SetGraphVariableHandler<EAgainstTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EPSkillEvent>), () => new AT_SetGraphVariableHandler<EPSkillEvent>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EPSkillEventTag>), () => new AT_SetGraphVariableHandler<EPSkillEventTag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ECheckUnitTarget>), () => new AT_SetGraphVariableHandler<ECheckUnitTarget>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ENumericCmpType>), () => new AT_SetGraphVariableHandler<ENumericCmpType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EOwnerType>), () => new AT_SetGraphVariableHandler<EOwnerType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ERoundCheckType>), () => new AT_SetGraphVariableHandler<ERoundCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<CSubSkill>), () => new AT_SetGraphVariableHandler<CSubSkill>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EAttackDirType>), () => new AT_SetGraphVariableHandler<EAttackDirType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EAttackResult>), () => new AT_SetGraphVariableHandler<EAttackResult>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EAttackType>), () => new AT_SetGraphVariableHandler<EAttackType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EDodgeType>), () => new AT_SetGraphVariableHandler<EDodgeType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ETriggerTarget>), () => new AT_SetGraphVariableHandler<ETriggerTarget>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ETokenFlag>), () => new AT_SetGraphVariableHandler<ETokenFlag>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ETokenPartType>), () => new AT_SetGraphVariableHandler<ETokenPartType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<ETokenType>), () => new AT_SetGraphVariableHandler<ETokenType>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGraphVariable<EInputKey>), () => new AT_SetGraphVariableHandler<EInputKey>());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetGravity), () => new AT_SetGravityHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetHoldBreakDefense), () => new AT_SetHoldBreakDefenseHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetNextSkill), () => new AT_SetNextSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetNumeric), () => new AT_SetNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetPositionY), () => new AT_SetPositionYHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetPreModifyToken), () => new AT_SetPreModifyTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetPuppetFollow), () => new AT_SetPuppetFollowHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetPuppetShowState), () => new AT_SetPuppetShowStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetStateTag), () => new AT_SetStateTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SetTeamState), () => new AT_SetTeamStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ShowAgainstProgress), () => new AT_ShowAgainstProgressHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ShowSelf), () => new AT_ShowSelfHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ShowTeamEditor), () => new AT_ShowTeamEditorHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_StopMove), () => new AT_StopMoveHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_SwitchCharacterShow), () => new AT_SwitchCharacterShowHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_TimeScale), () => new AT_TimeScaleHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_TriggerPuppetEvent), () => new AT_TriggerPuppetEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_UpdateTacticUI), () => new AT_UpdateTacticUIHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_UseToken), () => new AT_UseTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(CLIP_AgainstRange), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_AgainstRangeHandler();
				}
				TraceRt.E0((308648301));
				goto IL_003a;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_ApexCheck), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_ApexCheckHandler();
				}
				TraceRt.E0((291989021));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_AttackEnd), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0032;
				IL_0032:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_AttackEndHandler();
				}
				TraceRt.E0((481501788));
				goto IL_0032;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_BatchScripts), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_BatchScriptsHandler();
				}
				TraceRt.E0((199883612));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_BattleEvent), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_BattleEventHandler();
				}
				TraceRt.E0((44036036));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_CantBreak), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_CantBreakHandler();
				}
				TraceRt.E0((504832833));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_CheckDefenderStateOnHit), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_CheckDefenderStateOnHitHandler();
				}
				TraceRt.E0((291496961));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_ClearHurtCollider), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0049;
				IL_0049:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_ClearHurtColliderHandler();
				}
				TraceRt.E0((ExprUtility.Multiply((-1109773933), (-627828112))));
				goto IL_0049;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_ConditionInput), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_ConditionInputHandler();
				}
				TraceRt.E0((301191806));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_ConditionalDerive), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0032;
				IL_0032:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_ConditionalDeriveHandler();
				}
				TraceRt.E0((53056600));
				goto IL_0032;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_ConditionalDeriveTemplate), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_ConditionalDeriveTemplateHandler();
				}
				TraceRt.E0((354023844));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_HitDelimiter), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_HitDelimiterHandler();
				}
				TraceRt.E0((439845366));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_HurtCollider), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_HurtColliderHandler();
				}
				TraceRt.E0((ExprUtility.Multiply((162422757), (703960879))));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_IgnoreFloat), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_IgnoreFloatHandler();
				}
				TraceRt.E0((0x4B683B1A ^ 1488921131));
				goto IL_0038;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_Immediately), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_ImmediatelyHandler();
				}
				TraceRt.E0((38784532));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_LogicCollider), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_LogicColliderHandler();
				}
				TraceRt.E0((266765253));
				goto IL_002f;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_LogicTimeScale), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_LogicTimeScaleHandler();
				}
				TraceRt.E0((ExprUtility.Multiply((-859380775), (110029718))));
				goto IL_0038;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_ModifySubSkillParam), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_ModifySubSkillParamHandler();
				}
				TraceRt.E0((ExprUtility.Add((2048745989), (-1859343219))));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_MotionWarp), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_MotionWarpHandler();
				}
				TraceRt.E0((49143976));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_MoveSkillTimeRange), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_MoveSkillTimeRangeHandler();
				}
				TraceRt.E0((ExprUtility.Xor((-2139174537), (-1699511325))));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnChangeInput), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0032;
				IL_0032:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnChangeInputHandler();
				}
				TraceRt.E0((348124559));
				goto IL_0032;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnColliderHit), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnColliderHitHandler();
				}
				TraceRt.E0((96681544));
				goto IL_0018;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnConditionTrue), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnConditionTrueHandler();
				}
				TraceRt.E0((211422292));
				goto IL_003a;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnGrounded), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnGroundedHandler();
				}
				TraceRt.E0((509078787));
				goto IL_0031;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnKeyInput), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnKeyInputHandler();
				}
				TraceRt.E0((384874442));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnKeyTemplateInput), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnKeyTemplateInputHandler();
				}
				TraceRt.E0((113115034));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnPuppetEvent), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnPuppetEventHandler();
				}
				TraceRt.E0((502142733));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_AttackHitPost>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_AttackHitPost>();
				}
				TraceRt.E0((301627120));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_DefenderHitState>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnTriggerEventHandler<Evt_DefenderHitState>();
				}
				TraceRt.E0((459648295));
				goto IL_003a;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_InitBattleFromTimeLine>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_InitBattleFromTimeLine>();
				}
				TraceRt.E0((526435825));
				goto IL_0018;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_IvokeAllPSkillFinish>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnTriggerEventHandler<Evt_IvokeAllPSkillFinish>();
				}
				TraceRt.E0((329558541 ^ 0x16F5E957));
				goto IL_0021;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_PSkillEvent>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_PSkillEvent>();
				}
				TraceRt.E0((393595447));
				goto IL_0031;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_PSkillInitEvent>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnTriggerEventHandler<Evt_PSkillInitEvent>();
				}
				TraceRt.E0((117183914));
				goto IL_003a;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_PSkillUnInitEvent>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_PSkillUnInitEvent>();
				}
				TraceRt.E0((351587643));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_PointEvent>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_PointEvent>();
				}
				TraceRt.E0((164563651));
				goto IL_0018;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_RoundScoreChange>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnTriggerEventHandler<Evt_RoundScoreChange>();
				}
				TraceRt.E0((482906830));
				goto IL_0038;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_TeamApChange>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_TeamApChange>();
				}
				TraceRt.E0((424261787));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_TeamHpChange>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnTriggerEventHandler<Evt_TeamHpChange>();
				}
				TraceRt.E0((224224064));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_TriggerAddPerform>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_TriggerAddPerform>();
				}
				TraceRt.E0((ExprUtility.Multiply((-1632878305), (394880715))));
				goto IL_0018;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_TriggerSpChapter>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnTriggerEventHandler<Evt_TriggerSpChapter>();
				}
				TraceRt.E0((117305077));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_UnitForceBackStageChange>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_OnTriggerEventHandler<Evt_UnitForceBackStageChange>();
				}
				TraceRt.E0((210002971));
				goto IL_0037;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_OnTriggerEvent<Evt_UnitGuardChange>), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_OnTriggerEventHandler<Evt_UnitGuardChange>();
				}
				TraceRt.E0((137134118));
				goto IL_003a;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_PauseEnemy), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_PauseEnemyHandler();
				}
				TraceRt.E0((243295010));
				goto IL_0018;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_PerformRange), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_PerformRangeHandler();
				}
				TraceRt.E0((0x28DB00E0 ^ 984740423));
				goto IL_0038;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_PerformTemplateRange), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_PerformTemplateRangeHandler();
				}
				TraceRt.E0((430999577));
				goto IL_002f;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_PlayAnimation), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_PlayAnimationHandler();
				}
				TraceRt.E0((158242818));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_PreCastDelayRange), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_PreCastDelayRangeHandler();
				}
				TraceRt.E0((0x25B232D7 ^ 975789859));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_RootMotion), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_RootMotionHandler();
				}
				TraceRt.E0((465249733));
				goto IL_0018;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_RootMotionRuler), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_RootMotionRulerHandler();
				}
				TraceRt.E0((123597));
				goto IL_0021;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_RoundEnd), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_RoundEndHandler();
				}
				TraceRt.E0((603475019 ^ 0x38C3E823));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_SetDodgeState), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_SetDodgeStateHandler();
				}
				TraceRt.E0((66159302));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_SetOnStageShowMode), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_SetOnStageShowModeHandler();
				}
				TraceRt.E0((ExprUtility.Multiply((1467810217), (-134841833))));
				goto IL_0018;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_SetWarpTargetOffset), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_SetWarpTargetOffsetHandler();
				}
				TraceRt.E0((255588685));
				goto IL_002f;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_SkillPoseRange), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_SkillPoseRangeHandler();
				}
				TraceRt.E0((277752065));
				goto IL_002f;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_SpChapter), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_SpChapterHandler();
				}
				TraceRt.E0((280438710));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_TriggerChangeDef), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_TriggerChangeDefHandler();
				}
				TraceRt.E0((532420013));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_TriggerPerformHurt), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_TriggerPerformHurtHandler();
				}
				TraceRt.E0((138409910));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_UnhitDerive), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_UnhitDeriveHandler();
				}
				TraceRt.E0((197701193));
				goto IL_0038;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_UniAttackBegin), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_UniAttackBeginHandler();
				}
				TraceRt.E0((ExprUtility.Xor((-522951496), (-248107225))));
				goto IL_0038;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_UniAttackEnd), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_UniAttackEndHandler();
				}
				TraceRt.E0((0x12201DFE ^ 335385483));
				goto IL_0040;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_UniHurt), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_UniHurtHandler();
				}
				TraceRt.E0((28502089));
				goto IL_0029;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_UnlcokDistanceLimit), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return new CLIP_UnlcokDistanceLimitHandler();
				}
				TraceRt.E0((ExprUtility.Add((994705838), (-835658729))));
				goto IL_0021;
			});
			FlowNodeHandlerRegistry.Register(typeof(CLIP_WaitDerive), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new CLIP_WaitDeriveHandler();
				}
				TraceRt.E0((445629408));
				goto IL_0037;
			});
			FlowNodeHandlerRegistry.Register(typeof(CT_ChangeOldAction), () => new CT_ChangeOldActionHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckBattleEnd), () => new CT_CheckBattleEndHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCD), () => new CT_CheckCDHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckFSMEvent), () => new CT_CheckFSMEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckFSMEventTemplate), () => new CT_CheckFSMEventTemplateHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckFSMLastState), () => new CT_CheckFSMLastStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckInDodge), () => new CT_CheckInDodgeHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckIsTeamCurMember), () => new CT_CheckIsTeamCurMemberHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckPerformResult), () => new CT_CheckPerformResultHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckPuppetStateTag), () => new CT_CheckPuppetStateTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckSameTeam), () => new CT_CheckSameTeamHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckTacticTag), () => new CT_CheckTacticTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckTokenFlag), () => new CT_CheckTokenFlagHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckVKeyTemplate), () => new CT_CheckVKeyTemplateHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckVirtualInput), () => new CT_CheckVirtualInputHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareGraphVariable<bool>), () => new CT_CompareGraphVariableHandler<bool>());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareGraphVariable<int>), () => new CT_CompareGraphVariableHandler<int>());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareGraphVariable<long>), () => new CT_CompareGraphVariableHandler<long>());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareGraphVariable<string>), () => new CT_CompareGraphVariableHandler<string>());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareGraphVariable<FP>), () => new CT_CompareGraphVariableHandler<FP>());
			FlowNodeHandlerRegistry.Register(typeof(CT_ExcludeFSMState), () => new CT_ExcludeFSMStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_Grounded), () => new CT_GroundedHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_HasPSkill), () => new CT_HasPSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_IsCurAttker), () => new CT_IsCurAttkerHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_RandomProbability), () => new CT_RandomProbabilityHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_SkillBreakLevel), () => new CT_SkillBreakLevelHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddAtkModify), () => new GS_AddAtkModifyHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddBuff), () => new GS_AddBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddCharacterHpLock), () => new GS_AddCharacterHpLockHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddDamageShare), () => new GS_AddDamageShareHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddDefaultBuffView), () => new GS_AddDefaultBuffViewHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddExecute), () => new GS_AddExecuteHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddMaxGuard), () => new GS_AddMaxGuardHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddMaxHp), () => new GS_AddMaxHpHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddMaxPP), () => new GS_AddMaxPPHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AddNumeric), () => new GS_AddNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_AdjustAtk), () => new GS_AdjustAtkHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_BackgroundSkillEffect), () => new GS_BackgroundSkillEffectHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_BoardCheckLinkedLvUp), () => new GS_BoardCheckLinkedLvUpHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_BoardGetLinkedInfo), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new GS_BoardGetLinkedInfoHandler();
				}
				TraceRt.E0((106614181));
				goto IL_0037;
			});
			FlowNodeHandlerRegistry.Register(typeof(GS_BreakSubSkillConfig), () => new GS_BreakSubSkillConfigHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ChangeEnemyNextAgainstMember), () => new GS_ChangeEnemyNextAgainstMemberHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CharacterIdEqual), () => new GS_CharacterIdEqualHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CharacterTeamPosition), () => new GS_CharacterTeamPositionHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ChargeSkill), () => new GS_ChargeSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CheckAPConsumed), () => new GS_CheckAPConsumedHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CheckAdvantageNumeric), () => new GS_CheckAdvantageNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CheckChangeMemberCombo), () => new GS_CheckChangeMemberComboHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CheckStaleToken), () => new GS_CheckStaleTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CheckTokenFlag), () => new GS_CheckTokenFlagHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ClearMana), () => new GS_ClearManaHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ComboCount), () => new GS_ComboCountHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ConsumeComboValue), () => new GS_ConsumeComboValueHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ConsumeMana), () => new GS_ConsumeManaHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ConsumePP), () => new GS_ConsumePPHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ContinuousSkillEffect), () => new GS_ContinuousSkillEffectHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_CountAPConsumed), () => new GS_CountAPConsumedHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_DebugHpPercent), () => new GS_DebugHpPercentHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_DefaultAPCharge), () => new GS_DefaultAPChargeHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_EnableTrigger), () => new GS_EnableTriggerHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_EnableTriggerGroup), () => new GS_EnableTriggerGroupHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_EnemyCanBeCounter), () => new GS_EnemyCanBeCounterHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_FillCurrentAP), () => new GS_FillCurrentAPHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ForbidCharacterOnStage), () => new GS_ForbidCharacterOnStageHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetActionToken), () => new GS_GetActionTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetAgainstResult), () => new GS_GetAgainstResultHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetBuffSlot), () => new GS_GetBuffSlotHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetCurTurnAttacker), () => new GS_GetCurTurnAttackerHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetEnemy), () => new GS_GetEnemyHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetExecutantInfo), () => new GS_GetExecutantInfoHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetFSMState), () => new GS_GetFSMStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetGameTime), () => new GS_GetGameTimeHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetIPCharacter), () => new GS_GetIPCharacterHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetIPCharacterEnum), () => new GS_GetIPCharacterEnumHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetRoundNum), () => new GS_GetRoundNumHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_GetTeamList), () => new GS_GetTeamListHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_Grounded), () => new GS_GroundedHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_HitCount), () => new GS_HitCountHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_IsChangeMemberIPCharacter), () => new GS_IsChangeMemberIPCharacterHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_IsEnemy), () => new GS_IsEnemyHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_IsFakeScript), () => new GS_IsFakeScriptHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_IsGraphOwner), () => new GS_IsGraphOwnerHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_LimitedExecutor), () => new GS_LimitedExecutorHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ListenHp), () => new GS_ListenHpHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ListenIsSupport), () => new GS_ListenIsSupportHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ListenToken), () => new GS_ListenTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_Log), () => new GS_LogHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_MainIdEqual), () => new GS_MainIdEqualHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ManualCondition), () => new GS_ManualConditionHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ModifyAPMax), () => new GS_ModifyAPMaxHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ModifyAssistTypeMemberNumeric), () => new GS_ModifyAssistTypeMemberNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ModifyAtk), () => new GS_ModifyAtkHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ModifyAttrByName), () => new GS_ModifyAttrByNameHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ModifyNumericByName), () => new GS_ModifyNumericByNameHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ModifyTokenMax), () => new GS_ModifyTokenMaxHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_NaluluPuppetAtk), () => new GS_NaluluPuppetAtkHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_NaluluPuppetDisappear), () => new GS_NaluluPuppetDisappearHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_NaluluSetPuppetFollow), () => new GS_NaluluSetPuppetFollowHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_OnAPConsumed), () => new GS_OnAPConsumedHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_OnAttack), () => new GS_OnAttackHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_OnCharacterOnStage), () => new GS_OnCharacterOnStageHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_OnTokenUsed), () => new GS_OnTokenUsedHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_OnTurn), () => new GS_OnTurnHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_OnlyAdjacentOneChar), () => new GS_OnlyAdjacentOneCharHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_OnlyAdjacentToOne), () => new GS_OnlyAdjacentToOneHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_PauseFSM), () => new GS_PauseFSMHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_PlaySkillEffect), () => new GS_PlaySkillEffectHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_PlayTimeline), () => new GS_PlayTimelineHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_PrintTeamHpPercent), () => new GS_PrintTeamHpPercentHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ProtectTokenBuff), () => new GS_ProtectTokenBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RandAndCd), () => new GS_RandAndCdHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RecordSkillUse), () => new GS_RecordSkillUseHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RecoverMana), () => new GS_RecoverManaHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RecoverPP), () => new GS_RecoverPPHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RefundTokenOnUse), () => new GS_RefundTokenOnUseHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RemoveCurBuff), () => new GS_RemoveCurBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RemoveCurFeature), () => new GS_RemoveCurFeatureHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_RotateCharacter), () => new GS_RotateCharacterHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SceneHaloTrigger), () => new GS_SceneHaloTriggerHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SceneTaskTrigger), () => new GS_SceneTaskTriggerHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SceneTeamScore), () => new GS_SceneTeamScoreHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SceneTeamVictory), () => new GS_SceneTeamVictoryHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SceneVictorySettle), () => new GS_SceneVictorySettleHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SelectDodge), () => new GS_SelectDodgeHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SendRoundScoreEvent), () => new GS_SendRoundScoreEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SetChangeDef), () => new GS_SetChangeDefHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SetFSMParam), () => new GS_SetFSMParamHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SetNumeric), () => new GS_SetNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SetTokenState), () => new GS_SetTokenStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ShowChangeDefSkillTips), () => new GS_ShowChangeDefSkillTipsHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_ShowStrategySkillTips), () => new GS_ShowStrategySkillTipsHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillBlockPreLogic), () => new GS_SkillBlockPreLogicHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillBodyTypeCheck), () => new GS_SkillBodyTypeCheckHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillBreakDefensePreLogic), () => new GS_SkillBreakDefensePreLogicHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillEffectListen), () => new GS_SkillEffectListenHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillGetBlockDir), () => new GS_SkillGetBlockDirHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillHitBranchLogic), () => new GS_SkillHitBranchLogicHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillLockAttackRight), () => new GS_SkillLockAttackRightHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillRandRemoveCommonToken), () => new GS_SkillRandRemoveCommonTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillRemoveBothLeopardRate), () => new GS_SkillRemoveBothLeopardRateHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillRemoveCommonToken), () => new GS_SkillRemoveCommonTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SkillThrowCheck), () => new GS_SkillThrowCheckHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_StartCD), () => new GS_StartCDHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_StartStory), () => new GS_StartStoryHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_StatAPConsumed), () => new GS_StatAPConsumedHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_SuppressTokenBuff), () => new GS_SuppressTokenBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TacticEffect), () => new GS_TacticEffectHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TacticInit), () => new GS_TacticInitHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TacticStop), () => new GS_TacticStopHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TacticTriggerFail), () => new GS_TacticTriggerFailHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TacticTriggerSuccess), () => new GS_TacticTriggerSuccessHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TakeGuardDamage), () => new GS_TakeGuardDamageHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_Timer), () => new GS_TimerHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TryUseSkill), () => new GS_TryUseSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TryUseSkillCharge), () => new GS_TryUseSkillChargeHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_TurnCD), () => new GS_TurnCDHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_Wait), () => new GS_WaitHandler());
			FlowNodeHandlerRegistry.Register(typeof(GS_WaitEx), () => new GS_WaitExHandler());
			FlowNodeHandlerRegistry.Register(typeof(InputKey), () =>
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return new InputKeyHandler();
				}
				TraceRt.E0((ExprUtility.Add((345361879), (150034717))));
				goto IL_0020;
			});
			FlowNodeHandlerRegistry.Register(typeof(InputMoveTo), () => new InputMoveToHandler());
			FlowNodeHandlerRegistry.Register(typeof(InputSkill), () => new InputSkillHandler());
			FlowNodeHandlerRegistry.Register(typeof(RandomProt), () => new RandomProtHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchBonusSceneId), () => new SwitchBonusSceneIdHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchByBuffLevel), () => new SwitchByBuffLevelHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchChangeExitType), () => new SwitchChangeExitTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchChangeSkillID), () => new SwitchChangeSkillIDHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchCurExecutant), () => new SwitchCurExecutantHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchEnemyHasMemberChange), () => new SwitchEnemyHasMemberChangeHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchHasMemberChange), () => new SwitchHasMemberChangeHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchLastColliderResult), () => new SwitchLastColliderResultHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchMoveType), () => new SwitchMoveTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchPerfromID), () => new SwitchPerfromIDHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchPerfromResult), () => new SwitchPerfromResultHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchPoseDirection), () => new SwitchPoseDirectionHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchProbabilityCustom), () => new SwitchProbabilityCustomHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchRandResult), () => new SwitchRandResultHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchSkillRandResult), () => new SwitchSkillRandResultHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchSpChapterID), () => new SwitchSpChapterIDHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchStateTag), () => new SwitchStateTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchTeamIdx), () => new SwitchTeamIdxHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchTokenType), () => new SwitchTokenTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchTurnSkillType), () => new SwitchTurnSkillTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(SwitchUnitStyle), () => new SwitchUnitStyleHandler());
			FlowNodeHandlerRegistry.Register(typeof(TG_OnHit), () => new TG_OnHitHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_AddForceVelocity), () => new TS_AddForceVelocityHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_AddRoundSource), () => new TS_AddRoundSourceHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_AddTemporaryInput), () => new TS_AddTemporaryInputHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_AddToken), () => new TS_AddTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_CheckAgainstTag), () => new TS_CheckAgainstTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_CheckCounterAgainstTag), () => new TS_CheckCounterAgainstTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ClearTargets), () => new TS_ClearTargetsHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_CompareNumeric), () => new TS_CompareNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ConditionTask), () => new TS_ConditionTaskHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ConditionTaskEx), () => new TS_ConditionTaskExHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_DestroyUnit), () => new TS_DestroyUnitHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_EnterState), () => new TS_EnterStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_FlashRootMotion), () => new TS_FlashRootMotionHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetAlias), () => new TS_GetAliasHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetAttackInfo), () => new TS_GetAttackInfoHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetBreakDefenseStatus), () => new TS_GetBreakDefenseStatusHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetCharacterId), () => new TS_GetCharacterIdHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetCurrentSubSkillConfig), () => new TS_GetCurrentSubSkillConfigHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetCurrentVelocity), () => new TS_GetCurrentVelocityHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetExpressionResult), () => new TS_GetExpressionResultHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetInputValue), () => new TS_GetInputValueHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetMemberList), () => new TS_GetMemberListHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetNumeric), () => new TS_GetNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetNumericPart), () => new TS_GetNumericPartHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetNumericValue), () => new TS_GetNumericValueExHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetOtherTeamMainMember), () => new TS_GetOtherTeamMainMemberHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetOwnerTeam), () => new TS_GetOwnerTeamHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetPreviousFSMStateTag), () => new TS_GetPreviousFSMStateTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetRoundSource), () => new TS_GetRoundSourceHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetSkillIDByActionType), () => new TS_GetSkillIDByActionTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetSkillIDByHitVKey), () => new TS_GetSkillIDByHitVKeyHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetSkillIDByVKey), () => new TS_GetSkillIDByVKeyHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<BattleLogTag>), () => new TS_GetTargetSkillVarHandler<BattleLogTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<Entity>), () => new TS_GetTargetSkillVarHandler<Entity>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<Flow>), () => new TS_GetTargetSkillVarHandler<Flow>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<BehaviourTree.DerivedSerializationData>), () => new TS_GetTargetSkillVarHandler<BehaviourTree.DerivedSerializationData>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<bool>), () => new TS_GetTargetSkillVarHandler<bool>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<int>), () => new TS_GetTargetSkillVarHandler<int>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<long>), () => new TS_GetTargetSkillVarHandler<long>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<object>), () => new TS_GetTargetSkillVarHandler<object>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<string>), () => new TS_GetTargetSkillVarHandler<string>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<FP>), () => new TS_GetTargetSkillVarHandler<FP>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<TSQuaternion>), () => new TS_GetTargetSkillVarHandler<TSQuaternion>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<TSRect>), () => new TS_GetTargetSkillVarHandler<TSRect>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<TSVector2>), () => new TS_GetTargetSkillVarHandler<TSVector2>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<TSVector4>), () => new TS_GetTargetSkillVarHandler<TSVector4>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<TSVector>), () => new TS_GetTargetSkillVarHandler<TSVector>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<AnimationCurve>), () => new TS_GetTargetSkillVarHandler<AnimationCurve>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<GameObject>), () => new TS_GetTargetSkillVarHandler<GameObject>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<CT_CheckChess.CheckTagType>), () => new TS_GetTargetSkillVarHandler<CT_CheckChess.CheckTagType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<BattleSkillType>), () => new TS_GetTargetSkillVarHandler<BattleSkillType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<DetailBoard>), () => new TS_GetTargetSkillVarHandler<DetailBoard>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<DetailChess>), () => new TS_GetTargetSkillVarHandler<DetailChess>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EBreakDefenseStatus>), () => new TS_GetTargetSkillVarHandler<EBreakDefenseStatus>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EBuffValueState>), () => new TS_GetTargetSkillVarHandler<EBuffValueState>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EBuffViewState>), () => new TS_GetTargetSkillVarHandler<EBuffViewState>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EColliderCheckType>), () => new TS_GetTargetSkillVarHandler<EColliderCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EDamageShareMode>), () => new TS_GetTargetSkillVarHandler<EDamageShareMode>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EOpStage>), () => new TS_GetTargetSkillVarHandler<EOpStage>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EPreBattleState>), () => new TS_GetTargetSkillVarHandler<EPreBattleState>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EPuppetFollowMode>), () => new TS_GetTargetSkillVarHandler<EPuppetFollowMode>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EUIEvent>), () => new TS_GetTargetSkillVarHandler<EUIEvent>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<SerializableUnit>), () => new TS_GetTargetSkillVarHandler<SerializableUnit>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<SimpleBuff>), () => new TS_GetTargetSkillVarHandler<SimpleBuff>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<StoryVariable>), () => new TS_GetTargetSkillVarHandler<StoryVariable>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<TeamEntity>), () => new TS_GetTargetSkillVarHandler<TeamEntity>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<Unit>), () => new TS_GetTargetSkillVarHandler<Unit>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<eTeamTacticType>), () => new TS_GetTargetSkillVarHandler<eTeamTacticType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<AT_FoundFlashEx.ESearchTargetType>), () => new TS_GetTargetSkillVarHandler<AT_FoundFlashEx.ESearchTargetType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ECheckDefenderType>), () => new TS_GetTargetSkillVarHandler<ECheckDefenderType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EFlashTarget>), () => new TS_GetTargetSkillVarHandler<EFlashTarget>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ETokenTransferRole>), () => new TS_GetTargetSkillVarHandler<ETokenTransferRole>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ECellBuff>), () => new TS_GetTargetSkillVarHandler<ECellBuff>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ECellType>), () => new TS_GetTargetSkillVarHandler<ECellType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EChessTag>), () => new TS_GetTargetSkillVarHandler<EChessTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EBuffUIViewType>), () => new TS_GetTargetSkillVarHandler<EBuffUIViewType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EActionTag>), () => new TS_GetTargetSkillVarHandler<EActionTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<cfg.action.EActionType>), () => new TS_GetTargetSkillVarHandler<cfg.action.EActionType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EBPTag>), () => new TS_GetTargetSkillVarHandler<EBPTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EStateTag>), () => new TS_GetTargetSkillVarHandler<EStateTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ECharacterTag>), () => new TS_GetTargetSkillVarHandler<ECharacterTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<IPCharacterEnum>), () => new TS_GetTargetSkillVarHandler<IPCharacterEnum>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EExpression>), () => new TS_GetTargetSkillVarHandler<EExpression>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ENumericId>), () => new TS_GetTargetSkillVarHandler<ENumericId>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ENumericPart>), () => new TS_GetTargetSkillVarHandler<ENumericPart>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EValueAddType>), () => new TS_GetTargetSkillVarHandler<EValueAddType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EAgainstTag>), () => new TS_GetTargetSkillVarHandler<EAgainstTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EPSkillEvent>), () => new TS_GetTargetSkillVarHandler<EPSkillEvent>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EPSkillEventTag>), () => new TS_GetTargetSkillVarHandler<EPSkillEventTag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ECheckUnitTarget>), () => new TS_GetTargetSkillVarHandler<ECheckUnitTarget>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ENumericCmpType>), () => new TS_GetTargetSkillVarHandler<ENumericCmpType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EOwnerType>), () => new TS_GetTargetSkillVarHandler<EOwnerType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ERoundCheckType>), () => new TS_GetTargetSkillVarHandler<ERoundCheckType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<CSubSkill>), () => new TS_GetTargetSkillVarHandler<CSubSkill>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EAttackDirType>), () => new TS_GetTargetSkillVarHandler<EAttackDirType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EAttackResult>), () => new TS_GetTargetSkillVarHandler<EAttackResult>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EAttackType>), () => new TS_GetTargetSkillVarHandler<EAttackType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EDodgeType>), () => new TS_GetTargetSkillVarHandler<EDodgeType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ETriggerTarget>), () => new TS_GetTargetSkillVarHandler<ETriggerTarget>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ETokenFlag>), () => new TS_GetTargetSkillVarHandler<ETokenFlag>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ETokenPartType>), () => new TS_GetTargetSkillVarHandler<ETokenPartType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<ETokenType>), () => new TS_GetTargetSkillVarHandler<ETokenType>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTargetSkillVar<EInputKey>), () => new TS_GetTargetSkillVarHandler<EInputKey>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTeamChangeMember), () => new TS_GetTeamChangeMemberHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetTokenValue), () => new TS_GetTokenValueHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetUnitAdvantageNumeric), () => new TS_GetUnitAdvantageNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetUnitBlackboard<object>), () => new TS_GetUnitBlackboardHandler<object>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetUnitBlackboard<FP>), () => new TS_GetUnitBlackboardHandler<FP>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetUnitBlackboard<TSVector>), () => new TS_GetUnitBlackboardHandler<TSVector>());
			FlowNodeHandlerRegistry.Register(typeof(TS_GetUnitSpecificNumeric), () => new TS_GetUnitSpecificNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_HealGuard), () => new TS_HealGuardHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_HealHp), () => new TS_HealHpHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ModifyNumeric), () => new TS_ModifyNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_ModifyToken), () => new TS_ModifyTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_RandomClearCharacterToken), () => new TS_RandomClearCharacterTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_RegisterPerform), () => new TS_RegisterPerformHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetAgainstWinPriority), () => new TS_SetAgainstWinPriorityHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetPreModifyToken), () => new TS_SetPreModifyTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetSkillCostCharge), () => new TS_SetSkillCostChargeHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetTacticCalcType), () => new TS_SetTacticCalcTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetTargetVelocity), () => new TS_SetTargetVelocityHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetUnitBlackboard<object>), () => new TS_SetUnitBlackboardHandler<object>());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetUnitBlackboard<FP>), () => new TS_SetUnitBlackboardHandler<FP>());
			FlowNodeHandlerRegistry.Register(typeof(TS_SetUnitBlackboard<TSVector>), () => new TS_SetUnitBlackboardHandler<TSVector>());
			FlowNodeHandlerRegistry.Register(typeof(TS_SilenceEffect), () => new TS_SilenceEffectHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SimpleTask), () => new TS_SimpleTaskHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SimpleTaskEx), () => new TS_SimpleTaskExHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SwitchFSMEvent), () => new TS_SwitchFSMEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_SwitchInput), () => new TS_SwitchInputHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_TransferToken), () => new TS_TransferTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_TriggerAgainst), () => new TS_TriggerAgainstHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_TriggerSkillPerform), () => new TS_TriggerSkillPerformHandler());
			FlowNodeHandlerRegistry.Register(typeof(TS_UseToken), () => new TS_UseTokenHandler());
			FlowNodeHandlerRegistry.Register(typeof(WaitBeHurt), () => new WaitBeHurtHandler());
			FlowNodeHandlerRegistry.Register(typeof(WaitMoveStart), () => new WaitMoveStartHandler());
			FlowNodeHandlerRegistry.Register(typeof(WaitPerformStart), () => new WaitPerformStartHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AddBoardStarByCharacterCount), () => new AT_AddBoardStarByCharacterCountHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AddBuff), () => new AT_AddBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AddStarByCharacterRange), () => new AT_AddStarByCharacterRangeHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AddStarBySpecialSlot), () => new AT_AddStarBySpecialSlotHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AddTeamHpByBoardStar), () => new AT_AddTeamHpByBoardStarHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_AttackDamage), () => new AT_AttackDamageHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_BattlePointVfx), () => new AT_BattlePointVfxHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ChangeChessNumMultiple), () => new AT_ChangeChessNumMultipleHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ChangeOldMemberSlot), () => new AT_ChangeOldMemberSlotHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_FeatureAddStar), () => new AT_FeatureAddStarHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_FeatureAddStarInterval), () => new AT_FeatureAddStarIntervalHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_FirePointEvent), () => new AT_FirePointEventHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ForceAddAp), () => new AT_ForceAddApHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_ForceUseAp), () => new AT_ForceUseApHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_NumericFormulaCalc), () => new AT_NumericFormulaCalcHandler());
			FlowNodeHandlerRegistry.Register(typeof(AT_RemoveBuff), () => new AT_RemoveBuffHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckAnyTeamApZero), () => new CT_CheckAnyTeamApZeroHandler());
			FlowNodeHandlerRegistry.Register(typeof(cfg.script.CT_CheckBattleEnd), () => new CT_CCheckBattleEndHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckBoardLogic), () => new CT_CheckBoardLogicHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckBoardTotalStar), () => new CT_CheckBoardTotalStarHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckBuffCellAllUnlock), () => new CT_CheckBuffCellAllUnlockHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckBuffCharacterCnt), () => new CT_CheckBuffCharacterCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckBuffChessValueCheck), () => new CT_CheckBuffChessValueCheckHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCharacterArea), () => new CT_CheckCharacterAreaHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCharacterAttr), () => new CT_CheckCharacterAttrHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCharacterChessCnt), () => new CT_CheckCharacterChessCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCharacterChessNumeric), () => new CT_CheckCharacterChessNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCharacterMaxOrMin), () => new CT_CheckCharacterMaxOrMinHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCharacterRangeChessCnt), () => new CT_CheckCharacterRangeChessCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckChessBuffCell), () => new CT_CheckChessBuffCellHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckChessCnt), () => new CT_CheckChessCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckChessLevel), () => new CT_CheckChessLevelHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckChessTag), () => new CT_CheckChessTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckCurMemberConfigID), () => new CT_CheckCurMemberConfigIDHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckEnemyCurMemberConfigID), () => new CT_CheckEnemyCurMemberConfigIDHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckEventState), () => new CT_CheckEventStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckExecutant), () => new CT_CheckExecutantHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckFeatureActivated), () => new CT_CheckFeatureActivatedHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckFirstAttack), () => new CT_CheckFirstAttackHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckLinkCharacterAttr), () => new CT_CheckLinkCharacterAttrHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckPerform), () => new CT_CheckPerformHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckPuppetShowState), () => new CT_CheckPuppetShowStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckRange), () => new CT_CheckRangeHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckRecovery), () => new CT_CheckRecoveryHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckRound), () => new CT_CheckRoundHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckRoundFirstTurn), () => new CT_CheckRoundFirstTurnHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckRoundSceneFeature), () => new CT_CheckRoundSceneFeatureHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckRoundStart), () => new CT_CheckRoundStartHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckSpChapter), () => new CT_CheckSpChapterHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckSpChapterTurnNum), () => new CT_CheckSpChapterTurnNumHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckState), () => new CT_CheckStateHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckTeamMemberCnt), () => new CT_CheckTeamMemberCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckTeamPerception), () => new CT_CheckTeamPerceptionHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckTurnCnt), () => new CT_CheckTurnCntHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CheckVkeyInput), () => new CT_CheckVkeyInputHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareExpression), () => new CT_CompareExpressionHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareNumeric), () => new CT_CompareNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareTeamMemberNum), () => new CT_CompareTeamMemberNumHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareTeamMemberNumericByIdx), () => new CT_CompareTeamMemberNumericByIdxHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareTeamMemberNumericByVType), () => new CT_CompareTeamMemberNumericByVTypeHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_CompareTwoNumeric), () => new CT_CompareTwoNumericHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_IsCharacterActive), () => new CT_IsCharacterActiveHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_LastBeHitSkillTag), () => new CT_LastBeHitSkillTagHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_LastTurnPerform), () => new CT_LastTurnPerformHandler());
			FlowNodeHandlerRegistry.Register(typeof(CT_OnAir), () => new CT_OnAirHandler());
		}
	}
}
