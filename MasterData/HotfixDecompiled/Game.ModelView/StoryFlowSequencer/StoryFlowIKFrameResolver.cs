namespace StoryFlowSequencer
{
	internal sealed class StoryFlowIKFrameResolver
	{
		public struct LayerWinner
		{
			public StoryFlowIKSubmission submission;

			public bool hasWinner;

			public static LayerWinner None => default;

			public void Offer(in StoryFlowIKSubmission candidate)
			{
								goto __obf_state_104_default;
				__obf_state_104_1:
					if (candidate.weight >= submission.weight)
					{
						goto IL_0068;
					}
					return;
				__obf_state_104_0:
					submission = candidate;
					hasWinner = (byte)(1) != 0;
					return;
				__obf_state_104_default:
					{
						if (hasWinner)
						{
							goto __obf_state_104_1;
						}
						goto IL_0068;
					}
				IL_0068:
					goto __obf_state_104_0;


			}
		}

		public unsafe void Resolve(IReadOnlyList<StoryFlowIKSubmission> pending, out LayerWinner sitHeight, out LayerWinner hand, out LayerWinner fullBody, out LayerWinner additive)
		{
			int num = 3;
			int num2 = default;
			StoryFlowIKSubmission storyFlowIKSubmission = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 5:
					((StoryFlowIKFrameResolver.LayerWinner*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref hand)))->Offer(in *(StoryFlowIKSubmission*)((UIntPtr)(&storyFlowIKSubmission)));
					goto IL_002e;
				case 0:
					((StoryFlowIKFrameResolver.LayerWinner*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref fullBody)))->Offer(in *(StoryFlowIKSubmission*)((UIntPtr)(&storyFlowIKSubmission)));
					goto IL_002e;
				default:
					sitHeight = StoryFlowIKFrameResolver.LayerWinner.None;
					hand = StoryFlowIKFrameResolver.LayerWinner.None;
					fullBody = StoryFlowIKFrameResolver.LayerWinner.None;
					additive = StoryFlowIKFrameResolver.LayerWinner.None;
					num2 = 0;
					break;
				case 2:
					((StoryFlowIKFrameResolver.LayerWinner*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sitHeight)))->Offer(in *(StoryFlowIKSubmission*)((UIntPtr)(&storyFlowIKSubmission)));
					goto IL_002e;
				case 6:
					((StoryFlowIKFrameResolver.LayerWinner*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref additive)))->Offer(in *(StoryFlowIKSubmission*)((UIntPtr)(&storyFlowIKSubmission)));
					goto IL_002e;
				case 4:
					if (num2 < pending.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						storyFlowIKSubmission = pending[num2];
						switch (storyFlowIKSubmission.layer)
						{
						case StoryFlowIKLayerKind.Additive:
							num = 6;
							continue;
						case StoryFlowIKLayerKind.HandCorrection:
							num = 5;
							continue;
						case StoryFlowIKLayerKind.FullBody:
							num = 0;
							continue;
						case StoryFlowIKLayerKind.SitHeight:
							num = 2;
							continue;
						}
						goto IL_002e;
					}
					IL_002e:
					num = 7;
					continue;
				}
				num = 4;
			}
		}
	}
}
