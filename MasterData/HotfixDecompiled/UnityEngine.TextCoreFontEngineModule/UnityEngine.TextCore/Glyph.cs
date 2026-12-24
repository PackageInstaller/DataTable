namespace UnityEngine.TextCore
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	[UsedByNativeCode]
	public class Glyph
	{
		[SerializeField]
		[NativeName("index")]
		private uint m_Index;

		[SerializeField]
		[NativeName("metrics")]
		private GlyphMetrics m_Metrics;

		[NativeName("glyphRect")]
		[SerializeField]
		private GlyphRect m_GlyphRect;

		[NativeName("scale")]
		[SerializeField]
		private float m_Scale;

		[NativeName("atlasIndex")]
		[SerializeField]
		private int m_AtlasIndex;

		[SerializeField]
		[NativeName("type")]
		private GlyphClassDefinitionType m_ClassDefinitionType;

		public uint index
		{
			get
			{
				return m_Index;
			}
			set
			{
				m_Index = value;
			}
		}

		public GlyphMetrics metrics
		{
			get
			{
				return m_Metrics;
			}
			set
			{
				m_Metrics = value;
			}
		}

		public GlyphRect glyphRect
		{
			get
			{
				return m_GlyphRect;
			}
			set
			{
				m_GlyphRect = value;
			}
		}

		public float scale
		{
			get
			{
				return m_Scale;
			}
			set
			{
				m_Scale = value;
			}
		}

		public int atlasIndex
		{
			get
			{
				return m_AtlasIndex;
			}
			set
			{
				m_AtlasIndex = value;
			}
		}

		public Glyph()
		{
			m_Index = 0u;
			m_Metrics = default;
			m_GlyphRect = default;
			m_Scale = 1f;
			m_AtlasIndex = 0;
		}

		internal Glyph(GlyphMarshallingStruct glyphStruct)
		{
			m_Index = glyphStruct.index;
			m_Metrics = glyphStruct.metrics;
			m_GlyphRect = glyphStruct.glyphRect;
			m_Scale = glyphStruct.scale;
			m_AtlasIndex = glyphStruct.atlasIndex;
		}

		public Glyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex)
		{
			m_Index = index;
			m_Metrics = metrics;
			m_GlyphRect = glyphRect;
			m_Scale = scale;
			m_AtlasIndex = atlasIndex;
		}
	}
}
