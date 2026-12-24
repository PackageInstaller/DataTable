namespace StoryFlowSequencer
{
	internal static class StoryFlowSequencerProjectConfigBootstrap
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<string, UnityEngine.Object> <>9__3_0;

			public static Action<string, UnityEngine.Object> <>9__3_1;

			public static Action<string, UnityEngine.Object> <>9__3_2;

			internal void <RegisterDebugDelegates>b__3_0(string message, UnityEngine.Object context)
			{
				Log.LogInfo((string)(message));
			}

			internal void <RegisterDebugDelegates>b__3_1(string message, UnityEngine.Object context)
			{
				Log.LogWarning((string)(message));
			}

			internal void <RegisterDebugDelegates>b__3_2(string message, UnityEngine.Object context)
			{
				Log.LogError((string)(message));
			}
		}

		private static readonly StoryFlowSequencerGamePlayResourceLoader GamePlayResourceLoader = new StoryFlowSequencerGamePlayResourceLoader();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void RegisterRuntimeDelegates()
		{
			StoryFlowSequencerProjectConfigBootstrap.RegisterDelegates();
		}

		private static void RegisterDelegates()
		{
			StoryFlowSequencerProjectConfigBootstrap.RegisterDebugDelegates();
			StoryFlowSequencerProjectConfigBootstrap.RegisterParentDelegates();
			StoryFlowSequencerProjectConfigBootstrap.RegisterResourceDelegates();
			StoryFlowSequencerProjectConfigBootstrap.RegisterCharacterConfigDelegates();
			StoryFlowSequencerProjectConfigBootstrap.RegisterAssetConfigDelegates();
			StoryFlowSequencerProjectConfigBootstrap.RegisterBackendDelegates();
		}

		private static void RegisterDebugDelegates()
		{
			int num = 6;
			Action<string, UnityEngine.Object> action4 = default;
			Action<string, UnityEngine.Object> action = default;
			Action<string, UnityEngine.Object> action2 = default;
			while (true)
			{
				Action<string, UnityEngine.Object> action5;
				Action<string, UnityEngine.Object> action3;
				Action<string, UnityEngine.Object> action6;
				switch (num)
				{
				case 3:
					StoryFlowSequencerDebug.WarningAction = (Action<string, UnityEngine.Object>)(action4);
					action5 = <>c.<>9__3_2;
					if (action5 == null)
					{
						action = action5;
						num = 1;
						break;
					}
					goto IL_00fc;
				case 1:
					action5 = (<>c.<>9__3_2 = (string message, UnityEngine.Object context) =>
					{
						Log.LogError((string)(message));
					});
					goto IL_00fc;
				case 0:
					action3 = (<>c.<>9__3_1 = (string message, UnityEngine.Object context) =>
					{
						Log.LogWarning((string)(message));
					});
					goto IL_00e4;
				default:
					action6 = <>c.<>9__3_0;
					if (action6 == null)
					{
						action2 = action6;
						num = 2;
						break;
					}
					goto IL_00cc;
				case 2:
					action6 = (<>c.<>9__3_0 = (string message, UnityEngine.Object context) =>
					{
						Log.LogInfo((string)(message));
					});
					goto IL_00cc;
				case 5:
					StoryFlowSequencerDebug.LogAction = (Action<string, UnityEngine.Object>)(action2);
					action3 = <>c.<>9__3_1;
					if (action3 == null)
					{
						action4 = action3;
						num = 0;
						break;
					}
					goto IL_00e4;
				case 4:
					{
						StoryFlowSequencerDebug.ErrorAction = (Action<string, UnityEngine.Object>)(action);
						return;
					}
					IL_00fc:
					action = action5;
					num = 4;
					break;
					IL_00cc:
					action2 = action6;
					num = 5;
					break;
					IL_00e4:
					action4 = action3;
					num = 3;
					break;
				}
			}
		}

		private static void RegisterParentDelegates()
		{
			StoryFlowSequencerParentManager.GetManagerParentOverwrite = (Func<Transform>)(new Func<Transform>(ResolveStoryFlowSystemsRoot));
			StoryFlowSequencerParentManager.GetActorParentOverwrite = (Func<Transform>)(new Func<Transform>(ResolveStoryFlowActorsRoot));
		}

		private static void RegisterResourceDelegates()
		{
			StoryFlowSequencerResourceManager.RegisterResourceLoader((IStoryFlowSequencerResourceLoader)(GamePlayResourceLoader));
		}

		private static void RegisterCharacterConfigDelegates()
		{
			StoryFlowSequencerConfigManager.GetAnchorNamesOverwrite = (Func<IEnumerable<string>>)(new Func<IEnumerable<string>>(StoryFlowProjectCharacterConfigAdapter.GetAnchorNames));
			StoryFlowSequencerConfigManager.GetAnchorBoneNameMappingOverwrite = (Func<string, string>)(new Func<string, string>(StoryFlowProjectCharacterConfigAdapter.GetAnchorBoneNameMapping));
			StoryFlowSequencerConfigManager.GetPlacementSlotOptionsOverwrite = (Func<IReadOnlyList<StoryFlowPlacementSlotOption>>)(new Func<IReadOnlyList<StoryFlowPlacementSlotOption>>(StoryFlowProjectCharacterConfigAdapter.GetPlacementSlotOptions));
			StoryFlowSequencerConfigManager.GetCharacterPrefabPathOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectCharacterConfigAdapter.GetCharacterPrefabPath));
			StoryFlowSequencerConfigManager.GetCharacterAssetNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectCharacterConfigAdapter.GetCharacterAssetName));
			StoryFlowActorIdentityResolver.ResolveOverwrite = (Func<Transform, StoryFlowActorPolymorphicIdentity>)(new Func<Transform, StoryFlowActorPolymorphicIdentity>(StoryFlowProjectCharacterConfigAdapter.ResolveActorPolymorphicIdentity));
			StoryFlowFaceBlendShapeMaskProfileResolver.ResolveOverwrite = StoryFlowFaceAssetVersionRoute.ResolveFaceBlendShapeMaskProfile;
		}

		private static void RegisterAssetConfigDelegates()
		{
			StoryFlowSequencerConfigManager.GetFaceDetailAssetKeyOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetFaceDetailAssetKey));
			StoryFlowSequencerConfigManager.GetFaceDetailDisplayNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetFaceDetailDisplayName));
			StoryFlowSequencerConfigManager.GetFaceDetailOptionsOverwrite = (Func<IReadOnlyList<StoryFlowFaceDetailOption>>)(new Func<IReadOnlyList<StoryFlowFaceDetailOption>>(StoryFlowProjectAssetConfigAdapter.GetFaceDetailOptions));
			StoryFlowSequencerConfigManager.GetBodyAnimationAssetKeyOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetBodyAnimationAssetKey));
			StoryFlowSequencerConfigManager.GetBodyAnimationDisplayNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetBodyAnimationDisplayName));
			StoryFlowSequencerConfigManager.GetBodyAnimationOptionsOverwrite = (Func<IReadOnlyList<StoryFlowBodyAnimationOption>>)(new Func<IReadOnlyList<StoryFlowBodyAnimationOption>>(StoryFlowProjectAssetConfigAdapter.GetBodyAnimationOptions));
			StoryFlowSequencerConfigManager.GetHandheldConfigOverwrite = (Func<int, StoryFlowHandheldConfig?>)(new Func<int, StoryFlowHandheldConfig?>(StoryFlowProjectAssetConfigAdapter.GetHandheldConfig));
			StoryFlowSequencerConfigManager.GetHandheldDisplayNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetHandheldDisplayName));
			StoryFlowSequencerConfigManager.GetHandheldOptionsOverwrite = (Func<IReadOnlyList<StoryFlowHandheldOption>>)(new Func<IReadOnlyList<StoryFlowHandheldOption>>(StoryFlowProjectAssetConfigAdapter.GetHandheldOptions));
			StoryFlowSequencerConfigManager.GetBodyHandheldMappingOverwrite = (Func<int, int[]>)(new Func<int, int[]>(StoryFlowProjectAssetConfigAdapter.GetBodyHandheldMapping));
			StoryFlowSequencerConfigManager.GetFaceUpperAnimationAssetKeyOverwrite = (Func<GameObject, int, string>)(new Func<GameObject, int, string>(StoryFlowFaceAssetVersionRoute.GetFaceUpperAnimationAssetKey));
			StoryFlowSequencerConfigManager.CollectFaceUpperAnimationDependencyKeysOverwrite = (Action<GameObject, int, List<string>>)(new Action<GameObject, int, List<string>>(StoryFlowFaceAssetVersionRoute.CollectFaceUpperAnimationDependencyKeys));
			StoryFlowSequencerConfigManager.GetFaceUpperAnimationDisplayNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetFaceUpperAnimationDisplayName));
			StoryFlowSequencerConfigManager.GetFaceUpperAnimationOptionsOverwrite = (Func<IReadOnlyList<StoryFlowAnimationAssetOption>>)(new Func<IReadOnlyList<StoryFlowAnimationAssetOption>>(StoryFlowProjectAssetConfigAdapter.GetFaceUpperAnimationOptions));
			StoryFlowSequencerConfigManager.GetFaceMouthAnimationAssetKeyOverwrite = (Func<GameObject, int, string>)(new Func<GameObject, int, string>(StoryFlowFaceAssetVersionRoute.GetFaceMouthAnimationAssetKey));
			StoryFlowSequencerConfigManager.CollectFaceMouthAnimationDependencyKeysOverwrite = (Action<GameObject, int, List<string>>)(new Action<GameObject, int, List<string>>(StoryFlowFaceAssetVersionRoute.CollectFaceMouthAnimationDependencyKeys));
			StoryFlowSequencerConfigManager.GetFaceMouthAnimationDisplayNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetFaceMouthAnimationDisplayName));
			StoryFlowSequencerConfigManager.GetFaceMouthAnimationOptionsOverwrite = (Func<IReadOnlyList<StoryFlowAnimationAssetOption>>)(new Func<IReadOnlyList<StoryFlowAnimationAssetOption>>(StoryFlowProjectAssetConfigAdapter.GetFaceMouthAnimationOptions));
			StoryFlowSequencerConfigManager.GetBreathingAnimationAssetKeyOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetBreathingAnimationAssetKey));
			StoryFlowSequencerConfigManager.GetBreathingAnimationDisplayNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetBreathingAnimationDisplayName));
			StoryFlowSequencerConfigManager.GetBreathingAnimationOptionsOverwrite = (Func<IReadOnlyList<StoryFlowAnimationAssetOption>>)(new Func<IReadOnlyList<StoryFlowAnimationAssetOption>>(StoryFlowProjectAssetConfigAdapter.GetBreathingAnimationOptions));
			StoryFlowSequencerConfigManager.GetPlacementPresetAssetKeyOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetPlacementPresetAssetKey));
			StoryFlowSequencerConfigManager.GetPlacementPresetDisplayNameOverwrite = (Func<int, string>)(new Func<int, string>(StoryFlowProjectAssetConfigAdapter.GetPlacementPresetDisplayName));
			StoryFlowSequencerConfigManager.GetPlacementPresetOptionsOverwrite = (Func<IReadOnlyList<StoryFlowAnimationAssetOption>>)(new Func<IReadOnlyList<StoryFlowAnimationAssetOption>>(StoryFlowProjectAssetConfigAdapter.GetPlacementPresetOptions));
		}

		private static void RegisterBackendDelegates()
		{
			StoryFlowFaceDetailBackendProvider.CreateBackendOverwrite = (Func<GameObject, IStoryFlowFaceDetailBackend>)(new Func<GameObject, IStoryFlowFaceDetailBackend>(StoryFlowProjectBackendAdapter.CreateFaceDetailBackend));
			StoryFlowIKBackendProvider.CreateBackendOverwrite = StoryFlowProjectBackendAdapter.CreateIKBackend;
			StoryFlowIKBackendProvider.CaptureCustomPosesOverwrite = StoryFlowRigConstraintIKBackend.TryCaptureCustomPoses;
			StoryFlowHandCorrectionDefaultResolver.ResolveOverwrite = StoryFlowProjectBackendAdapter.ResolveHandCorrectionDefault;
			StoryFlowHandheldInstanceHook.OnCreatedOverwrite = StoryFlowProjectBackendAdapter.BindHandheldInstance;
			StoryFlowProceduralEyesBsAccessorProvider.AccessorOverwrite = (IStoryFlowProceduralEyesBsAccessor)(new StoryFlowProceduralEyesBsAccessor());
			StoryFlowProceduralEyesAssetRouteResolverProvider.ResolverOverwrite = (IStoryFlowProceduralEyesAssetRouteResolver)(new StoryFlowProceduralEyesAssetRouteResolver());
			StoryFlowProceduralMouthConfigResolverProvider.ResolverOverwrite = (IStoryFlowProceduralMouthConfigResolver)(new StoryFlowProceduralMouthLubanConfigResolver());
			StoryFlowProceduralMouthBsWriterProvider.WriterFactoryOverwrite = (Func<GameObject, IStoryFlowProceduralMouthBsWriter>)(new Func<GameObject, IStoryFlowProceduralMouthBsWriter>(StoryFlowProceduralMouthBlendShapeWriter.TryCreate));
			StoryFlowProceduralMouthBakedDataResolver.ResolveOverwrite = (Func<Transform, int, BakedData>)(new Func<Transform, int, BakedData>(StoryFlowProjectProceduralMouthAdapter.ResolveProceduralMouthBakedData));
			StoryFlowProceduralMouthBakedDataResolver.DialogueInfoResolveOverwrite = (Func<Transform, int, StoryFlowProceduralMouthDialogueInfo>)(new Func<Transform, int, StoryFlowProceduralMouthDialogueInfo>(StoryFlowProjectProceduralMouthAdapter.GetProceduralMouthDialogueInfo));
		}

		private static Transform ResolveStoryFlowSystemsRoot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!DialogueManager.HasInstance())
					{
						return null;
					}
					break;
				case 0:
					return DialogueManager.Systems;
				}
				num = 0;
			}
		}

		private static Transform ResolveStoryFlowActorsRoot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!DialogueManager.HasInstance())
					{
						return null;
					}
					break;
				case 0:
					return DialogueManager.Actors;
				}
				num = 0;
			}
		}
	}
}
