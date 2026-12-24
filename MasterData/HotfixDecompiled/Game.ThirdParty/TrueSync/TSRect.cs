namespace TrueSync
{
	public struct TSRect(FP x, FP y, FP width, FP height)
	{
		private FP m_XMin = x;

		private FP m_YMin = y;

		private FP m_Width = width;

		private FP m_Height = height;

		public FP x
		{
			get
			{
				return m_XMin;
			}
			set
			{
				m_XMin = value;
			}
		}

		public FP y
		{
			get
			{
				return m_YMin;
			}
			set
			{
				m_YMin = value;
			}
		}

		public TSVector2 position
		{
			get
			{
				return new TSVector2(m_XMin, m_YMin);
			}
			set
			{
				m_XMin = value.x;
				m_YMin = value.y;
			}
		}

		public TSVector2 center
		{
			get
			{
				return new TSVector2(x + m_Width / 2f, y + m_Height / 2f);
			}
			set
			{
				m_XMin = value.x - m_Width / 2f;
				m_YMin = value.y - m_Height / 2f;
			}
		}

		public FP xMin
		{
			get
			{
				return m_XMin;
			}
			set
			{
				FP fP = xMax;
				m_XMin = value;
				m_Width = fP - m_XMin;
			}
		}

		public FP yMin
		{
			get
			{
				return m_YMin;
			}
			set
			{
				FP fP = yMax;
				m_YMin = value;
				m_Height = fP - m_YMin;
			}
		}

		public FP xMax
		{
			get
			{
				return m_Width + m_XMin;
			}
			set
			{
				m_Width = value - m_XMin;
			}
		}

		public FP yMax
		{
			get
			{
				return m_Height + m_YMin;
			}
			set
			{
				m_Height = value - m_YMin;
			}
		}

		public void Set(FP x, FP y, FP width, FP height)
		{
			m_XMin = x;
			m_YMin = y;
			m_Width = width;
			m_Height = height;
		}

		public bool Contains(TSVector2 point)
		{
			if (point.x >= xMin && point.x < xMax && point.y >= yMin)
			{
				return point.y < yMax;
			}
			return false;
		}

		public bool Overlaps(TSRect other)
		{
			if (other.xMax > xMin && other.xMin < xMax && other.yMax > yMin)
			{
				return other.yMin < yMax;
			}
			return false;
		}
	}
}
