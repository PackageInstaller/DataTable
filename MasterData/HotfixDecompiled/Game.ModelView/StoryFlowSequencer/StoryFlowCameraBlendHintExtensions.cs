namespace StoryFlowSequencer
{
	public static class StoryFlowCameraBlendHintExtensions
	{
		public static CinemachineVirtualCameraBase.BlendHint ToCinemachineBlendHint(this StoryFlowCameraBlendHint hint)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (CinemachineVirtualCameraBase.BlendHint)ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					return (CinemachineVirtualCameraBase.BlendHint)ExprUtility.Multiply((-1691519837), (0));
				}
				switch (ExprUtility.Subtract(((int)hint), (1)))
				{
				case 2:
					return (CinemachineVirtualCameraBase.BlendHint)3;
				case 1:
					return (CinemachineVirtualCameraBase.BlendHint)2;
				default:
					num = 2;
					break;
				case 0:
					num = 1;
					break;
				}
			}
		}
	}
}
