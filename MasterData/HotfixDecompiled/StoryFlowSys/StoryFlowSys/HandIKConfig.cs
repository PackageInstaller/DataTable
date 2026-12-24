namespace StoryFlowSys
{
	public struct HandIKConfig
	{
		public Vector3 BreastColliCenterOffset;

		public float BreastColliRadius;

		public Vector3 WaistColliCenterOffset;

		public float WaistColliRadius;

		public Vector3 SkirtColliCenterOffset;

		public float SkirtColliRadius;

		public Vector3 HandOffsetLeft;

		public float ElbowTargetLeft;

		public Vector3 HandOffsetRight;

		public float ElbowTargetRight;

		public static HandIKConfig Lerp(in HandIKConfig a, in HandIKConfig b, float t)
		{
			return new HandIKConfig
			{
				BreastColliCenterOffset = Vector3.Lerp((a.BreastColliCenterOffset), (b.BreastColliCenterOffset), (t)),
				BreastColliRadius = Mathf.Lerp((a.BreastColliRadius), (b.BreastColliRadius), (t)),
				WaistColliCenterOffset = Vector3.Lerp((a.WaistColliCenterOffset), (b.WaistColliCenterOffset), (t)),
				WaistColliRadius = Mathf.Lerp((a.WaistColliRadius), (b.WaistColliRadius), (t)),
				SkirtColliCenterOffset = Vector3.Lerp((a.SkirtColliCenterOffset), (b.SkirtColliCenterOffset), (t)),
				SkirtColliRadius = Mathf.Lerp((a.SkirtColliRadius), (b.SkirtColliRadius), (t)),
				HandOffsetLeft = Vector3.Lerp((a.HandOffsetLeft), (b.HandOffsetLeft), (t)),
				ElbowTargetLeft = Mathf.Lerp((a.ElbowTargetLeft), (b.ElbowTargetLeft), (t)),
				HandOffsetRight = Vector3.Lerp((a.HandOffsetRight), (b.HandOffsetRight), (t)),
				ElbowTargetRight = Mathf.Lerp((a.ElbowTargetRight), (b.ElbowTargetRight), (t))
			};
		}
	}
}
