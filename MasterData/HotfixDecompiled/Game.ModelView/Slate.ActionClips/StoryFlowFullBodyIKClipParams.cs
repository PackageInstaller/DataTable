namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowFullBodyIKClipParams
	{
		public StoryFlowFullBodyIKMode mode;

		public bool useFullBodyIK;

		public bool usePelvisTarget = (byte)(1) != 0;

		public bool useHandTarget = (byte)(1) != 0;

		public bool useFootTarget;

		[UnityEngine.Header("自定义模式 target（相对 Actor 局部位姿）")]
		public Vector3 pelvisPos;

		public Vector3 pelvisRot;

		public Vector3 leftHandPos;

		public Vector3 leftHandRot;

		public Vector3 rightHandPos;

		public Vector3 rightHandRot;

		public Vector3 leftFootPos;

		public Vector3 leftFootRot;

		public Vector3 rightFootPos;

		public Vector3 rightFootRot;

		[UnityEngine.Header("目标骨骼模式（相对 Actor 骨骼路径）")]
		public string pelvisBonePath;

		public string leftHandBonePath;

		public string rightHandBonePath;

		public string leftFootBonePath;

		public string rightFootBonePath;

		[UnityEngine.Header("目标骨骼模式偏移")]
		public Vector3 pelvisPosOffset;

		public Vector3 pelvisRotOffset;

		public Vector3 leftHandPosOffset;

		public Vector3 leftHandRotOffset;

		public Vector3 rightHandPosOffset;

		public Vector3 rightHandRotOffset;

		public Vector3 leftFootPosOffset;

		public Vector3 leftFootRotOffset;

		public Vector3 rightFootPosOffset;

		public Vector3 rightFootRotOffset;
	}
}
