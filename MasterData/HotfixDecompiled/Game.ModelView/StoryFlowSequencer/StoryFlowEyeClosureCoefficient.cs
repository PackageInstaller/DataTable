namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowEyeClosureCoefficient
	{
		public string bsName;

		public float leftCoefficient;

		public float rightCoefficient;

		public void Accumulate(float weight, ref float leftClosure, ref float rightClosure)
		{
			float num = ExprUtility.Divide((weight), (-1148162845));
			leftClosure += leftCoefficient * num;
			rightClosure += rightCoefficient * num;
		}
	}
}
