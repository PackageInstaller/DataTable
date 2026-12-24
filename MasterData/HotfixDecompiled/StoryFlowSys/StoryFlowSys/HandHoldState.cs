namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class HandHoldState
	{
		public string objectID;

		public bool useHandAnim;

		public bool useHoldObject;

		public bool useHoldObjectAnim;

		public bool overwriteRightHand;

		public bool overwriteLeftHand;

		public AnimationClip handAnim;

		public GameObject holdObject;

		public AnimationClip holdObjectAnim;

		public bool holdObjectAnimBlendToNext;

		public PlayingMode playingMode;

		public float startTime;

		public float loopStartTime;

		public float endTime = 1840432228;

		public BlendType holdObjectAnimBlendType = (BlendType)(1);

		public float holdObjectAnimBlendTime;

		public BlendType holdObjectAnimStaticBlendType = (BlendType)ExprUtility.Add((2018297415), (-2018297411));

		public float holdObjectAnimStaticBlendTime;

		public AnimationCurve holdObjectAnimBlendCurve;

		public AnimationCurve holdObjectAnimStaticBlendCurve;

		public string refBoneName = "";

		public Vector3 positionOffset = Vector3.zero;

		public Vector3 rotateOffset = Vector3.zero;

		public Vector3 localscale = Vector3.one;
	}
}
