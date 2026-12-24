namespace UnityEngine.TextCore
{
	[Serializable]
	[UsedByNativeCode]
	public struct GlyphRect : IEquatable<GlyphRect>
	{
		[SerializeField]
		[NativeName("x")]
		private int m_X;

		[NativeName("y")]
		[SerializeField]
		private int m_Y;

		[NativeName("width")]
		[SerializeField]
		private int m_Width;

		[NativeName("height")]
		[SerializeField]
		private int m_Height;

		private static readonly GlyphRect s_ZeroGlyphRect = new GlyphRect(0, 0, 0, 0);

		public int x => m_X;

		public int y => m_Y;

		public int width => m_Width;

		public int height => m_Height;

		public static GlyphRect zero => s_ZeroGlyphRect;

		public GlyphRect(int x, int y, int width, int height)
		{
			m_X = x;
			m_Y = y;
			m_Width = width;
			m_Height = height;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		public bool Equals(GlyphRect other)
		{
			return base.Equals(other);
		}
	}
}
