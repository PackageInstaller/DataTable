namespace UnityEngine.TextCore.LowLevel
{
	[Serializable]
	[UsedByNativeCode]
	internal struct LigatureSubstitutionRecord
	{
		[NativeName("componentGlyphs")]
		[SerializeField]
		private uint[] m_ComponentGlyphIDs;

		[SerializeField]
		[NativeName("ligatureGlyph")]
		private uint m_LigatureGlyphID;

		public uint[] componentGlyphIDs => m_ComponentGlyphIDs;

		public uint ligatureGlyphID => m_LigatureGlyphID;
	}
}
