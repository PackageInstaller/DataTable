namespace Slate.ActionClips
{
	internal static class StoryFlowHandheldSubmissionBuilder
	{
		internal readonly struct ResolvedHandheldAsset(GameObject prefab, AnimationClip objectAnimation, AnimationClip handOverrideAnimation, string anchorName, Vector3 positionOffset, Vector3 rotationOffset, Vector3 localScale, StoryFlowHandOverrideTargets overrideTargets, bool isValid)
		{
			public readonly GameObject prefab = prefab;

			public readonly AnimationClip objectAnimation = objectAnimation;

			public readonly AnimationClip handOverrideAnimation = handOverrideAnimation;

			public readonly string anchorName = anchorName;

			public readonly Vector3 positionOffset = positionOffset;

			public readonly Vector3 rotationOffset = rotationOffset;

			public readonly Vector3 localScale = localScale;

			public readonly StoryFlowHandOverrideTargets overrideTargets = overrideTargets;

			public readonly bool isValid = isValid;
		}

		internal unsafe static StoryFlowHandheldSlotState BuildSlotState(int slotId, in ResolvedHandheldAsset asset, int objectStateStart, int objectStateCount, in StoryFlowHandheldHandOverrideConfig handOverride)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return StoryFlowHandheldSlotState.CreateEmpty((slotId));
				default:
					num = (asset.isValid ? 1 : 0);
					break;
				case 1:
				{
					StoryFlowHandheldAttachment attachment = StoryFlowHandheldSubmissionBuilder.CreateAttachment(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref asset)));
					return new StoryFlowHandheldSlotState(slotId, ((StoryFlowHandheldAttachment*)((nint)(&attachment)))->CreateInstanceKey(), attachment, objectStateStart, objectStateCount, handOverride, (byte)(0) != 0);
				}
				}
			}
		}

		internal static StoryFlowHandheldAttachment CreateAttachment(in ResolvedHandheldAsset asset)
		{
			return new StoryFlowHandheldAttachment(asset.prefab, asset.anchorName, asset.positionOffset, asset.rotationOffset, asset.localScale);
		}

		internal unsafe static StoryFlowHandheldInstanceKey ResolveInstanceKey(in ResolvedHandheldAsset asset)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!asset.isValid) ? 1 : 0);
					break;
				case 1:
					return default;
				case 0:
				{
					StoryFlowHandheldAttachment storyFlowHandheldAttachment = StoryFlowHandheldSubmissionBuilder.CreateAttachment(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref asset)));
					return ((StoryFlowHandheldAttachment*)((nint)(&storyFlowHandheldAttachment)))->CreateInstanceKey();
				}
				}
			}
		}

		internal static StoryFlowHandheldSlotState BuildEmptySlotState(int slotId)
		{
			return StoryFlowHandheldSlotState.CreateEmpty((slotId));
		}

		internal static StoryFlowHandheldHandOverrideConfig BuildHandOverride(in ResolvedHandheldAsset asset, int clipStateStart, int clipStateCount)
		{
						goto __obf_state_683_default;
			__obf_state_683_1:
				if (clipStateCount <= 0)
				{
					goto IL_0048;
				}
				goto __obf_state_683_3;
			__obf_state_683_default:
				if (asset.isValid)
				{
					goto __obf_state_683_5;
				}
				goto IL_0048;
			__obf_state_683_4:
				if (asset.overrideTargets != StoryFlowHandOverrideTargets.None)
				{
					goto __obf_state_683_1;
				}
				goto IL_0048;
			__obf_state_683_5:
				if (!(UnityEngine.Object)(asset.handOverrideAnimation) == (UnityEngine.Object)(null))
				{
					goto __obf_state_683_4;
				}
				goto IL_0048;
			__obf_state_683_0:
				return default;
			__obf_state_683_3:
				{
					return new StoryFlowHandheldHandOverrideConfig(asset.overrideTargets, clipStateStart, clipStateCount);
				}
			IL_0048:
				goto __obf_state_683_0;


		}
	}
}
