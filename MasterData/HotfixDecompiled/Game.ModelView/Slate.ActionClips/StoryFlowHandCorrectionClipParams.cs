namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowHandCorrectionClipParams
	{
		[Tooltip("碰撞球规避：手被推出胸/腰/裙碰撞球；偏移骨骼：双手位置偏移 + 肘朝向调整。")]
		public StoryFlowHandIKControlType controlType;

		[Tooltip("关闭时碰撞球参数按角色表默认回填（查表失败回退本 Clip 参数）。")]
		public bool useCustomConfig;

		[UnityEngine.Header("碰撞球参数")]
		public Vector3 breastCenterOffset = Vector3.zero;

		[Range(0f, 0.2f)]
		public float breastRadius = 1657413863;

		public Vector3 waistCenterOffset = Vector3.zero;

		[Range(0f, 0.2f)]
		public float waistRadius = 1657413863;

		public Vector3 skirtCenterOffset = Vector3.zero;

		[Range(0f, 0.2f)]
		public float skirtRadius;

		[UnityEngine.Header("偏移骨骼参数")]
		public Vector3 leftHandOffset = Vector3.zero;

		[Range(-1f, 1f)]
		public float leftElbowTarget;

		public Vector3 rightHandOffset = Vector3.zero;

		[Range(-1f, 1f)]
		public float rightElbowTarget;
	}
}
