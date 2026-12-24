namespace StoryFlowSequencer
{
	public static class StoryFlowDialogueBootstrap
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Camera mainCamera;

			internal Camera <SetMainCamera>b__0()
			{
				return mainCamera;
			}
		}

		public static void SetMainCamera(Camera mainCamera)
		{
			int num = 0;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					StoryFlowCameraManager.externalMainCameraResolver = obj.<SetMainCamera>b__0;
					return;
				}
				obj = new <>c__DisplayClass0_0();
				obj.mainCamera = mainCamera;
				if ((UnityEngine.Object)(obj.mainCamera) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void BeginCutscenePerformance(object cutsceneOwner)
		{
			StoryFlowCharacterManager.EnsureInstance();
			StoryFlowSceneManager.EnsureInstance();
			StoryFlowCameraManager.EnsureInstance();
			StoryFlowSubmissionSourceRegistry.Register((UnityEngine.Object)(cutsceneOwner as UnityEngine.Object));
			StoryFlowCutsceneContinuityBridge.BeginSegment((cutsceneOwner));
		}

		public static bool ReportActorStartupResetState(object cutsceneOwner)
		{
			return (StoryFlowCutsceneContinuityBridge.ReportActorStartupContinuity((cutsceneOwner)) ? 1 : 0) == 0;
		}

		public static void EndCutscenePerformance(object cutsceneOwner)
		{
			StoryFlowSubmissionSourceRegistry.Unregister((UnityEngine.Object)(cutsceneOwner as UnityEngine.Object));
			StoryFlowCutsceneContinuityBridge.EndSegment((cutsceneOwner));
			StoryFlowCutsceneTrackOwnership.ReleaseTrackOwners((cutsceneOwner));
		}

		public static void BeginActorPerformance(GameObject actor, int characterId, int slotId, bool isSignBoard, object owner, bool resetState)
		{
			Transform transform = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
						goto __obf_state_58_default;
			__obf_state_58_3:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_58_4;
				}
				goto IL_0118;
			__obf_state_58_4:
				((Transform)(((GameObject)(actor)).transform)).SetParent((Transform)(transform), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0118;
			__obf_state_58_default:
				transform = StoryFlowSequencerParentManager.GetActorParent();
				if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_58_3;
				}
				goto IL_0118;
			__obf_state_58_2:
				StoryFlowFaceAssetVersionRoute.RefreshFaceAssetVersion((GameObject)(actor));
				storyFlowCharacterRuntimeComponent = ((StoryFlowCharacterManager)(StoryFlowCharacterManager.EnsureInstance())).RegisterActor((GameObject)(actor), (characterId), (slotId), (isSignBoard));
				StationSlotLightingRuntime.ApplyActorCurrentStationLight((GameObject)(actor), (slotId), (-1), (((byte)(0))) != 0);
				if (isSignBoard)
				{
					return;
				}
				goto __obf_state_58_1;
			__obf_state_58_1:
				if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_58_0;
				}
				return;
			__obf_state_58_0:
				{
					((IStoryFlowPerformanceRuntime)(storyFlowCharacterRuntimeComponent)).BeginPerformanceSession((owner), ((resetState ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0118:
				goto __obf_state_58_2;


		}

		public static void EndActorPerformance(GameObject actor, bool isSignBoard, object owner, bool clearState)
		{
			IStoryFlowPerformanceRuntime storyFlowPerformanceRuntime = default;
						goto __obf_state_59_default;
			__obf_state_59_default:
				if (ExprUtility.Or(((UnityEngine.Object)(actor) == (UnityEngine.Object)(null) ? 1 : 0), (isSignBoard ? 1 : 0)) == 0)
				{
					goto __obf_state_59_2;
				}
				return;
			__obf_state_59_1:
				((IStoryFlowPerformanceRuntime)(storyFlowPerformanceRuntime)).EndPerformanceSession((owner), ((clearState ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_59_2:
				storyFlowPerformanceRuntime = ((GameObject)(actor)).GetComponent<StoryFlowCharacterRuntimeComponent>();
				if (storyFlowPerformanceRuntime != null)
				{
					goto __obf_state_59_1;
				}
				return;


		}

		public static void BeginCharacterActorPerformance(GameObject actor, int characterId, object owner, bool resetState)
		{
			int num = 0;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					StoryFlowFaceAssetVersionRoute.RefreshFaceAssetVersion((GameObject)(actor));
					storyFlowCharacterRuntimeComponent = ((StoryFlowCharacterManager)(StoryFlowCharacterManager.EnsureInstance())).RegisterCharacterDirectActor((GameObject)(actor), (characterId));
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((IStoryFlowPerformanceRuntime)(storyFlowCharacterRuntimeComponent)).BeginPerformanceSession((owner), ((resetState ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public static void EndCharacterActorPerformance(GameObject actor, object owner, bool clearState)
		{
			IStoryFlowPerformanceRuntime storyFlowPerformanceRuntime = default;
						goto __obf_state_60_default;
			__obf_state_60_2:
				((IStoryFlowPerformanceRuntime)(storyFlowPerformanceRuntime)).EndPerformanceSession((owner), ((clearState ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_60_default:
				if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_60_0;
				}
				return;
			__obf_state_60_0:
				storyFlowPerformanceRuntime = ((GameObject)(actor)).GetComponent<StoryFlowCharacterRuntimeComponent>();
				if (storyFlowPerformanceRuntime != null)
				{
					goto __obf_state_60_2;
				}
				return;


		}
	}
}
