namespace VGame.ModelView
{
	public struct AnimeSwitchCMD
	{
		public int regID;

		public bool bOn;

		public int targetLogicId;

		public bool modifiedTargetTransform;

		public CameraAnimationCruve cruve;

		public ECameraAnimationType type;

		public bool useMidpointLookAtHeight;

		public float midpointYOffset;

		public bool reverseMidpointSide;

		public bool bChangeBlendIn;

		public CinemachineBlendDefinition.Style blendInStyle;

		public float blendInTime;

		public FP cutTime;
	}
}
