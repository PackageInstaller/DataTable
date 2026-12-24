namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
	public struct BitArray16 : IBitArray
	{
		[SerializeField]
		private ushort data;

		public uint capacity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1436))
				{
					return WrappersManagerImpl.GetPatch(1436).__Gen_Wrap_501(ref this);
				}
				return 16u;
			}
		}

		public bool allFalse
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1437))
				{
					return WrappersManagerImpl.GetPatch(1437).__Gen_Wrap_502(ref this);
				}
				return data == 0;
			}
		}

		public bool allTrue
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1438))
				{
					return WrappersManagerImpl.GetPatch(1438).__Gen_Wrap_502(ref this);
				}
				return data == ushort.MaxValue;
			}
		}

		public string humanizedData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1439))
				{
					return WrappersManagerImpl.GetPatch(1439).__Gen_Wrap_503(ref this);
				}
				return Regex.Replace(string.Format("{0, " + capacity + "}", Convert.ToString(data, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');
			}
		}

		public bool this[uint index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1440))
				{
					return WrappersManagerImpl.GetPatch(1440).__Gen_Wrap_505(ref this, index);
				}
				return BitArrayUtilities.Get16(index, data);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1442))
				{
					WrappersManagerImpl.GetPatch(1442).__Gen_Wrap_507(ref this, index, value);
				}
				else
				{
					BitArrayUtilities.Set16(index, ref data, value);
				}
			}
		}

		public BitArray16(ushort initValue)
		{
			data = initValue;
		}

		public BitArray16(IEnumerable<uint> bitIndexTrue)
		{
			data = 0;
			if (bitIndexTrue == null)
			{
				return;
			}
			for (int num = bitIndexTrue.Count() - 1; num >= 0; num--)
			{
				uint num2 = bitIndexTrue.ElementAt(num);
				if (num2 < capacity)
				{
					data |= (ushort)(1 << (int)num2);
				}
			}
		}

		public static BitArray16 operator ~(BitArray16 a)
		{
			if (WrappersManagerImpl.IsPatched(1444))
			{
				return WrappersManagerImpl.GetPatch(1444).__Gen_Wrap_508(a);
			}
			return new BitArray16((ushort)(~a.data));
		}

		public static BitArray16 operator |(BitArray16 a, BitArray16 b)
		{
			if (WrappersManagerImpl.IsPatched(1445))
			{
				return WrappersManagerImpl.GetPatch(1445).__Gen_Wrap_509(a, b);
			}
			return new BitArray16((ushort)(a.data | b.data));
		}

		public static BitArray16 operator &(BitArray16 a, BitArray16 b)
		{
			if (WrappersManagerImpl.IsPatched(1446))
			{
				return WrappersManagerImpl.GetPatch(1446).__Gen_Wrap_509(a, b);
			}
			return new BitArray16((ushort)(a.data & b.data));
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1447))
			{
				return WrappersManagerImpl.GetPatch(1447).__Gen_Wrap_510(ref this, other);
			}
			return this & (BitArray16)(object)other;
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1448))
			{
				return WrappersManagerImpl.GetPatch(1448).__Gen_Wrap_510(ref this, other);
			}
			return this | (BitArray16)(object)other;
		}

		public IBitArray BitNot()
		{
			if (WrappersManagerImpl.IsPatched(1449))
			{
				return WrappersManagerImpl.GetPatch(1449).__Gen_Wrap_511(ref this);
			}
			return ~this;
		}

		public static bool operator ==(BitArray16 a, BitArray16 b)
		{
			if (WrappersManagerImpl.IsPatched(1450))
			{
				return WrappersManagerImpl.GetPatch(1450).__Gen_Wrap_512(a, b);
			}
			return a.data == b.data;
		}

		public static bool operator !=(BitArray16 a, BitArray16 b)
		{
			if (WrappersManagerImpl.IsPatched(1451))
			{
				return WrappersManagerImpl.GetPatch(1451).__Gen_Wrap_512(a, b);
			}
			return a.data != b.data;
		}

		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1452))
			{
				return WrappersManagerImpl.GetPatch(1452).__Gen_Wrap_513(ref this, obj);
			}
			if (obj is BitArray16)
			{
				return ((BitArray16)obj).data == data;
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1453))
			{
				return WrappersManagerImpl.GetPatch(1453).__Gen_Wrap_514(ref this);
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
