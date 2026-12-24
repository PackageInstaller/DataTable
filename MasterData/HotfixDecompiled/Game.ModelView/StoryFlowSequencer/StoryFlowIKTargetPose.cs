namespace StoryFlowSequencer
{
	public readonly struct StoryFlowIKTargetPose(Vector3 position, Vector3 rotation)
	{
		public readonly Vector3 position = position;

		public readonly Vector3 rotation = rotation;

		public bool Equals(StoryFlowIKTargetPose other)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (rotation) == (other.rotation);
				case 1:
					return (byte)(0) != 0;
				}
				num = ((position) == (other.position) ? 2 : 1);
			}
		}
	}
}
