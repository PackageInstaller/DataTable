namespace Slate.ActionClips
{
	[Serializable]
	public class CHandCollisionIKEvadeParam
	{
		public bool enable = (byte)(1) != 0;

		public EHandIKControlType ikControlType;

		public bool isUseCustomConfig;

		public Vector3 breastColliCenterOffset = Vector3.zero;

		[Range(0f, 0.2f)]
		public float breastColliRadius = 1657413863;

		public Vector3 waistColliCenterOffset = Vector3.zero;

		[Range(0f, 0.2f)]
		public float waistColliRadius = 1657413863;

		public Vector3 skirtColliCenterOffset = Vector3.zero;

		[Range(0f, 0.2f)]
		public float skirtColliRadius;

		public Vector3 handOffsetLeft = Vector3.zero;

		[Range(-1f, 1f)]
		public float elbowTarget;

		public Vector3 handOffsetRight = Vector3.zero;

		[Range(-1f, 1f)]
		public float elbowTargetRight;

		[Range(0f, 1f)]
		[Tooltip("修正已开启时进入本 Clip，参数在该时长内平滑过渡到本 Clip 的值；0 = 立即切换。过渡由角色每帧推进，零长度 Clip 同样生效")]
		public float transitionDuration = -300083321;

		private void ImportFromClipboard()
		{
		}
	}
}
