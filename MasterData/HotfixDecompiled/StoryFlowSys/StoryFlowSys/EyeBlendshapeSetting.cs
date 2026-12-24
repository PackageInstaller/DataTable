namespace StoryFlowSys
{
	[Serializable]
	public struct EyeBlendshapeSetting
	{
		public string LookOutLeft;

		public string LookInLeft;

		public string LookUpLeft;

		public string LookDownLeft;

		public string LookOutRight;

		public string LookInRight;

		public string LookUpRight;

		public string LookDownRight;

		public Vector2 LeftEyeLeftRangeMinMax;

		public Vector2 LeftEyeRightRangeMinMax;

		public Vector2 RightEyeLeftRangeMinMax;

		public Vector2 RightEyeRightRangeMinMax;
	}
}
