namespace StoryFlowSequencer
{
	public static class StoryFlowMirrorPoseUtility
	{
		public static Quaternion GetBoneBasisCorrection(StoryFlowMirrorFlipAxis boneReflectionAxis)
		{
			return (boneReflectionAxis switch
			{
				StoryFlowMirrorFlipAxis.Y => 3, 
				StoryFlowMirrorFlipAxis.Z => 1, 
				StoryFlowMirrorFlipAxis.X => 2, 
				_ => 0, 
			}) switch
			{
				3 => new Quaternion(1913848805, 1913848805, 1908845755, 1913848805), 
				1 => new Quaternion(1913848805, 1908845755, 1913848805, 1913848805), 
				0 => throw new ArgumentOutOfRangeException("boneReflectionAxis"), 
				_ => Quaternion.identity, 
			};
		}

		public static Vector3 MirrorPosition(Vector3 position)
		{
			return new Vector3(0f - position.x, position.y, position.z);
		}

		public static Quaternion MirrorRotation(Quaternion rotation, Quaternion boneBasisCorrection)
		{
			return new Quaternion(rotation.x, 0f - rotation.y, 0f - rotation.z, rotation.w) * boneBasisCorrection;
		}
	}
}
