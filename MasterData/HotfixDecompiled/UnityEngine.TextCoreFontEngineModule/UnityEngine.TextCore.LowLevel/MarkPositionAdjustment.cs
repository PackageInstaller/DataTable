namespace UnityEngine.TextCore.LowLevel
{
	[Serializable]
	[UsedByNativeCode]
	internal struct MarkPositionAdjustment
	{
		[SerializeField]
		[NativeName("xCoordinate")]
		private float m_XPositionAdjustment;

		[SerializeField]
		[NativeName("yCoordinate")]
		private float m_YPositionAdjustment;

		public float xPositionAdjustment => m_XPositionAdjustment;

		public float yPositionAdjustment => m_YPositionAdjustment;
	}
}
