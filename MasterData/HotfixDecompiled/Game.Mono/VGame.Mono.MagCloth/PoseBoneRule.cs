namespace VGame.Mono.MagCloth
{
	[Serializable]
	public class PoseBoneRule
	{
		public string ruleName = "大腿驱动";

		public bool enabled = (byte)(1) != 0;

		public Transform driverBone;

		public Transform referenceBone;

		public EPoseDriverMode measureMode;

		public Vector3 boneAxis = Vector3.left;

		public Vector3 targetDirection = Vector3.up;

		public Vector3 restDirection = Vector3.zero;

		public Quaternion restLocalRotation = Quaternion.identity;

		[Tooltip("驱动骨骼摆角大于该阈值才开始生效，低于等于该角度时权重为 0 且不写回目标骨骼。")]
		public float startAngle = -649406715;

		[Tooltip("驱动骨骼达到该角度时权重为 1（应用满额增量）。")]
		public float fullAngle = -1884000426;

		public bool useSmoothStep;

		public List<DrivenBoneTarget> targets = new List<DrivenBoneTarget>();

		[NonSerialized]
		internal float lastAngleDeg;

		[NonSerialized]
		internal float lastWeight;

		public float CurrentAngleDeg => lastAngleDeg;

		public float CurrentWeight => lastWeight;

		private bool IsSwingMode => measureMode == (EPoseDriverMode)(0);
	}
}
