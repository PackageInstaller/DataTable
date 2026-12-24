namespace StoryFlowSequencer
{
	internal sealed class StoryFlowLookAtFrameResolver
	{
		public StoryFlowResolvedLookAtFrame Resolve(IList<StoryFlowLookAtSubmission> submissions)
		{
			int num;
			if (submissions != null)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_007a;
			IL_007a:
			num = 5;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			StoryFlowLookAtSubmission storyFlowLookAtSubmission = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(submissions[num2].resolvedTarget) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0037;
				case 2:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					goto IL_0054;
				case 5:
					return StoryFlowResolvedLookAtFrame.CreateInvalid();
				case 1:
					if (submissions[num2].hasTarget)
					{
						num = 0;
						continue;
					}
					goto IL_0037;
				case 3:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0082;
				case 4:
					storyFlowLookAtSubmission = submissions[num2];
					goto IL_0054;
				case 7:
					storyFlowLookAtSubmission = submissions[ExprUtility.Subtract((submissions.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))];
					num2 = ExprUtility.Subtract((submissions.Count), (1));
					goto IL_0082;
				case 8:
					{
						return StoryFlowResolvedLookAtFrame.CreateSingle((Transform)(storyFlowLookAtSubmission.resolvedTarget), (storyFlowLookAtSubmission.clipKey), (storyFlowLookAtSubmission.lookAtParams), ((storyFlowLookAtSubmission.recaptureReferencePose ? ((byte)1) : ((byte)0))) != 0);
					}
					IL_0082:
					num = 2;
					continue;
					IL_0054:
					num = 8;
					continue;
					IL_0037:
					num = 3;
					continue;
				}
				if (submissions.Count != 0)
				{
					num = 7;
					continue;
				}
				break;
			}
			goto IL_007a;
		}
	}
}
