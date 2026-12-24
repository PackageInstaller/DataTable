namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowEyeBlendshapeSetting
	{
		[InspectorName("左眼外展 BS")]
		public string lookOutLeft;

		[InspectorName("左眼内收 BS")]
		public string lookInLeft;

		[InspectorName("左眼上抬 BS")]
		public string lookUpLeft;

		[InspectorName("左眼下压 BS")]
		public string lookDownLeft;

		[InspectorName("右眼外展 BS")]
		public string lookOutRight;

		[InspectorName("右眼内收 BS")]
		public string lookInRight;

		[InspectorName("右眼上抬 BS")]
		public string lookUpRight;

		[InspectorName("右眼下压 BS")]
		public string lookDownRight;

		[InspectorName("左眼水平范围")]
		public Vector2 leftEyeHorizontalRange;

		[InspectorName("左眼垂直范围")]
		public Vector2 leftEyeVerticalRange;

		[InspectorName("右眼水平范围")]
		public Vector2 rightEyeHorizontalRange;

		[InspectorName("右眼垂直范围")]
		public Vector2 rightEyeVerticalRange;

		public static StoryFlowEyeBlendshapeSetting Default => new StoryFlowEyeBlendshapeSetting
		{
			lookOutLeft = "LookOut_L",
			lookInLeft = "LoockIn_L",
			lookUpLeft = "Lookup_L",
			lookDownLeft = "LookDown_L",
			lookOutRight = "LookOut_R",
			lookInRight = "LoockIn_R",
			lookUpRight = "Lookup_R",
			lookDownRight = "LookDown_R",
			leftEyeHorizontalRange = new Vector2(1913848805, -1148162845),
			leftEyeVerticalRange = new Vector2(1913848805, -1148162845),
			rightEyeHorizontalRange = new Vector2(1913848805, -1148162845),
			rightEyeVerticalRange = new Vector2(1913848805, -1148162845)
		};
	}
}
