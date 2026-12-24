namespace StoryFlowSys
{
	public struct HandIKResult
	{
		public bool HasResult;

		public Vector3 IKPosition;

		public float PositionWeight;

		public Vector3 HintPosition;

		public float HintWeight;

		public static HandIKResult Empty => new HandIKResult
		{
			HasResult = ((byte)(0) != 0)
		};
	}
}
