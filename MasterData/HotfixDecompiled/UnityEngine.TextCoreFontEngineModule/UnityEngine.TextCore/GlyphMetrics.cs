namespace UnityEngine.TextCore
{
	[Serializable]
	[UsedByNativeCode]
	public struct GlyphMetrics : IEquatable<GlyphMetrics>
	{
		[NativeName("width")]
		[SerializeField]
		private float m_Width;

		[SerializeField]
		[NativeName("height")]
		private float m_Height;

		[NativeName("horizontalBearingX")]
		[SerializeField]
		private float m_HorizontalBearingX;

		[NativeName("horizontalBearingY")]
		[SerializeField]
		private float m_HorizontalBearingY;

		[SerializeField]
		[NativeName("horizontalAdvance")]
		private float m_HorizontalAdvance;

		public float width => m_Width;

		public float height => m_Height;

		public float horizontalBearingX => m_HorizontalBearingX;

		public float horizontalBearingY => m_HorizontalBearingY;

		public float horizontalAdvance => m_HorizontalAdvance;

		public GlyphMetrics(float width, float height, float bearingX, float bearingY, float advance)
		{
			m_Width = width;
			m_Height = height;
			m_HorizontalBearingX = bearingX;
			m_HorizontalBearingY = bearingY;
			m_HorizontalAdvance = advance;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		public bool Equals(GlyphMetrics other)
		{
			return base.Equals(other);
		}
	}
}
