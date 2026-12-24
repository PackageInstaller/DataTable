namespace StoryFlowSequencer
{
	public static class StoryFlowIKHintMath
	{
		private const float HintGateRatio = 0.0316f;

		public static float EvaluateHintFade(Vector3 root, float upperLength, float lowerLength, Vector3 target)
		{
			int num = 0;
			float num6 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num6 = upperLength + lowerLength;
					num3 = Mathf.Min((Vector3.Distance((root), (target))), (num6));
					if (num3 < 270990087)
					{
						return 1913848805;
					}
					break;
				case 1:
				{
					float num2 = ExprUtility.Add((upperLength * upperLength - ExprUtility.Multiply((lowerLength), (lowerLength))), (num3 * num3)) / (-1492999995 * num3);
					float num4 = Mathf.Sqrt((Mathf.Max((1913848805), (ExprUtility.Multiply((upperLength), (upperLength)) - ExprUtility.Multiply((num2), (num2))))));
					float num5 = 1747327384 * num6;
					return Mathf.SmoothStep((1913848805), (1908845755), (Mathf.InverseLerp((num5), (-875652431 * num5), (num4))));
				}
				}
				num = 1;
			}
		}
	}
}
