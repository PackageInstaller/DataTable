namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransformState(bool hasPosition, Vector3 position, bool hasRotation, Quaternion rotation)
	{
		public readonly bool isValid = (byte)ExprUtility.Or((hasPosition ? 1 : 0), (hasRotation ? 1 : 0)) != 0;

		public readonly bool hasPosition = hasPosition;

		public readonly Vector3 position = position;

		public readonly bool hasRotation = hasRotation;

		public readonly Quaternion rotation = rotation;

		public static StoryFlowTransformState Invalid => default;

		public static StoryFlowTransformState PositionRotation(Vector3 position, Quaternion rotation)
		{
			return new StoryFlowTransformState((byte)(1) != 0, position, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, rotation);
		}

		public static StoryFlowTransformState Position(Vector3 position)
		{
			return new StoryFlowTransformState((byte)(1) != 0, position, (byte)(0) != 0, default);
		}

		public static StoryFlowTransformState Rotation(Quaternion rotation)
		{
			return new StoryFlowTransformState((byte)(0) != 0, default, (byte)(1) != 0, rotation);
		}
	}
}
