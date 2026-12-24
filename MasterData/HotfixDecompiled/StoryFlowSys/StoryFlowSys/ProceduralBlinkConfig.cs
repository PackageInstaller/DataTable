namespace StoryFlowSys
{
	[Serializable]
	public class ProceduralBlinkConfig
	{
		public bool blinkOnBodySwitch = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool blinkOnFaceUpperSwitch = (byte)(1) != 0;

		public bool blinkOnLookAtTargetSwitch = (byte)(1) != 0;

		public bool blinkOnFastHeadRotate = (byte)(1) != 0;

		public bool IsTriggerEnabled(ProceduralBlinkTrigger trigger)
		{
			return (trigger switch
			{
				ProceduralBlinkTrigger.FaceUpperSwitch => 0, 
				ProceduralBlinkTrigger.LookAtTargetSwitch => 4, 
				ProceduralBlinkTrigger.BodySwitch => 2, 
				ProceduralBlinkTrigger.FastHeadRotate => 3, 
				_ => 1, 
			}) switch
			{
				3 => blinkOnFastHeadRotate, 
				4 => blinkOnLookAtTargetSwitch, 
				0 => blinkOnFaceUpperSwitch, 
				1 => (byte)(0) != 0, 
				_ => blinkOnBodySwitch, 
			};
		}
	}
}
