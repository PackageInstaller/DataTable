namespace CustomGamePlay;

public class Template_Gen_Initer_Register__
{
	public static void RegisterComponents(GenerateTemplateLibrary translator)
	{
		translator.DelayWrapLoader(typeof(AngryProgress), () => new AngryProgress());
		translator.DelayWrapLoader(typeof(BurstFireProgress), () => new BurstFireProgress());
		translator.DelayWrapLoader(typeof(ColorProgress), () => new ColorProgress());
		translator.DelayWrapLoader(typeof(StunProgress), () => new StunProgress());
		translator.DelayWrapLoader(typeof(WeaponEnergyBuffProgress), () => new WeaponEnergyBuffProgress());
		translator.DelayWrapLoader(typeof(WeaponOverheatProgress), () => new WeaponOverheatProgress());
		translator.DelayWrapLoader(typeof(WeaponSpinUpProgress), () => new WeaponSpinUpProgress());
		translator.DelayWrapLoader(typeof(AccumulateEnergyAction), () => new AccumulateEnergyAction());
		translator.DelayWrapLoader(typeof(AccumulateEnergyByDamageAction), () => new AccumulateEnergyByDamageAction());
		translator.DelayWrapLoader(typeof(ActiveAbilityAction), () => new ActiveAbilityAction());
		translator.DelayWrapLoader(typeof(AddBuffAction), () => new AddBuffAction());
		translator.DelayWrapLoader(typeof(AddOrRemovePassiveByDamageAction), () => new AddOrRemovePassiveByDamageAction());
		translator.DelayWrapLoader(typeof(AddPassiveSkillAction), () => new AddPassiveSkillAction());
		translator.DelayWrapLoader(typeof(AddPassiveSkillGroupAction), () => new AddPassiveSkillGroupAction());
		translator.DelayWrapLoader(typeof(ApplyDamageAction), () => new ApplyDamageAction());
		translator.DelayWrapLoader(typeof(ApplyHealAction), () => new ApplyHealAction());
		translator.DelayWrapLoader(typeof(ApplyProcedureAction), () => new ApplyProcedureAction());
		translator.DelayWrapLoader(typeof(ApplyVelocityAction), () => new ApplyVelocityAction());
		translator.DelayWrapLoader(typeof(ChangeBuffModifyNumAction), () => new ChangeBuffModifyNumAction());
		translator.DelayWrapLoader(typeof(ChangeMainWeaponCarriedClipAction), () => new ChangeMainWeaponCarriedClipAction());
		translator.DelayWrapLoader(typeof(ChangeMainWeaponClipAction), () => new ChangeMainWeaponClipAction());
		translator.DelayWrapLoader(typeof(ChangePassiveRemoveStackTypeAction), () => new ChangePassiveRemoveStackTypeAction());
		translator.DelayWrapLoader(typeof(ChangePassiveTickTimeAction), () => new ChangePassiveTickTimeAction());
		translator.DelayWrapLoader(typeof(ChangePassiveTriggerRateAction), () => new ChangePassiveTriggerRateAction());
		translator.DelayWrapLoader(typeof(CreateAoeOnPositionAction), () => new CreateAoeOnPositionAction());
		translator.DelayWrapLoader(typeof(CreateBulletOnPositionAction), () => new CreateBulletOnPositionAction());
		translator.DelayWrapLoader(typeof(CreateMinionOnPositionAction), () => new CreateMinionOnPositionAction());
		translator.DelayWrapLoader(typeof(CreateObstacleItemOnPositionAction), () => new CreateObstacleItemOnPositionAction());
		translator.DelayWrapLoader(typeof(DestroyAoeSkillAction), () => new DestroyAoeSkillAction());
		translator.DelayWrapLoader(typeof(DetectedEnemyAction), () => new DetectedEnemyAction());
		translator.DelayWrapLoader(typeof(ExecuteKillAction), () => new ExecuteKillAction());
		translator.DelayWrapLoader(typeof(ForcePassiveEnterCDAction), () => new ForcePassiveEnterCDAction());
		translator.DelayWrapLoader(typeof(LoseHealthAction), () => new LoseHealthAction());
		translator.DelayWrapLoader(typeof(MakeDamageOrHealWithDamageAction), () => new MakeDamageOrHealWithDamageAction());
		translator.DelayWrapLoader(typeof(MakeDamageOrHealWithTargetPassiveAction), () => new MakeDamageOrHealWithTargetPassiveAction());
		translator.DelayWrapLoader(typeof(ModifyAbilityCdAction), () => new ModifyAbilityCdAction());
		translator.DelayWrapLoader(typeof(ModifyAbilityUseCountAction), () => new ModifyAbilityUseCountAction());
		translator.DelayWrapLoader(typeof(ModifyBulletBehaviorIDAction), () => new ModifyBulletBehaviorIDAction());
		translator.DelayWrapLoader(typeof(ModifyCurrentDamageAction), () => new ModifyCurrentDamageAction());
		translator.DelayWrapLoader(typeof(ModifyCurrentDamageTagAction), () => new ModifyCurrentDamageTagAction());
		translator.DelayWrapLoader(typeof(ModifyInstantFireBehaviorIDAction), () => new ModifyInstantFireBehaviorIDAction());
		translator.DelayWrapLoader(typeof(ModifyWeaponBulletIdAction), () => new ModifyWeaponBulletIdAction());
		translator.DelayWrapLoader(typeof(PlayAudioAction), () => new PlayAudioAction());
		translator.DelayWrapLoader(typeof(RecommendAbilityAction), () => new RecommendAbilityAction());
		translator.DelayWrapLoader(typeof(RecoverHealthAction), () => new RecoverHealthAction());
		translator.DelayWrapLoader(typeof(RefreshPassiveDurationAction), () => new RefreshPassiveDurationAction());
		translator.DelayWrapLoader(typeof(RemovePassiveSkillAction), () => new RemovePassiveSkillAction());
		translator.DelayWrapLoader(typeof(RemovePassiveSkillGroupAction), () => new RemovePassiveSkillGroupAction());
		translator.DelayWrapLoader(typeof(SkillDominateWeaponAction), () => new SkillDominateWeaponAction());
		translator.DelayWrapLoader(typeof(StealHpAction), () => new StealHpAction());
		translator.DelayWrapLoader(typeof(LaserNormalCheckBehavior), () => new LaserNormalCheckBehavior());
		translator.DelayWrapLoader(typeof(LaserTickApplyDamageBehavior), () => new LaserTickApplyDamageBehavior());
		translator.DelayWrapLoader(typeof(AoeApplyProcedureMoveBehavior), () => new AoeApplyProcedureMoveBehavior());
		translator.DelayWrapLoader(typeof(AoeApplyRangeDamageBehavior), () => new AoeApplyRangeDamageBehavior());
		translator.DelayWrapLoader(typeof(AoeApplyVelocityBehavior), () => new AoeApplyVelocityBehavior());
		translator.DelayWrapLoader(typeof(AoeChangeSizeBehavior), () => new AoeChangeSizeBehavior());
		translator.DelayWrapLoader(typeof(AoeCreateAoeBehavior), () => new AoeCreateAoeBehavior());
		translator.DelayWrapLoader(typeof(AoeDestroySelfBehavior), () => new AoeDestroySelfBehavior());
		translator.DelayWrapLoader(typeof(AoeCheckCenterDistance), () => new AoeCheckCenterDistance());
		translator.DelayWrapLoader(typeof(AoeCheckModelRadius), () => new AoeCheckModelRadius());
		translator.DelayWrapLoader(typeof(AoeCheckModelRadiusCone), () => new AoeCheckModelRadiusCone());
		translator.DelayWrapLoader(typeof(AoeCheckModelRadiusWithLayer), () => new AoeCheckModelRadiusWithLayer());
		translator.DelayWrapLoader(typeof(AoeCheckModelRadiusWithTag), () => new AoeCheckModelRadiusWithTag());
		translator.DelayWrapLoader(typeof(AoeCheckTargetFilter), () => new AoeCheckTargetFilter());
		translator.DelayWrapLoader(typeof(AoePlaneWaveDetection), () => new AoePlaneWaveDetection());
		translator.DelayWrapLoader(typeof(AoeFollowTarget), () => new AoeFollowTarget());
		translator.DelayWrapLoader(typeof(AoeMoveForward), () => new AoeMoveForward());
		translator.DelayWrapLoader(typeof(BulletNormalCheck), () => new BulletNormalCheck());
		translator.DelayWrapLoader(typeof(BulletNormalCheckWithIgnoreTag), () => new BulletNormalCheckWithIgnoreTag());
		translator.DelayWrapLoader(typeof(BulletAttachTween), () => new BulletAttachTween());
		translator.DelayWrapLoader(typeof(BulletBezierTweenV2), () => new BulletBezierTweenV2());
		translator.DelayWrapLoader(typeof(BulletConvoluteTween), () => new BulletConvoluteTween());
		translator.DelayWrapLoader(typeof(BulletDapTween), () => new BulletDapTween());
		translator.DelayWrapLoader(typeof(BulletMoveForward), () => new BulletMoveForward());
		translator.DelayWrapLoader(typeof(BulletPenetrateTween), () => new BulletPenetrateTween());
		translator.DelayWrapLoader(typeof(BulletPierceTween), () => new BulletPierceTween());
		translator.DelayWrapLoader(typeof(BulletReboundTween), () => new BulletReboundTween());
		translator.DelayWrapLoader(typeof(BulletRotationTween), () => new BulletRotationTween());
		translator.DelayWrapLoader(typeof(BulletSimulateGravityTween), () => new BulletSimulateGravityTween());
		translator.DelayWrapLoader(typeof(BulletTargetFilterTween), () => new BulletTargetFilterTween());
		translator.DelayWrapLoader(typeof(BulletTraceCurveTween), () => new BulletTraceCurveTween());
		translator.DelayWrapLoader(typeof(BulletTraceTween), () => new BulletTraceTween());
		translator.DelayWrapLoader(typeof(BulletApplyDamageBehavior), () => new BulletApplyDamageBehavior());
		translator.DelayWrapLoader(typeof(BulletApplyPassiveBehavior), () => new BulletApplyPassiveBehavior());
		translator.DelayWrapLoader(typeof(BulletApplyProcedureMoveBehavior), () => new BulletApplyProcedureMoveBehavior());
		translator.DelayWrapLoader(typeof(BulletApplyVelocityBehavior), () => new BulletApplyVelocityBehavior());
		translator.DelayWrapLoader(typeof(BulletCreateAoeBehavior), () => new BulletCreateAoeBehavior());
		translator.DelayWrapLoader(typeof(BulletCreateBulletBehavior), () => new BulletCreateBulletBehavior());
		translator.DelayWrapLoader(typeof(BulletCreateFollowSummoned), () => new BulletCreateFollowSummoned());
		translator.DelayWrapLoader(typeof(BulletCreateObstacleItemBehavior), () => new BulletCreateObstacleItemBehavior());
	}

	private void Init(GenerateTemplateLibrary translator)
	{
		RegisterComponents(translator);
	}

	public Template_Gen_Initer_Register__()
	{
		GameConfigManager.AddIniter(Init);
	}
}
