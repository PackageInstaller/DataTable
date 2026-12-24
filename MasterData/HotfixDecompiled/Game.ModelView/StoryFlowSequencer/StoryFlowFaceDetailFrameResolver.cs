namespace StoryFlowSequencer
{
	internal sealed class StoryFlowFaceDetailFrameResolver
	{
		public unsafe StoryFlowResolvedFaceDetailFrame Resolve(IList<StoryFlowFaceDetailSubmission> submissions)
		{
			int num;
			if (submissions != null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00ba;
			IL_00ba:
			num = 0;
			goto IL_000b;
			IL_000b:
			StoryFlowFaceDetailSubmission storyFlowFaceDetailSubmission = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					return StoryFlowResolvedFaceDetailFrame.CreateInvalid();
				case 1:
					storyFlowFaceDetailSubmission = submissions[num5];
					goto IL_0052;
				case 7:
					storyFlowFaceDetailSubmission = submissions[submissions.Count - (1)];
					num5 = ExprUtility.Subtract((submissions.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00c5;
				case 2:
				{
					int faceDetailId = storyFlowFaceDetailSubmission.faceDetailId;
					if (!((StoryFlowFaceDetailSubmission*)((nint)(&storyFlowFaceDetailSubmission)))->hasFaceDetail)
					{
						num4 = faceDetailId;
						num = 10;
					}
					else
					{
						num4 = faceDetailId;
						num = 6;
					}
					continue;
				}
				case 9:
					if (num5 >= 0)
					{
						num = 3;
						continue;
					}
					goto IL_0052;
				case 6:
					num3 = num4;
					obj2 = storyFlowFaceDetailSubmission.assetKey;
					goto IL_0193;
				case 3:
				{
					StoryFlowFaceDetailSubmission storyFlowFaceDetailSubmission2 = submissions[num5];
					num = (((StoryFlowFaceDetailSubmission*)((nint)(&storyFlowFaceDetailSubmission2)))->hasFaceDetail ? 1 : 5);
					continue;
				}
				case 5:
					num5 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c5;
				case 10:
					num3 = num4;
					obj2 = null;
					goto IL_0193;
				case 8:
					{
						return StoryFlowResolvedFaceDetailFrame.CreateSingle((num2), (string)(obj), in *(StoryFlowFaceDetailParams*)((UIntPtr)(&storyFlowFaceDetailSubmission.faceDetailParams)));
					}
					IL_00c5:
					num = 9;
					continue;
					IL_0193:
					obj = obj2;
					num2 = num3;
					num = 8;
					continue;
					IL_0052:
					num = 2;
					continue;
				}
				if (submissions.Count != 0)
				{
					num = 7;
					continue;
				}
				break;
			}
			goto IL_00ba;
		}
	}
}
