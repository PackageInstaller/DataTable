namespace UnityEngine.TextCore.LowLevel
{
	[Serializable]
	[UsedByNativeCode]
	internal struct GlyphAnchorPoint
	{
		[NativeName("xPositionAdjustment")]
		[SerializeField]
		private float m_XCoordinate;

		[NativeName("yPositionAdjustment")]
		[SerializeField]
		private float m_YCoordinate;

		public float xCoordinate => m_XCoordinate;

		public float yCoordinate => m_YCoordinate;
	}
}
