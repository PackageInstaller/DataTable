namespace VGame.ModelView
{
	public readonly struct EffectPlaybackContext(int logicId, FP currentTime, FP sampleTime, int frame, int effectFrameStart, bool firstEnter, Transform cameraTransform, Dictionary<string, Transform> joints, FP? logicFixedTime)
	{
		public readonly int LogicId = logicId;

		public readonly FP CurrentTime = currentTime;

		public readonly FP SampleTime = sampleTime;

		public readonly int Frame = frame;

		public readonly int EffectFrameStart = effectFrameStart;

		public readonly bool FirstEnter = firstEnter;

		public readonly Transform CameraTransform = cameraTransform;

		public readonly Dictionary<string, Transform> Joints = joints;

		public readonly FP? LogicFixedTime = logicFixedTime;
	}
}
