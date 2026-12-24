namespace TMPro
{
	[Serializable]
	public class TMP_FontFeatureTable
	{
		[SerializeField]
		internal List<TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords;

		internal Dictionary<uint, TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookupDictionary;

		public List<TMP_GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
		{
			get
			{
				return m_GlyphPairAdjustmentRecords;
			}
			set
			{
				m_GlyphPairAdjustmentRecords = value;
			}
		}

		public TMP_FontFeatureTable()
		{
			m_GlyphPairAdjustmentRecords = new List<TMP_GlyphPairAdjustmentRecord>();
			m_GlyphPairAdjustmentRecordLookupDictionary = new Dictionary<uint, TMP_GlyphPairAdjustmentRecord>();
		}

		public void SortGlyphPairAdjustmentRecords()
		{
			if (m_GlyphPairAdjustmentRecords.Count > 0)
			{
				m_GlyphPairAdjustmentRecords = (from s in m_GlyphPairAdjustmentRecords
					orderby s.firstAdjustmentRecord.glyphIndex, s.secondAdjustmentRecord.glyphIndex
					select s).ToList();
			}
		}
	}
}
