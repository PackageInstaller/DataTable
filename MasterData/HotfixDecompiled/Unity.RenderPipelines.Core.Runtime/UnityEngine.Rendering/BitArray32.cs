namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
	public struct BitArray32 : IBitArray
	{
		[SerializeField]
		private uint data;

		public uint capacity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1454))
				{
					return WrappersManagerImpl.GetPatch(1454).__Gen_Wrap_515(ref this);
				}
				return 32u;
			}
		}

		public bool allFalse
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1455))
				{
					return WrappersManagerImpl.GetPatch(1455).__Gen_Wrap_516(ref this);
				}
				return data == 0;
			}
		}

		public bool allTrue
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1456))
				{
					return WrappersManagerImpl.GetPatch(1456).__Gen_Wrap_516(ref this);
				}
				return data == uint.MaxValue;
			}
		}

		private string humanizedVersion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1457))
				{
					return WrappersManagerImpl.GetPatch(1457).__Gen_Wrap_517(ref this);
				}
				return Convert.ToString(data, 2);
			}
		}

		public string humanizedData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1458))
				{
					return WrappersManagerImpl.GetPatch(1458).__Gen_Wrap_517(ref this);
				}
				return Regex.Replace(string.Format("{0, " + capacity + "}", Convert.ToString(data, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');
			}
		}

		public bool this[uint index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1459))
				{
					return WrappersManagerImpl.GetPatch(1459).__Gen_Wrap_519(ref this, index);
				}
				return BitArrayUtilities.Get32(index, data);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1461))
				{
					WrappersManagerImpl.GetPatch(1461).__Gen_Wrap_521(ref this, index, value);
				}
				else
				{
					BitArrayUtilities.Set32(index, ref data, value);
				}
			}
		}

		public BitArray32(uint initValue)
		{
			data = initValue;
		}

		public BitArray32(IEnumerable<uint> bitIndexTrue)
		{
			data = 0u;
			if (bitIndexTrue == null)
			{
				return;
			}
			for (int num = bitIndexTrue.Count() - 1; num >= 0; num--)
			{
				uint num2 = bitIndexTrue.ElementAt(num);
				if (num2 < capacity)
				{
					data |= (uint)(1 << (int)num2);
				}
			}
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1463))
			{
				return WrappersManagerImpl.GetPatch(1463).__Gen_Wrap_523(ref this, other);
			}
			return this & (BitArray32)(object)other;
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1465))
			{
				return WrappersManagerImpl.GetPatch(1465).__Gen_Wrap_523(ref this, other);
			}
			return this | (BitArray32)(object)other;
		}

		public IBitArray BitNot()
		{
			if (WrappersManagerImpl.IsPatched(1467))
			{
				return WrappersManagerImpl.GetPatch(1467).__Gen_Wrap_525(ref this);
			}
			return ~this;
		}

		public static BitArray32 operator ~(BitArray32 a)
		{
			if (WrappersManagerImpl.IsPatched(1468))
			{
				return WrappersManagerImpl.GetPatch(1468).__Gen_Wrap_524(a);
			}
			return new BitArray32(~a.data);
		}

		public static BitArray32 operator |(BitArray32 a, BitArray32 b)
		{
			if (WrappersManagerImpl.IsPatched(1466))
			{
				return WrappersManagerImpl.GetPatch(1466).__Gen_Wrap_522(a, b);
			}
			return new BitArray32(a.data | b.data);
		}

		public static BitArray32 operator &(BitArray32 a, BitArray32 b)
		{
			if (WrappersManagerImpl.IsPatched(1464))
			{
				return WrappersManagerImpl.GetPatch(1464).__Gen_Wrap_522(a, b);
			}
			return new BitArray32(a.data & b.data);
		}

		public static bool operator ==(BitArray32 a, BitArray32 b)
		{
			if (WrappersManagerImpl.IsPatched(1469))
			{
				return WrappersManagerImpl.GetPatch(1469).__Gen_Wrap_526(a, b);
			}
			return a.data == b.data;
		}

		public static bool operator !=(BitArray32 a, BitArray32 b)
		{
			if (WrappersManagerImpl.IsPatched(1470))
			{
				return WrappersManagerImpl.GetPatch(1470).__Gen_Wrap_526(a, b);
			}
			return a.data != b.data;
		}

		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1471))
			{
				return WrappersManagerImpl.GetPatch(1471).__Gen_Wrap_527(ref this, obj);
			}
			if (obj is BitArray32)
			{
				return ((BitArray32)obj).data == data;
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1472))
			{
				return WrappersManagerImpl.GetPatch(1472).__Gen_Wrap_528(ref this);
			}
			return 1768953197 + data.GetHashCode();
		}

		public bool <>iFixBaseProxy_Equals(object P0)
		{
			return base.Equals(P0);
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
