namespace UnityEngine
{
	[UsedByNativeCode]
	public struct BoundsInt : IEquatable<BoundsInt>, IFormattable
	{
		public struct PositionEnumerator : IEnumerator<Vector3Int>, IEnumerator, IDisposable
		{
			private readonly Vector3Int _min;

			private readonly Vector3Int _max;

			private Vector3Int _current;

			public Vector3Int Current
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return _current;
				}
			}

			object IEnumerator.Current
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return Current;
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public PositionEnumerator(Vector3Int min, Vector3Int max)
			{
				_min = (_current = min);
				_max = max;
				Reset();
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool MoveNext()
			{
				if (_current.z >= _max.z || _current.y >= _max.y)
				{
					return false;
				}
				_current.x++;
				if (_current.x >= _max.x)
				{
					_current.x = _min.x;
					if (_current.x >= _max.x)
					{
						return false;
					}
					_current.y++;
					if (_current.y >= _max.y)
					{
						_current.y = _min.y;
						_current.z++;
						if (_current.z >= _max.z)
						{
							return false;
						}
					}
				}
				return true;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Reset()
			{
				_current = _min;
				_current.x--;
			}

			[MethodImpl((MethodImplOptions)256)]
			void IDisposable.Dispose()
			{
			}
		}

		private Vector3Int m_Position;

		private Vector3Int m_Size;

		public int x
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Position.x;
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Position.x = value;
			}
		}

		public int y
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Position.y;
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Position.y = value;
			}
		}

		public int z
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Position.z;
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Position.z = value;
			}
		}

		public Vector3 center
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new Vector3((float)x + (float)m_Size.x / 2f, (float)y + (float)m_Size.y / 2f, (float)z + (float)m_Size.z / 2f);
			}
		}

		public Vector3Int min
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new Vector3Int(xMin, yMin, zMin);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				xMin = value.x;
				yMin = value.y;
				zMin = value.z;
			}
		}

		public Vector3Int max
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new Vector3Int(xMax, yMax, zMax);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				xMax = value.x;
				yMax = value.y;
				zMax = value.z;
			}
		}

		public int xMin
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return Math.Min(m_Position.x, m_Position.x + m_Size.x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				int num = xMax;
				m_Position.x = value;
				m_Size.x = num - m_Position.x;
			}
		}

		public int yMin
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return Math.Min(m_Position.y, m_Position.y + m_Size.y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				int num = yMax;
				m_Position.y = value;
				m_Size.y = num - m_Position.y;
			}
		}

		public int zMin
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return Math.Min(m_Position.z, m_Position.z + m_Size.z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				int num = zMax;
				m_Position.z = value;
				m_Size.z = num - m_Position.z;
			}
		}

		public int xMax
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return Math.Max(m_Position.x, m_Position.x + m_Size.x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Size.x = value - m_Position.x;
			}
		}

		public int yMax
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return Math.Max(m_Position.y, m_Position.y + m_Size.y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Size.y = value - m_Position.y;
			}
		}

		public int zMax
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return Math.Max(m_Position.z, m_Position.z + m_Size.z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Size.z = value - m_Position.z;
			}
		}

		public Vector3Int position
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Position;
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Position = value;
			}
		}

		public Vector3Int size
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Size;
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				m_Size = value;
			}
		}

		public PositionEnumerator allPositionsWithin
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new PositionEnumerator(min, max);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public BoundsInt(int xMin, int yMin, int zMin, int sizeX, int sizeY, int sizeZ)
		{
			m_Position = new Vector3Int(xMin, yMin, zMin);
			m_Size = new Vector3Int(sizeX, sizeY, sizeZ);
		}

		[MethodImpl((MethodImplOptions)256)]
		public BoundsInt(Vector3Int position, Vector3Int size)
		{
			m_Position = position;
			m_Size = size;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetMinMax(Vector3Int minPosition, Vector3Int maxPosition)
		{
			min = minPosition;
			max = maxPosition;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void ClampToBounds(BoundsInt bounds)
		{
			position = new Vector3Int(Math.Max(Math.Min(bounds.xMax, position.x), bounds.xMin), Math.Max(Math.Min(bounds.yMax, position.y), bounds.yMin), Math.Max(Math.Min(bounds.zMax, position.z), bounds.zMin));
			size = new Vector3Int(Math.Min(bounds.xMax - position.x, size.x), Math.Min(bounds.yMax - position.y, size.y), Math.Min(bounds.zMax - position.z, size.z));
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Contains(Vector3Int position)
		{
			return position.x >= xMin && position.y >= yMin && position.z >= zMin && position.x < xMax && position.y < yMax && position.z < zMax;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override string ToString()
		{
			return ToString(null, null);
		}

		[MethodImpl((MethodImplOptions)256)]
		public string ToString(string format)
		{
			return ToString(format, null);
		}

		[MethodImpl((MethodImplOptions)256)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			if (formatProvider == null)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("Position: {0}, Size: {1}", m_Position.ToString(format, formatProvider), m_Size.ToString(format, formatProvider));
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator ==(BoundsInt lhs, BoundsInt rhs)
		{
			return lhs.m_Position == rhs.m_Position && lhs.m_Size == rhs.m_Size;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator !=(BoundsInt lhs, BoundsInt rhs)
		{
			return !(lhs == rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public override bool Equals(object other)
		{
			if (!(other is BoundsInt))
			{
				return false;
			}
			return Equals((BoundsInt)other);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(BoundsInt other)
		{
			return m_Position.Equals(other.m_Position) && m_Size.Equals(other.m_Size);
		}

		public override int GetHashCode()
		{
			return m_Position.GetHashCode() ^ (m_Size.GetHashCode() << 2);
		}
	}
}
