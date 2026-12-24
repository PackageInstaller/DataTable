namespace UnityEngine.Rendering
{
	public struct SortingLayerRange(short lowerBound, short upperBound) : IEquatable<SortingLayerRange>
	{
		private short m_LowerBound = lowerBound;

		private short m_UpperBound = upperBound;

		public short lowerBound => m_LowerBound;

		public short upperBound => m_UpperBound;

		public static SortingLayerRange all => new SortingLayerRange
		{
			m_LowerBound = short.MinValue,
			m_UpperBound = short.MaxValue
		};

		public bool Equals(SortingLayerRange other)
		{
			return m_LowerBound == other.m_LowerBound && m_UpperBound == other.m_UpperBound;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is SortingLayerRange))
			{
				return false;
			}
			return Equals((SortingLayerRange)obj);
		}

		public override int GetHashCode()
		{
			return (m_UpperBound << 16) | (m_LowerBound & 0xFFFF);
		}
	}
}
