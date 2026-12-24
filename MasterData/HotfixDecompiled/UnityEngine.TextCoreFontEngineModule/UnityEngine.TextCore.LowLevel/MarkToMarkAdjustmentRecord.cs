namespace UnityEngine.TextCore.LowLevel
{
	[Serializable]
	[UsedByNativeCode]
	internal struct MarkToMarkAdjustmentRecord
	{
		[SerializeField]
		[NativeName("baseMarkGlyphID")]
		private uint m_BaseMarkGlyphID;

		[NativeName("baseMarkAnchor")]
		[SerializeField]
		private GlyphAnchorPoint m_BaseMarkGlyphAnchorPoint;

		[SerializeField]
		[NativeName("combiningMarkGlyphID")]
		private uint m_CombiningMarkGlyphID;

		[SerializeField]
		[NativeName("combiningMarkPositionAdjustment")]
		private MarkPositionAdjustment m_CombiningMarkPositionAdjustment;

		public uint baseMarkGlyphID => m_BaseMarkGlyphID;

		public GlyphAnchorPoint baseMarkGlyphAnchorPoint => m_BaseMarkGlyphAnchorPoint;

		public uint combiningMarkGlyphID => m_CombiningMarkGlyphID;

		public MarkPositionAdjustment combiningMarkPositionAdjustment => m_CombiningMarkPositionAdjustment;
	}
}
