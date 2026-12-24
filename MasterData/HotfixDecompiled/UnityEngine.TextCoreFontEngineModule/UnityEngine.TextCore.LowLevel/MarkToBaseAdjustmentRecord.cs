namespace UnityEngine.TextCore.LowLevel
{
	[Serializable]
	[UsedByNativeCode]
	internal struct MarkToBaseAdjustmentRecord
	{
		[NativeName("baseGlyphID")]
		[SerializeField]
		private uint m_BaseGlyphID;

		[NativeName("baseAnchor")]
		[SerializeField]
		private GlyphAnchorPoint m_BaseGlyphAnchorPoint;

		[SerializeField]
		[NativeName("markGlyphID")]
		private uint m_MarkGlyphID;

		[SerializeField]
		[NativeName("markPositionAdjustment")]
		private MarkPositionAdjustment m_MarkPositionAdjustment;

		public uint baseGlyphID => m_BaseGlyphID;

		public GlyphAnchorPoint baseGlyphAnchorPoint => m_BaseGlyphAnchorPoint;

		public uint markGlyphID => m_MarkGlyphID;

		public MarkPositionAdjustment markPositionAdjustment => m_MarkPositionAdjustment;
	}
}
