namespace StoryFlowSys
{
	public static class StoryFlowAnimFuncManager
	{
		public static Func<PlayableGraph, AnimationClip, AnimationClipPlayable> CreateAnimPlayerNodeOverwrite { get; set; }

		public static Func<PlayableGraph, RuntimeAnimatorController, AnimatorControllerPlayable> CreateRuntimeAnimatorControllerNodeOverwrite { get; set; }

		public static Func<PlayableGraph, int, AnimationLayerMixerPlayable> CreateLayerAnimMixerNodeOverwrite { get; set; }

		public static Func<PlayableGraph, int, AnimationMixerPlayable> CreateAnimMixerNodeOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationLayerMixerPlayable, AnimationClipPlayable, int> ConnectAnimPlayerToLayerMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationLayerMixerPlayable, AnimatorControllerPlayable, int> ConnectControllerToLayerMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationMixerPlayable, AnimationClipPlayable, int> ConnectAnimPlayerToMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationMixerPlayable, AnimatorControllerPlayable, int> ConnectControllerToMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationLayerMixerPlayable, AnimationLayerMixerPlayable, int> ConnectLayerMixerToLayerMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationLayerMixerPlayable, AnimationMixerPlayable, int> ConnectMixerToLayerMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationMixerPlayable, AnimationMixerPlayable, int> ConnectMixerToMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationMixerPlayable, AnimationLayerMixerPlayable, int> ConnectLayerMixerToMixerOverwrite { get; set; }

		public static Func<PlayableGraph, MirrorPoseJob, AnimationScriptPlayable> CreateMirrorNodeOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationLayerMixerPlayable, AnimationScriptPlayable, int> ConnectMirrorNodeToLayerMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationMixerPlayable, AnimationScriptPlayable, int> ConnectMirrorNodeToMixerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationScriptPlayable, AnimationClipPlayable> ConnectAnimPlayerToMirrorNodeOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationLayerMixerPlayable, int> DisconnectLayerMixerLayerOverwrite { get; set; }

		public static Action<PlayableGraph, AnimationMixerPlayable, int> DisconnectMixerLayerOverwrite { get; set; }

		public static Action<AnimationLayerMixerPlayable, int, bool> SetLayerMixerLayerAddictiveOverwrite { get; set; }

		public static Action<AnimationLayerMixerPlayable, int, AvatarMask> SetLayerMixerLayerAvatarMaskOverwrite { get; set; }

		public static Action<AnimationLayerMixerPlayable, int, float> SetLayerMixerLayerWeightOverwrite { get; set; }

		public static Action<AnimationMixerPlayable, int, float> SetMixerLayerWeightOverwrite { get; set; }

		public static Action<PlayableGraph, Playable> DestoryNodeOverwrite { get; set; }

		public static AnimationClipPlayable CreateAnimPlayerNode(PlayableGraph graph, AnimationClip clip)
		{
			try
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return StoryFlowAnimFuncManager.CreateAnimPlayerNodeOverwrite(graph, clip);
					case 2:
						return AnimationClipPlayable.Create((graph), (AnimationClip)(clip));
					}
					num = ((StoryFlowAnimFuncManager.CreateAnimPlayerNodeOverwrite == null) ? 2 : 0);
				}
			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public static AnimatorControllerPlayable CreateRuntimeAnimatorControllerPlayerNode(PlayableGraph graph, RuntimeAnimatorController controller)
		{
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return StoryFlowAnimFuncManager.CreateRuntimeAnimatorControllerNodeOverwrite(graph, controller);
					case 1:
						return AnimatorControllerPlayable.Create((graph), (RuntimeAnimatorController)(controller));
					}
					num = ((StoryFlowAnimFuncManager.CreateRuntimeAnimatorControllerNodeOverwrite != null) ? 2 : 1);
				}
			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public static AnimationLayerMixerPlayable CreateLayerAnimMixerNode(PlayableGraph graph, int layerCount)
		{
			try
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return StoryFlowAnimFuncManager.CreateLayerAnimMixerNodeOverwrite(graph, layerCount);
					case 0:
						return AnimationLayerMixerPlayable.Create((graph), (layerCount));
					}
					num = ((StoryFlowAnimFuncManager.CreateLayerAnimMixerNodeOverwrite == null) ? 0 : 1);
				}
			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public static AnimationMixerPlayable CreateAnimMixerNode(PlayableGraph graph, int layerCount)
		{
			try
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return StoryFlowAnimFuncManager.CreateAnimMixerNodeOverwrite(graph, layerCount);
					case 0:
						return AnimationMixerPlayable.Create((graph), (layerCount));
					}
					num = ((StoryFlowAnimFuncManager.CreateAnimMixerNodeOverwrite != null) ? 1 : 0);
				}
			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public static AnimationScriptPlayable CreateMirrorNode(PlayableGraph graph, MirrorPoseJob job)
		{
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return StoryFlowAnimFuncManager.CreateMirrorNodeOverwrite(graph, job);
					case 2:
						return AnimationScriptPlayable.Create((graph), (job), (1));
					}
					num = ((StoryFlowAnimFuncManager.CreateMirrorNodeOverwrite != null) ? 1 : 2);
				}
			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectAnimPlayerToLayerMixer(PlayableGraph graph, AnimationLayerMixerPlayable animMixer, AnimationClipPlayable animPlayer, int layerIndex)
		{
			try
			{
							goto __obf_state_53_default;
				__obf_state_53_1:
					StoryFlowAnimFuncManager.ConnectAnimPlayerToLayerMixerOverwrite(graph, animMixer, animPlayer, layerIndex);
					goto IL_0037;
				__obf_state_53_default:
					if (StoryFlowAnimFuncManager.ConnectAnimPlayerToLayerMixerOverwrite != null)
					{
						goto __obf_state_53_1;
					}
					goto IL_0037;
				__obf_state_53_2:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((animPlayer), (0), (animMixer), (layerIndex));
						return;
					}
				IL_0037:
					goto __obf_state_53_2;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectControllerToLayerMixer(PlayableGraph graph, AnimationLayerMixerPlayable animMixer, AnimatorControllerPlayable controller, int layerIndex)
		{
			try
			{
							goto __obf_state_54_default;
				__obf_state_54_default:
					if (StoryFlowAnimFuncManager.ConnectControllerToLayerMixerOverwrite != null)
					{
						goto __obf_state_54_2;
					}
					goto IL_001a;
				__obf_state_54_2:
					StoryFlowAnimFuncManager.ConnectControllerToLayerMixerOverwrite(graph, animMixer, controller, layerIndex);
					goto IL_001a;
				__obf_state_54_0:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((controller), (0), (animMixer), (layerIndex));
						return;
					}
				IL_001a:
					goto __obf_state_54_0;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectAnimPlayerToMixer(PlayableGraph graph, AnimationMixerPlayable animMixer, AnimationClipPlayable animPlayer, int layerIndex)
		{
			try
			{
							goto __obf_state_55_default;
				__obf_state_55_0:
					StoryFlowAnimFuncManager.ConnectAnimPlayerToMixerOverwrite(graph, animMixer, animPlayer, layerIndex);
					goto IL_004d;
				__obf_state_55_default:
					if (StoryFlowAnimFuncManager.ConnectAnimPlayerToMixerOverwrite != null)
					{
						goto __obf_state_55_0;
					}
					goto IL_004d;
				__obf_state_55_1:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((animPlayer), (0), (animMixer), (layerIndex));
						return;
					}
				IL_004d:
					goto __obf_state_55_1;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectControllerToMixer(PlayableGraph graph, AnimationMixerPlayable animMixer, AnimatorControllerPlayable controller, int layerIndex)
		{
			try
			{
							goto __obf_state_56_default;
				__obf_state_56_default:
					if (StoryFlowAnimFuncManager.ConnectControllerToMixerOverwrite != null)
					{
						goto __obf_state_56_1;
					}
					goto IL_004d;
				__obf_state_56_1:
					StoryFlowAnimFuncManager.ConnectControllerToMixerOverwrite(graph, animMixer, controller, layerIndex);
					goto IL_004d;
				__obf_state_56_0:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((controller), (0), (animMixer), (layerIndex));
						return;
					}
				IL_004d:
					goto __obf_state_56_0;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectLayerMixerToLayerMixer(PlayableGraph graph, AnimationLayerMixerPlayable animMixer, AnimationLayerMixerPlayable animMixerChild, int layerIndex)
		{
			try
			{
							goto __obf_state_57_default;
				__obf_state_57_default:
					if (StoryFlowAnimFuncManager.ConnectLayerMixerToLayerMixerOverwrite != null)
					{
						goto __obf_state_57_0;
					}
					goto IL_004d;
				__obf_state_57_0:
					StoryFlowAnimFuncManager.ConnectLayerMixerToLayerMixerOverwrite(graph, animMixer, animMixerChild, layerIndex);
					goto IL_004d;
				__obf_state_57_1:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((animMixerChild), (0), (animMixer), (layerIndex));
						return;
					}
				IL_004d:
					goto __obf_state_57_1;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectMixerToLayerMixer(PlayableGraph graph, AnimationLayerMixerPlayable animMixer, AnimationMixerPlayable animMixerChild, int layerIndex)
		{
			try
			{
							goto __obf_state_58_default;
				__obf_state_58_default:
					if (StoryFlowAnimFuncManager.ConnectMixerToLayerMixerOverwrite != null)
					{
						goto __obf_state_58_1;
					}
					goto IL_004d;
				__obf_state_58_1:
					StoryFlowAnimFuncManager.ConnectMixerToLayerMixerOverwrite(graph, animMixer, animMixerChild, layerIndex);
					goto IL_004d;
				__obf_state_58_2:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((animMixerChild), (0), (animMixer), (layerIndex));
						return;
					}
				IL_004d:
					goto __obf_state_58_2;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectLayerMixerToMixer(PlayableGraph graph, AnimationMixerPlayable animMixer, AnimationLayerMixerPlayable animMixerChild, int layerIndex)
		{
			try
			{
							goto __obf_state_59_default;
				__obf_state_59_default:
					if (StoryFlowAnimFuncManager.ConnectLayerMixerToMixerOverwrite != null)
					{
						goto __obf_state_59_2;
					}
					goto IL_0022;
				__obf_state_59_2:
					StoryFlowAnimFuncManager.ConnectLayerMixerToMixerOverwrite(graph, animMixer, animMixerChild, layerIndex);
					goto IL_0022;
				__obf_state_59_0:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((animMixerChild), (0), (animMixer), (layerIndex));
						return;
					}
				IL_0022:
					goto __obf_state_59_0;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectMixerToMixer(PlayableGraph graph, AnimationMixerPlayable animMixer, AnimationMixerPlayable animMixerChild, int layerIndex)
		{
			try
			{
							goto __obf_state_60_default;
				__obf_state_60_default:
					if (StoryFlowAnimFuncManager.ConnectMixerToMixerOverwrite != null)
					{
						goto __obf_state_60_0;
					}
					goto IL_0038;
				__obf_state_60_0:
					StoryFlowAnimFuncManager.ConnectMixerToMixerOverwrite(graph, animMixer, animMixerChild, layerIndex);
					goto IL_0038;
				__obf_state_60_2:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((animMixerChild), (0), (animMixer), (layerIndex));
						return;
					}
				IL_0038:
					goto __obf_state_60_2;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectMirrorNodeToLayerMixer(PlayableGraph graph, AnimationLayerMixerPlayable animMixer, AnimationScriptPlayable mirrorNode, int layerIndex)
		{
			try
			{
							goto __obf_state_61_default;
				__obf_state_61_1:
					StoryFlowAnimFuncManager.ConnectMirrorNodeToLayerMixerOverwrite(graph, animMixer, mirrorNode, layerIndex);
					goto IL_001a;
				__obf_state_61_default:
					if (StoryFlowAnimFuncManager.ConnectMirrorNodeToLayerMixerOverwrite != null)
					{
						goto __obf_state_61_1;
					}
					goto IL_001a;
				__obf_state_61_0:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((mirrorNode), (0), (animMixer), (layerIndex));
						return;
					}
				IL_001a:
					goto __obf_state_61_0;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectMirrorNodeToMixer(PlayableGraph graph, AnimationMixerPlayable animMixer, AnimationScriptPlayable mirrorNode, int layerIndex)
		{
			try
			{
							goto __obf_state_62_default;
				__obf_state_62_default:
					if (StoryFlowAnimFuncManager.ConnectMirrorNodeToMixerOverwrite != null)
					{
						goto __obf_state_62_0;
					}
					goto IL_0030;
				__obf_state_62_0:
					StoryFlowAnimFuncManager.ConnectMirrorNodeToMixerOverwrite(graph, animMixer, mirrorNode, layerIndex);
					goto IL_0030;
				__obf_state_62_1:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((mirrorNode), (0), (animMixer), (layerIndex));
						return;
					}
				IL_0030:
					goto __obf_state_62_1;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void ConnectAnimPlayerToMirrorNode(PlayableGraph graph, AnimationScriptPlayable mirrorNode, AnimationClipPlayable animPlayer)
		{
			try
			{
							goto __obf_state_63_default;
				__obf_state_63_default:
					if (StoryFlowAnimFuncManager.ConnectAnimPlayerToMirrorNodeOverwrite != null)
					{
						goto __obf_state_63_0;
					}
					goto IL_0030;
				__obf_state_63_0:
					StoryFlowAnimFuncManager.ConnectAnimPlayerToMirrorNodeOverwrite(graph, mirrorNode, animPlayer);
					goto IL_0030;
				__obf_state_63_2:
					{
						((PlayableGraph*)((nint)(&graph)))->Connect((animPlayer), (0), (mirrorNode), (0));
						return;
					}
				IL_0030:
					goto __obf_state_63_2;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void DisconnectLayerMixerLayer(PlayableGraph graph, AnimationLayerMixerPlayable animMixer, int layerIndex)
		{
			try
			{
							goto __obf_state_64_default;
				__obf_state_64_default:
					if (StoryFlowAnimFuncManager.DisconnectLayerMixerLayerOverwrite != null)
					{
						goto __obf_state_64_2;
					}
					goto IL_0038;
				__obf_state_64_2:
					StoryFlowAnimFuncManager.DisconnectLayerMixerLayerOverwrite(graph, animMixer, layerIndex);
					goto IL_0038;
				__obf_state_64_0:
					{
						((PlayableGraph*)((nint)(&graph)))->Disconnect((animMixer), (layerIndex));
						return;
					}
				IL_0038:
					goto __obf_state_64_0;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void DisconnectMixerLayer(PlayableGraph graph, AnimationMixerPlayable animMixer, int layerIndex)
		{
			try
			{
							goto __obf_state_65_default;
				__obf_state_65_default:
					if (StoryFlowAnimFuncManager.DisconnectMixerLayerOverwrite != null)
					{
						goto __obf_state_65_0;
					}
					goto IL_004c;
				__obf_state_65_0:
					StoryFlowAnimFuncManager.DisconnectMixerLayerOverwrite(graph, animMixer, layerIndex);
					goto IL_004c;
				__obf_state_65_1:
					{
						((PlayableGraph*)((nint)(&graph)))->Disconnect((animMixer), (layerIndex));
						return;
					}
				IL_004c:
					goto __obf_state_65_1;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void SetLayerMixerLayerAddictive(AnimationLayerMixerPlayable animMixer, int layerIndex, bool isAddictive)
		{
			try
			{
							goto __obf_state_66_default;
				__obf_state_66_0:
					StoryFlowAnimFuncManager.SetLayerMixerLayerAddictiveOverwrite(animMixer, layerIndex, isAddictive);
					goto IL_004c;
				__obf_state_66_default:
					if (StoryFlowAnimFuncManager.SetLayerMixerLayerAddictiveOverwrite != null)
					{
						goto __obf_state_66_0;
					}
					goto IL_004c;
				__obf_state_66_2:
					{
						((AnimationLayerMixerPlayable*)((nint)(&animMixer)))->SetLayerAdditive(((uint)layerIndex), ((isAddictive ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
				IL_004c:
					goto __obf_state_66_2;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void SetLayerMixerLayerAvatarMask(AnimationLayerMixerPlayable animMixer, int layerIndex, AvatarMask mask)
		{
			try
			{
							goto __obf_state_67_default;
				__obf_state_67_1:
					StoryFlowAnimFuncManager.SetLayerMixerLayerAvatarMaskOverwrite(animMixer, layerIndex, mask);
					goto IL_001a;
				__obf_state_67_default:
					if (StoryFlowAnimFuncManager.SetLayerMixerLayerAvatarMaskOverwrite != null)
					{
						goto __obf_state_67_1;
					}
					goto IL_001a;
				__obf_state_67_0:
					{
						((AnimationLayerMixerPlayable*)((nint)(&animMixer)))->SetLayerMaskFromAvatarMask(((uint)layerIndex), (AvatarMask)(mask));
						return;
					}
				IL_001a:
					goto __obf_state_67_0;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public static void SetLayerMixerLayerWeight(AnimationLayerMixerPlayable animMixer, int layerIndex, float weight)
		{
			try
			{
							goto __obf_state_68_default;
				__obf_state_68_default:
					if (StoryFlowAnimFuncManager.SetLayerMixerLayerWeightOverwrite != null)
					{
						goto __obf_state_68_2;
					}
					goto IL_004c;
				__obf_state_68_2:
					StoryFlowAnimFuncManager.SetLayerMixerLayerWeightOverwrite(animMixer, layerIndex, weight);
					goto IL_004c;
				__obf_state_68_1:
					{
						(animMixer).SetInputWeight((layerIndex), (weight));
						return;
					}
				IL_004c:
					goto __obf_state_68_1;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public static void SetMixerLayerWeight(AnimationMixerPlayable animMixer, int layerIndex, float weight)
		{
			try
			{
							goto __obf_state_69_default;
				__obf_state_69_default:
					if (StoryFlowAnimFuncManager.SetMixerLayerWeightOverwrite != null)
					{
						goto __obf_state_69_0;
					}
					goto IL_0038;
				__obf_state_69_0:
					StoryFlowAnimFuncManager.SetMixerLayerWeightOverwrite(animMixer, layerIndex, weight);
					goto IL_0038;
				__obf_state_69_2:
					{
						(animMixer).SetInputWeight((layerIndex), (weight));
						return;
					}
				IL_0038:
					goto __obf_state_69_2;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}

		public unsafe static void DestoryNode(PlayableGraph graph, Playable node)
		{
			try
			{
							goto __obf_state_70_default;
				__obf_state_70_default:
					if (StoryFlowAnimFuncManager.DestoryNodeOverwrite != null)
					{
						goto __obf_state_70_2;
					}
					goto IL_001a;
				__obf_state_70_2:
					StoryFlowAnimFuncManager.DestoryNodeOverwrite(graph, node);
					goto IL_001a;
				__obf_state_70_0:
					{
						((PlayableGraph*)((nint)(&graph)))->DestroyPlayable((node));
						return;
					}
				IL_001a:
					goto __obf_state_70_0;


			}
			catch (Exception value)
			{
				switch (0)
				{
				default:
					Console.WriteLine(value);
					throw;
				}
			}
		}
	}
}
