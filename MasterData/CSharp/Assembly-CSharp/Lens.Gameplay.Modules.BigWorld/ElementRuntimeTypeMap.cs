using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementRuntimeTypeMap
{
	private static Dictionary<Type, Type> _elementTypeMap = new Dictionary<Type, Type>
	{
		{
			typeof(ConfigTPartyStateElementParams),
			typeof(PartyStateElement)
		},
		{
			typeof(ConfigTBuffElementParams),
			typeof(BuffElement)
		},
		{
			typeof(ConfigTLayerControlElementParams),
			typeof(LayerControlElement)
		},
		{
			typeof(ConfigTSpElementParams),
			typeof(SpElement)
		},
		{
			typeof(ConfigTDisplacementElementParams),
			typeof(DisplacementElement)
		},
		{
			typeof(ConfigTFxElementParams),
			typeof(FxElement)
		},
		{
			typeof(ConfigTSwitchSkillIndexElementParams),
			typeof(SwitchSkillIndexElement)
		},
		{
			typeof(ConfigTChangePropertyElementParams),
			typeof(ChangePropertyElement)
		},
		{
			typeof(ConfigTSummonElementParams),
			typeof(SummonElement)
		},
		{
			typeof(ConfigTLockHpElementParams),
			typeof(LockHpElement)
		},
		{
			typeof(ConfigTChangeKiBoVersusCostParams),
			typeof(ChangeKiBoVersusCostElement)
		},
		{
			typeof(ConfigTConsumePackElementParams),
			typeof(ConsumePackElement)
		},
		{
			typeof(ConfigTAccumulatedHitElementParams),
			typeof(AccumulatedHitElement)
		},
		{
			typeof(ConfigTArenaControlElementParams),
			typeof(ArenaControlElement)
		},
		{
			typeof(ConfigTClearBloodDecayCountElementParams),
			typeof(ClearBloodDecayCountElement)
		},
		{
			typeof(ConfigTDamageElementParams),
			typeof(DamageElement)
		},
		{
			typeof(ConfigTAccumulatedBloodChangeElementParams),
			typeof(AccumulatedBloodChangeElement)
		},
		{
			typeof(ConfigTChangeLockTargetElementParams),
			typeof(ChangeLockTargetElement)
		},
		{
			typeof(ConfigTWeatherControlElementParams),
			typeof(WeatherControlElement)
		},
		{
			typeof(ConfigTForceChangeHeroElementParams),
			typeof(ForceChangeHeroElement)
		},
		{
			typeof(ConfigTTrackGroupSelectElementParams),
			typeof(TrackGroupSelectElement)
		},
		{
			typeof(ConfigTStackElementParams),
			typeof(StackElement)
		},
		{
			typeof(ConfigTEffectElementParams),
			typeof(EffectElement)
		},
		{
			typeof(ConfigTChangeMonsterThreatParam),
			typeof(ChangeMonsterThreatElement)
		},
		{
			typeof(ConfigTImmuneElementParams),
			typeof(ImmuneElement)
		},
		{
			typeof(ConfigTPetHenshinElementParams),
			typeof(PetHenshinElement)
		},
		{
			typeof(ConfigTControlElementParams),
			typeof(ControlElement)
		},
		{
			typeof(ConfigTFreezeFrameElementParams),
			typeof(FreezeFrameElement)
		},
		{
			typeof(ConfigTLinkElementParams),
			typeof(LinkElement)
		},
		{
			typeof(ConfigTBoardCastElementParams),
			typeof(BoardCastElement)
		},
		{
			typeof(ConfigTConditionalSelectionElementParams),
			typeof(ConditionalSelectionElement)
		},
		{
			typeof(ConfigTLocalStaggerElementParams),
			typeof(LocalStaggerElement)
		},
		{
			typeof(ConfigTSpecialElementParams),
			typeof(SpecialElement)
		},
		{
			typeof(ConfigTChangeBreakParams),
			typeof(ChangeBreakElement)
		},
		{
			typeof(ConfigTDotDamageElementParams),
			typeof(DotDamageElement)
		},
		{
			typeof(ConfigTGuideMoveElementParams),
			typeof(GuideMoveStateElement)
		},
		{
			typeof(ConfigTReviveElementParams),
			typeof(ReviveElement)
		},
		{
			typeof(ConfigStealthElementParamas),
			typeof(StealthElement)
		},
		{
			typeof(ConfigTAccumulatedConsumeElementParams),
			typeof(AccumulatedConsumeElement)
		},
		{
			typeof(ConfigTShieldBarElementParams),
			typeof(ShieldBarElement)
		},
		{
			typeof(ConfigTShieldElementParams),
			typeof(ShieldElement)
		},
		{
			typeof(ConfigTAreaElementParams),
			typeof(AreaElement)
		},
		{
			typeof(ConfigTTriggerElementParams),
			typeof(TriggerElement)
		},
		{
			typeof(ConfigTChangeMaterialParamsElementParams),
			typeof(ChangeMaterialParamsElement)
		},
		{
			typeof(ConfigTPauseSkillCDElementParams),
			typeof(PauseSkillCDElement)
		}
	};

	private static Dictionary<Type, Type> _skillTypeMap = new Dictionary<Type, Type>
	{
		{
			typeof(ConfigCreateThrowableBehaviorData),
			typeof(EmptyBehavior)
		},
		{
			typeof(ConfigJumpBehaviorData),
			typeof(JumpBehavior)
		},
		{
			typeof(ConfigSkillEarlyWaringBehaviorData),
			typeof(SkillEarlyWaringBehavior)
		},
		{
			typeof(ConfigRotateBehaviorData),
			typeof(RotateBehavior)
		},
		{
			typeof(ConfigMountSearchBehaviorData),
			typeof(MountSearchBehavior)
		},
		{
			typeof(ConfigSetMoveTypeBehaviorData),
			typeof(SetMoveTypeBehavior)
		},
		{
			typeof(ConfigCommTimelineBehaviorData),
			typeof(CommTimelineBehavior)
		},
		{
			typeof(ConfigEffectBehaviorData),
			typeof(EffectBehavior)
		},
		{
			typeof(ConfigEventBridgeBehaviorData),
			typeof(EventBridgeBehavior)
		},
		{
			typeof(ConfigPreCheckBehaviorV2Data),
			typeof(PreCheckBehaviorV2)
		},
		{
			typeof(ConfigTimelineBehaviorData),
			typeof(TimelineBehavior)
		},
		{
			typeof(ConfigSpecialCameraBehaviorData),
			typeof(SpecialCameraBehavior)
		},
		{
			typeof(ConfigMoveControlBehaviorData),
			typeof(MoveControlBehavior)
		},
		{
			typeof(ConfigInjectToTargetBehaviorV2Data),
			typeof(InjectToTargetBehaviorV2)
		},
		{
			typeof(ConfigAudioBehaviorData),
			typeof(AudioBehavior)
		},
		{
			typeof(ConfigInputIgnoreData),
			typeof(InputIgnoreBehavior)
		},
		{
			typeof(ConfigBattleQTEBehaviorData),
			typeof(BattleQTEBehavior)
		},
		{
			typeof(ConfigIKInfoBehaviorData),
			typeof(IKInfoBehavior)
		},
		{
			typeof(ConfigChangeMaterialParamBehaviorData),
			typeof(ChangeMaterialParamsBehavior)
		},
		{
			typeof(ConfigHenShinBehaviorData),
			typeof(HenShinBehavior)
		},
		{
			typeof(ConfigSetLockTargetBehaviorData),
			typeof(SetLockTargetBehavior)
		},
		{
			typeof(ConfigCullEntityTimeScaleData),
			typeof(CullEntityTimeScaleBehavior)
		},
		{
			typeof(ConfigCantCatchBehaviorData),
			typeof(CantCatchBehavior)
		},
		{
			typeof(ConfigSummonBehaviorData),
			typeof(SummonBehavior)
		},
		{
			typeof(ConfigEmoteBehaviorData),
			typeof(EmoteBehavior)
		},
		{
			typeof(ConfigCameraMixData),
			typeof(CameraMixBehavior)
		},
		{
			typeof(ConfigSelfColliderKeyFrameBehaviorData),
			typeof(SelfColliderKeyFrameBehavior)
		},
		{
			typeof(ConfigInjectToTargetElementBehaviorData),
			typeof(InjectToTargetElementBehavior)
		},
		{
			typeof(ConfigInjectToTargetKeyFrameBehaviorData),
			typeof(InjectToTargetKeyFrameBehavior)
		},
		{
			typeof(ConfigIndicatorStateData),
			typeof(IndicatorStateBehavior)
		},
		{
			typeof(ConfigAnimationBehaviorData),
			typeof(AnimationBehavior)
		},
		{
			typeof(ConfigMountControlBehaviorData),
			typeof(MountControlBehavior)
		},
		{
			typeof(ConfigCreateBulletBehaviorData),
			typeof(CreateBulletBehavior)
		},
		{
			typeof(ConfigMagicClothWeightBehaviorData),
			typeof(MagicClothWeightBehavior)
		},
		{
			typeof(ConfigPetUltimateConfigCustomBehaviorData),
			typeof(PetUltimateConfigCustomBehavior)
		},
		{
			typeof(ConfigSkillTimelineData),
			typeof(SkillTimelineBehavior)
		},
		{
			typeof(ConfigIndependentSkillBehaviorData),
			typeof(IndependentSkillBehavior)
		},
		{
			typeof(ConfigTranslateBehaviorData),
			typeof(EmptyBehavior)
		},
		{
			typeof(ConfigMoveRotateModeBehaviorData),
			typeof(MoveRotateModeBehavior)
		},
		{
			typeof(ConfigInjectToOwnElementBehaviorData),
			typeof(InjectToOwnElementBehavior)
		},
		{
			typeof(ConfigDodgeBehaviorData),
			typeof(DodgeBehavior)
		},
		{
			typeof(ConfigBoardCastBehaviorData),
			typeof(BoardCastBehavior)
		},
		{
			typeof(ConfigSpecialStateBehaviorData),
			typeof(SpecialStateBehavior)
		},
		{
			typeof(ConfigHeroReboundBehaviorData),
			typeof(HeroReboundBehavior)
		},
		{
			typeof(ConfigLoopBehaviorData),
			typeof(LoopBehavior)
		},
		{
			typeof(ConfigJumpStrikeBehaviorData),
			typeof(JumpStrikeBehavior)
		},
		{
			typeof(ConfigHideTargetBehaviorData),
			typeof(HideTargetBehavior)
		},
		{
			typeof(ConfigWeaponAnimationBehaviorData),
			typeof(WeaponAnimationBehavior)
		},
		{
			typeof(ConfigTrackGroupSelectBehaviorData),
			typeof(TrackGroupSelectBehavior)
		},
		{
			typeof(ConfigAnimatorOverrideTypeChangeData),
			typeof(AnimatorOverrideTypeChangeBehavior)
		},
		{
			typeof(ConfigCameraBehaviorData),
			typeof(CameraBehavior)
		},
		{
			typeof(ConfigCameraShakeBehaviorData),
			typeof(CameraShakeBehavior)
		},
		{
			typeof(ConfigTranslateBehaviorV2Data),
			typeof(TranslateBehaviorV2)
		},
		{
			typeof(ConfigFxBehaviorData),
			typeof(FxBehavior)
		},
		{
			typeof(ConfigBulletBoardCastBehaviorData),
			typeof(BulletBoardCastBehavior)
		},
		{
			typeof(ConfigPreCheckBehaviorData),
			typeof(PreCheckBehavior)
		},
		{
			typeof(ConfigSwitchCameraIndexBehaviorData),
			typeof(SwitchCameraIndexBehavior)
		},
		{
			typeof(ConfigTimelineBehaviorV2Data),
			typeof(TimelineBehaviorV2)
		},
		{
			typeof(ConfigPlayStoryBehaviourData),
			typeof(PlayStoryBehaviour)
		},
		{
			typeof(ConfigChangeTargetAnimationStateBehaviorData),
			typeof(ChangeTargetAnimationStateBehavior)
		},
		{
			typeof(ConfigReStartKeyFrameBehaviorData),
			typeof(ReStartKeyFrameBehavior)
		},
		{
			typeof(ConfigPositionRecorderBehaviorData),
			typeof(PositionRecorderBehavior)
		},
		{
			typeof(ConfigChargingBehaviorData),
			typeof(ChargingBehavior)
		},
		{
			typeof(ConfigCollisionForceBehaviorData),
			typeof(CollisionForceBehavior)
		}
	};

	private static Dictionary<Type, Type> _skillRemoteTypeMap = new Dictionary<Type, Type>
	{
		{
			typeof(ConfigCommTimelineBehaviorData),
			typeof(RemoteCommTimelineBehavior)
		},
		{
			typeof(ConfigTimelineBehaviorData),
			typeof(RemoteTimelineBehavior)
		},
		{
			typeof(ConfigSkillTimelineData),
			typeof(RemoteSkillTimelineBehavior)
		},
		{
			typeof(ConfigSpecialStateBehaviorData),
			typeof(RemoteSpecialStateBehavior)
		},
		{
			typeof(ConfigTranslateBehaviorV2Data),
			typeof(RemoteTranslateBehaviorV2)
		},
		{
			typeof(ConfigFxBehaviorData),
			typeof(RemoteFxBehavior)
		},
		{
			typeof(ConfigTimelineBehaviorV2Data),
			typeof(RemoteTimelineBehaviorV2)
		},
		{
			typeof(ConfigBoardCastBehaviorData),
			typeof(RemoteBoardCastBehavior)
		}
	};

	public static Type GetElementRuntimeType(VType configType)
	{
		return GetElementRuntimeType(configType.runtimeType);
	}

	public static Type GetElementRuntimeType(Type configType)
	{
		if (_elementTypeMap.TryGetValue(configType, out var value))
		{
			return value;
		}
		MJLog.LogError("Element runtime type not found: {0}", configType, ELogModule.MMap);
		return null;
	}

	public static Type GetSkillRuntimeType(VType configType)
	{
		return GetSkillRuntimeType(configType.runtimeType);
	}

	public static Type GetSkillRuntimeType(Type configType)
	{
		if (_skillTypeMap.TryGetValue(configType, out var value))
		{
			return value;
		}
		MJLog.LogError("Skill runtime type not found: {0}", configType, ELogModule.MMap);
		return null;
	}

	public static Type GetSkillRemoteRuntimeType(VType configType)
	{
		return GetSkillRemoteRuntimeType(configType.runtimeType);
	}

	public static Type GetSkillRemoteRuntimeType(Type configType)
	{
		if (_skillRemoteTypeMap.TryGetValue(configType, out var value))
		{
			return value;
		}
		return null;
	}

	public static IElement ParseToElement(UObjectId configId)
	{
		ConfigObject configObject = ConfigUObjectTable.GetConfigObject(configId);
		if (configObject == null)
		{
			return null;
		}
		IElement element = (IElement)ClassManager.Get(GetElementRuntimeType(configObject.type));
		if (element == null)
		{
			return null;
		}
		return element;
	}

	public static IElement ParseToElement(ConfigObject config)
	{
		if (config == null)
		{
			return null;
		}
		IElement element = (IElement)ClassManager.Get(GetElementRuntimeType(config.type));
		if (element == null)
		{
			return null;
		}
		return element;
	}
}
