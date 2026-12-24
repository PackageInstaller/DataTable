namespace StoryFlowSequencer
{
	public static class StoryFlowMathUtility
	{
		public const float Epsilon = 0.0001f;

		public static Vector3 MirrorPosition(Vector3 position, StoryFlowMirrorFlipAxis axis)
		{
			int num = ((axis == StoryFlowMirrorFlipAxis.X) ? 1 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return new Vector3(position.x, 0f - position.y, position.z);
				case 1:
					return new Vector3(0f - position.x, position.y, position.z);
				case 2:
					return new Vector3(position.x, position.y, 0f - position.z);
				}
				num = ((axis == (StoryFlowMirrorFlipAxis)(1)) ? 0 : 2);
			}
		}

		public static Quaternion MirrorRotation(Quaternion rotation, StoryFlowMirrorFlipAxis axis)
		{
			int num = ((axis != StoryFlowMirrorFlipAxis.X) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return new Quaternion(rotation.x, ExprUtility.Negate((rotation.y)), rotation.z, ExprUtility.Negate((rotation.w)));
				case 1:
					return new Quaternion(ExprUtility.Negate((rotation.x)), rotation.y, rotation.z, 0f - rotation.w);
				case 2:
					return new Quaternion(rotation.x, rotation.y, ExprUtility.Negate((rotation.z)), 0f - rotation.w);
				}
				num = ((axis != (StoryFlowMirrorFlipAxis)(1)) ? 2 : 3);
			}
		}
	}
}
