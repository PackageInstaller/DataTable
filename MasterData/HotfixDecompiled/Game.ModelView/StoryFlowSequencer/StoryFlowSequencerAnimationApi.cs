namespace StoryFlowSequencer
{
	public static class StoryFlowSequencerAnimationApi
	{
		public static Func<PlayableGraph, AnimationClip, AnimationClipPlayable> CreateAnimationClipPlayableOverwrite { get; set; }

		public static Func<PlayableGraph, RuntimeAnimatorController, AnimatorControllerPlayable> CreateAnimatorControllerPlayableOverwrite { get; set; }

		public static Func<PlayableGraph, int, AnimationLayerMixerPlayable> CreateLayerMixerOverwrite { get; set; }

		public static Func<PlayableGraph, int, AnimationMixerPlayable> CreateMixerOverwrite { get; set; }

		public static Action<PlayableGraph, Playable, int, Playable, int> ConnectOverwrite { get; set; }

		public static Action<Playable, int> DisconnectInputOverwrite { get; set; }

		public static Action<Playable, int, float> SetInputWeightOverwrite { get; set; }

		public static Action<AnimationLayerMixerPlayable, int, bool> SetLayerAdditiveOverwrite { get; set; }

		public static Action<AnimationLayerMixerPlayable, int, AvatarMask> SetLayerMaskOverwrite { get; set; }

		public static Action<Playable, double> SetTimeOverwrite { get; set; }

		public static Action<AnimationClipPlayable, bool> SetApplyFootIKOverwrite { get; set; }

		public static Action<Playable, double> SetSpeedOverwrite { get; set; }

		public static Action<Playable> DestroyPlayableOverwrite { get; set; }

		public static Func<string, PlayableGraph> CreateGraphOverwrite { get; set; }

		public static Action<PlayableGraph, DirectorUpdateMode> SetGraphTimeUpdateModeOverwrite { get; set; }

		public static Action<PlayableGraph> PlayGraphOverwrite { get; set; }

		public static Action<PlayableGraph> DestroyGraphOverwrite { get; set; }

		public static Action<PlayableGraph, float> EvaluateOverwrite { get; set; }

		public static Func<PlayableGraph, string, Animator, AnimationPlayableOutput> CreateAnimationOutputOverwrite { get; set; }

		public static Action<AnimationPlayableOutput, Playable> SetOutputSourcePlayableOverwrite { get; set; }

		public static Action<AnimationScriptPlayable, bool> SetProcessInputsOverwrite { get; set; }

		public static Func<Animator, Transform, TransformStreamHandle> BindStreamTransformOverwrite { get; set; }

		public static AnimationClipPlayable CreateAnimationClipPlayable(PlayableGraph graph, AnimationClip clip)
		{
			try
			{
				int num = 0;
				Func<PlayableGraph, AnimationClip, AnimationClipPlayable> func = default;
				AnimationClipPlayable result = default;
				while (true)
				{
					AnimationClipPlayable animationClipPlayable;
					switch (num)
					{
					case 3:
						animationClipPlayable = AnimationClipPlayable.Create((graph), (AnimationClip)(clip));
						goto IL_005e;
					default:
						func = StoryFlowSequencerAnimationApi.CreateAnimationClipPlayableOverwrite;
						num = ((func == null) ? 3 : 2);
						break;
					case 2:
						animationClipPlayable = func(graph, clip);
						goto IL_005e;
					case 1:
						{
							return result;
						}
						IL_005e:
						result = animationClipPlayable;
						num = 1;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("CreateAnimationClipPlayable"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static AnimatorControllerPlayable CreateAnimatorControllerPlayable(PlayableGraph graph, RuntimeAnimatorController controller)
		{
			try
			{
				int num = 2;
				Func<PlayableGraph, RuntimeAnimatorController, AnimatorControllerPlayable> func = default;
				AnimatorControllerPlayable result = default;
				while (true)
				{
					AnimatorControllerPlayable animatorControllerPlayable;
					switch (num)
					{
					case 1:
						animatorControllerPlayable = AnimatorControllerPlayable.Create((graph), (RuntimeAnimatorController)(controller));
						goto IL_005e;
					default:
						func = StoryFlowSequencerAnimationApi.CreateAnimatorControllerPlayableOverwrite;
						num = ((func != null) ? 0 : 1);
						break;
					case 0:
						animatorControllerPlayable = func(graph, controller);
						goto IL_005e;
					case 3:
						{
							return result;
						}
						IL_005e:
						result = animatorControllerPlayable;
						num = 3;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("CreateAnimatorControllerPlayable"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static AnimationLayerMixerPlayable CreateLayerMixer(PlayableGraph graph, int inputCount)
		{
			try
			{
				int num = 0;
				Func<PlayableGraph, int, AnimationLayerMixerPlayable> func = default;
				AnimationLayerMixerPlayable result = default;
				while (true)
				{
					AnimationLayerMixerPlayable animationLayerMixerPlayable;
					switch (num)
					{
					default:
						func = StoryFlowSequencerAnimationApi.CreateLayerMixerOverwrite;
						num = ((func != null) ? 2 : 1);
						break;
					case 2:
						animationLayerMixerPlayable = func(graph, inputCount);
						goto IL_005e;
					case 1:
						animationLayerMixerPlayable = AnimationLayerMixerPlayable.Create((graph), (inputCount));
						goto IL_005e;
					case 3:
						{
							return result;
						}
						IL_005e:
						result = animationLayerMixerPlayable;
						num = 3;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("CreateLayerMixer"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static AnimationMixerPlayable CreateMixer(PlayableGraph graph, int inputCount)
		{
			try
			{
				int num = 0;
				Func<PlayableGraph, int, AnimationMixerPlayable> func = default;
				AnimationMixerPlayable result = default;
				while (true)
				{
					AnimationMixerPlayable animationMixerPlayable;
					switch (num)
					{
					case 3:
						animationMixerPlayable = AnimationMixerPlayable.Create((graph), (inputCount));
						goto IL_005e;
					default:
						func = StoryFlowSequencerAnimationApi.CreateMixerOverwrite;
						num = ((func != null) ? 2 : 3);
						break;
					case 2:
						animationMixerPlayable = func(graph, inputCount);
						goto IL_005e;
					case 1:
						{
							return result;
						}
						IL_005e:
						result = animationMixerPlayable;
						num = 1;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("CreateMixer"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void Connect(PlayableGraph graph, Playable source, int sourceOutputPort, Playable destination, int destinationInputPort)
		{
			try
			{
				int num = 2;
				Action<PlayableGraph, Playable, int, Playable, int> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.ConnectOverwrite;
						num = ((action != null) ? 0 : 1);
						break;
					case 0:
						action(graph, source, sourceOutputPort, destination, destinationInputPort);
						return;
					case 1:
						((PlayableGraph*)((nint)(&graph)))->Connect((source), (sourceOutputPort), (destination), (destinationInputPort));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("Connect"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static void DisconnectInput(Playable playable, int inputPort)
		{
			try
			{
				int num = 1;
				Action<Playable, int> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.DisconnectInputOverwrite;
						num = ((action == null) ? 2 : 0);
						break;
					case 0:
						action(playable, inputPort);
						return;
					case 2:
						(playable).DisconnectInput((inputPort));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("DisconnectInput"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static void SetInputWeight(Playable playable, int inputPort, float weight)
		{
			try
			{
				int num = 0;
				Action<Playable, int, float> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						action(playable, inputPort, weight);
						return;
					default:
						action = StoryFlowSequencerAnimationApi.SetInputWeightOverwrite;
						num = ((action == null) ? 2 : 1);
						break;
					case 2:
						(playable).SetInputWeight((inputPort), (weight));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetInputWeight"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void SetLayerAdditive(AnimationLayerMixerPlayable mixer, int layerIndex, bool isAdditive)
		{
			try
			{
				int num = 1;
				Action<AnimationLayerMixerPlayable, int, bool> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						action(mixer, layerIndex, isAdditive);
						return;
					default:
						action = StoryFlowSequencerAnimationApi.SetLayerAdditiveOverwrite;
						num = ((action != null) ? 2 : 0);
						break;
					case 0:
						((AnimationLayerMixerPlayable*)((nint)(&mixer)))->SetLayerAdditive(((uint)layerIndex), ((isAdditive ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetLayerAdditive"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void SetLayerMask(AnimationLayerMixerPlayable mixer, int layerIndex, AvatarMask mask)
		{
			try
			{
				int num = 0;
				Action<AnimationLayerMixerPlayable, int, AvatarMask> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.SetLayerMaskOverwrite;
						num = ((action != null) ? 2 : 1);
						break;
					case 2:
						action(mixer, layerIndex, mask);
						return;
					case 1:
						((AnimationLayerMixerPlayable*)((nint)(&mixer)))->SetLayerMaskFromAvatarMask(((uint)layerIndex), (AvatarMask)(mask));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetLayerMask"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static void SetTime(Playable playable, double time)
		{
			try
			{
				int num = 2;
				Action<Playable, double> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.SetTimeOverwrite;
						num = ((action == null) ? 0 : 1);
						break;
					case 1:
						action(playable, time);
						return;
					case 0:
						(playable).SetTime((time));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetTime"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void SetApplyFootIK(AnimationClipPlayable playable, bool applyFootIK)
		{
			try
			{
				int num = 0;
				Action<AnimationClipPlayable, bool> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.SetApplyFootIKOverwrite;
						num = ((action == null) ? 1 : 2);
						break;
					case 2:
						action(playable, applyFootIK);
						return;
					case 1:
						((AnimationClipPlayable*)((nint)(&playable)))->SetApplyFootIK(((applyFootIK ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetApplyFootIK"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static void SetSpeed(Playable playable, double speed)
		{
			try
			{
				int num = 0;
				Action<Playable, double> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.SetSpeedOverwrite;
						num = ((action != null) ? 2 : 1);
						break;
					case 2:
						action(playable, speed);
						return;
					case 1:
						(playable).SetSpeed((speed));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetSpeed"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static void DestroyPlayable(Playable playable)
		{
			try
			{
				int num = 0;
				Action<Playable> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.DestroyPlayableOverwrite;
						num = ((action != null) ? 2 : 1);
						break;
					case 2:
						action(playable);
						return;
					case 1:
						(playable).Destroy();
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("DestroyPlayable"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static PlayableGraph CreateGraph(string graphName)
		{
			try
			{
				int num = 3;
				Func<string, PlayableGraph> func = default;
				PlayableGraph result = default;
				while (true)
				{
					PlayableGraph playableGraph;
					switch (num)
					{
					case 0:
						playableGraph = PlayableGraph.Create((string)(graphName));
						goto IL_005c;
					case 2:
						playableGraph = func(graphName);
						goto IL_005c;
					default:
						func = StoryFlowSequencerAnimationApi.CreateGraphOverwrite;
						num = ((func == null) ? 0 : 2);
						break;
					case 1:
						{
							return result;
						}
						IL_005c:
						result = playableGraph;
						num = 1;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("CreateGraph"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void SetGraphTimeUpdateMode(PlayableGraph graph, DirectorUpdateMode updateMode)
		{
			try
			{
				int num = 2;
				Action<PlayableGraph, DirectorUpdateMode> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action(graph, updateMode);
						return;
					default:
						action = StoryFlowSequencerAnimationApi.SetGraphTimeUpdateModeOverwrite;
						num = ((action != null) ? 0 : 1);
						break;
					case 1:
						((PlayableGraph*)((nint)(&graph)))->SetTimeUpdateMode((DirectorUpdateMode)((int)updateMode));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetGraphTimeUpdateMode"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void PlayGraph(PlayableGraph graph)
		{
			try
			{
				int num = 2;
				Action<PlayableGraph> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action(graph);
						return;
					default:
						action = StoryFlowSequencerAnimationApi.PlayGraphOverwrite;
						num = ((action == null) ? 1 : 0);
						break;
					case 1:
						((PlayableGraph*)((nint)(&graph)))->Play();
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("PlayGraph"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static AnimationPlayableOutput CreateAnimationOutput(PlayableGraph graph, string outputName, Animator animator)
		{
			try
			{
				int num = 0;
				Func<PlayableGraph, string, Animator, AnimationPlayableOutput> func = default;
				AnimationPlayableOutput result = default;
				while (true)
				{
					AnimationPlayableOutput animationPlayableOutput;
					switch (num)
					{
					case 1:
						animationPlayableOutput = AnimationPlayableOutput.Create((graph), (string)(outputName), (Animator)(animator));
						goto IL_0060;
					case 2:
						animationPlayableOutput = func(graph, outputName, animator);
						goto IL_0060;
					default:
						func = StoryFlowSequencerAnimationApi.CreateAnimationOutputOverwrite;
						num = ((func == null) ? 1 : 2);
						break;
					case 3:
						{
							return result;
						}
						IL_0060:
						result = animationPlayableOutput;
						num = 3;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("CreateAnimationOutput"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static void SetOutputSourcePlayable(AnimationPlayableOutput output, Playable sourcePlayable)
		{
			try
			{
				int num = 1;
				Action<AnimationPlayableOutput, Playable> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						action(output, sourcePlayable);
						return;
					default:
						action = StoryFlowSequencerAnimationApi.SetOutputSourcePlayableOverwrite;
						num = ((action == null) ? 0 : 2);
						break;
					case 0:
						(output).SetSourcePlayable((sourcePlayable));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetOutputSourcePlayable"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void DestroyGraph(PlayableGraph graph)
		{
			try
			{
				int num = 2;
				Action<PlayableGraph> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action(graph);
						return;
					default:
						action = StoryFlowSequencerAnimationApi.DestroyGraphOverwrite;
						num = ((action == null) ? 1 : 0);
						break;
					case 1:
						((PlayableGraph*)((nint)(&graph)))->Destroy();
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("DestroyGraph"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public unsafe static void Evaluate(PlayableGraph graph, float deltaTime)
		{
			try
			{
				int num = 1;
				Action<PlayableGraph, float> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.EvaluateOverwrite;
						num = ((action == null) ? 2 : 0);
						break;
					case 0:
						action(graph, deltaTime);
						return;
					case 2:
						((PlayableGraph*)((nint)(&graph)))->Evaluate((deltaTime));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("Evaluate"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static AnimationScriptPlayable CreateScriptPlayable<TJob>(PlayableGraph graph, TJob job, int inputCount) where TJob : struct, IAnimationJob
		{
			try
			{
				return AnimationScriptPlayable.Create(graph, job, inputCount);
			}
			catch (Exception ex)
			{
				StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("CreateScriptPlayable"), (Exception)(ex));
				throw;
			}
		}

		public static void SetJobData<TJob>(AnimationScriptPlayable playable, TJob job) where TJob : struct, IAnimationJob
		{
			try
			{
				playable.SetJobData(job);
			}
			catch (Exception ex)
			{
				StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetJobData"), (Exception)(ex));
				throw;
			}
		}

		public unsafe static void SetProcessInputs(AnimationScriptPlayable playable, bool processInputs)
		{
			try
			{
				int num = 2;
				Action<AnimationScriptPlayable, bool> action = default;
				while (true)
				{
					switch (num)
					{
					default:
						action = StoryFlowSequencerAnimationApi.SetProcessInputsOverwrite;
						num = ((action != null) ? 0 : 1);
						break;
					case 0:
						action(playable, processInputs);
						return;
					case 1:
						((AnimationScriptPlayable*)((nint)(&playable)))->SetProcessInputs(((processInputs ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("SetProcessInputs"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		public static TransformStreamHandle BindStreamTransform(Animator animator, Transform bone)
		{
			try
			{
				int num = 3;
				Func<Animator, Transform, TransformStreamHandle> func = default;
				TransformStreamHandle result = default;
				while (true)
				{
					TransformStreamHandle transformStreamHandle;
					switch (num)
					{
					case 1:
						transformStreamHandle = func(animator, bone);
						goto IL_005e;
					case 0:
						transformStreamHandle = ((Animator)(animator)).BindStreamTransform((Transform)(bone));
						goto IL_005e;
					default:
						func = StoryFlowSequencerAnimationApi.BindStreamTransformOverwrite;
						num = ((func != null) ? 1 : 0);
						break;
					case 2:
						{
							return result;
						}
						IL_005e:
						result = transformStreamHandle;
						num = 2;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					StoryFlowSequencerAnimationApi.LogAnimationApiException((string)("BindStreamTransform"), (Exception)(ex2));
					throw;
				}
				}
			}
		}

		private static void LogAnimationApiException(string apiName, Exception exception)
		{
			StoryFlowSequencerDebug.LogError((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow animation API failed. Api="), (string)(apiName), (string)(", Error="), (string)(exception.Message))), (UnityEngine.Object)(null));
		}
	}
}
