namespace StoryFlowSys
{
	public struct LookAtParams
	{
		public FLookAnimator.EReferenceType s_referenceType;

		public Transform s_lookAtTarget;

		public float s_bodyLookAtStrenth;

		public float s_bodyRotateDuration;

		public FLookAnimator.EEasingType s_bodyRotateSmoothType;

		public float s_bodyLookRange;

		public float s_eyesLookAtStrenth;

		public float s_eyesRotateSpeed;

		public float s_eyesLookRange;

		public float s_eyesRandomMoveAmount;

		public float s_eyesRandomMoveSpeed;

		public float s_eyesFollowBlendTime;

		public Vector2 s_eyesRandomScaleVH;

		public FEyesAnimator.FERandomMovementType s_eyesRandomMoveType;

		public float s_compensationWeight;

		public float s_compensationWeightBlendTime;

		public bool s_referencePoseFollow;

		public float s_referencePoseFollowSpeed;

		public bool s_referencePoseFollowDecay;

		public float s_referencePoseFollowDecayDuration;
	}
}
