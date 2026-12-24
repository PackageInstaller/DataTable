namespace StoryFlowSequencer
{
	internal static class StoryFlowCameraMoveBlendExpander
	{
		public unsafe static StoryFlowResolvedCameraFrame Expand(IStoryFlowCameraBackend backend, IList<StoryFlowCameraClipState> states, StoryFlowResolvedCameraFrame frame)
		{
			if (backend == null || states == null)
			{
				return frame;
			}
			int num = 2;
			IStoryFlowCameraHandle storyFlowCameraHandle = default;
			IStoryFlowCameraHandle storyFlowCameraHandle2 = default;
			float num2 = default;
			int num3 = default;
			StoryFlowCameraClipState storyFlowCameraClipState = default;
			IStoryFlowCameraHandle storyFlowCameraHandle3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (frame.isValid)
					{
						num = 12;
						break;
					}
					goto IL_00c0;
				case 8:
					return StoryFlowResolvedCameraFrame.CreateBlend((IStoryFlowCameraHandle)(storyFlowCameraHandle), (IStoryFlowCameraHandle)(storyFlowCameraHandle2), (num2));
				default:
					num3 = 0;
					goto IL_0196;
				case 1:
					if (((IStoryFlowCameraBackend)(backend)).IsSameCamera((IStoryFlowCameraHandle)(frame.camA), (IStoryFlowCameraHandle)(storyFlowCameraHandle2)))
					{
						num = 10;
						break;
					}
					return frame;
				case 3:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0196;
				case 13:
					if (((IStoryFlowCameraBackend)(backend)).TryGetMoveBaseCameraHandle((storyFlowCameraClipState.key), out *(IStoryFlowCameraHandle*)((UIntPtr)(&storyFlowCameraHandle))))
					{
						num = 0;
						break;
					}
					goto IL_018a;
				case 0:
					if (((IStoryFlowCameraBackend)(backend)).TryGetCameraHandle((storyFlowCameraClipState.key), out *(IStoryFlowCameraHandle*)((UIntPtr)(&storyFlowCameraHandle2))))
					{
						num = 7;
						break;
					}
					goto IL_018a;
				case 6:
					storyFlowCameraClipState = states[num3];
					if (storyFlowCameraClipState.characterAnchorData.move.enabled)
					{
						num = 13;
						break;
					}
					goto IL_018a;
				case 4:
					return StoryFlowResolvedCameraFrame.CreateBlend((IStoryFlowCameraHandle)(frame.camA), (IStoryFlowCameraHandle)(storyFlowCameraHandle3), (frame.weightB));
				case 11:
					if (num3 < states.Count)
					{
						num = 6;
						break;
					}
					return frame;
				case 10:
					return StoryFlowResolvedCameraFrame.CreateBlend((IStoryFlowCameraHandle)(storyFlowCameraHandle3), (IStoryFlowCameraHandle)(frame.camB), (frame.weightB));
				case 9:
					storyFlowCameraHandle3 = ((IStoryFlowCameraBackend)(backend)).CreateMoveBlendTargetHandle();
					((IStoryFlowCameraBackend)(backend)).UpdateBlendTarget((IStoryFlowCameraHandle)(storyFlowCameraHandle3), (IStoryFlowCameraHandle)(storyFlowCameraHandle), (IStoryFlowCameraHandle)(storyFlowCameraHandle2), (num2), (IStoryFlowCameraBrain)(null));
					num = ((!((IStoryFlowCameraBackend)(backend)).IsSameCamera((IStoryFlowCameraHandle)(frame.camB), (IStoryFlowCameraHandle)(storyFlowCameraHandle2))) ? 1 : 4);
					break;
				case 12:
					if (((IStoryFlowCameraBackend)(backend)).IsSameCamera((IStoryFlowCameraHandle)(frame.singleCamera), (IStoryFlowCameraHandle)(storyFlowCameraHandle2)))
					{
						num = 8;
						break;
					}
					goto IL_00c0;
				case 7:
					{
						StoryFlowCameraMoveData move = storyFlowCameraClipState.characterAnchorData.move;
						num2 = ((StoryFlowCameraMoveData*)((nint)(&move)))->EvaluateWeight((storyFlowCameraClipState.sampleTime));
						num = ((!frame.isBlend) ? 5 : 9);
						break;
					}
					IL_018a:
					num = 3;
					break;
					IL_00c0:
					return frame;
					IL_0196:
					num = 11;
					break;
				}
			}
		}
	}
}
