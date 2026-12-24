namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
	public struct BitArray128 : IBitArray
	{
		[SerializeField]
		private ulong data1;

		[SerializeField]
		private ulong data2;

		public uint capacity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1491))
				{
					return WrappersManagerImpl.GetPatch(1491).__Gen_Wrap_543(ref this);
				}
				return 128u;
			}
		}

		public bool allFalse
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1492))
				{
					return WrappersManagerImpl.GetPatch(1492).__Gen_Wrap_544(ref this);
				}
				if (data1 == 0L)
				{
					return data2 == 0;
				}
				return false;
			}
		}

		public bool allTrue
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1493))
				{
					return WrappersManagerImpl.GetPatch(1493).__Gen_Wrap_544(ref this);
				}
				if (data1 == ulong.MaxValue)
				{
					return data2 == ulong.MaxValue;
				}
				return false;
			}
		}

		public string humanizedData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1494))
				{
					return WrappersManagerImpl.GetPatch(1494).__Gen_Wrap_545(ref this);
				}
				return Regex.Replace(string.Format("{0, " + 64u + "}", Convert.ToString((long)data2, 2)).Replace(' ', '0'), ".{8}", "$0.") + Regex.Replace(string.Format("{0, " + 64u + "}", Convert.ToString((long)data1, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');
			}
		}

		public bool this[uint index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1495))
				{
					return WrappersManagerImpl.GetPatch(1495).__Gen_Wrap_547(ref this, index);
				}
				return BitArrayUtilities.Get128(index, data1, data2);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1497))
				{
					WrappersManagerImpl.GetPatch(1497).__Gen_Wrap_549(ref this, index, value);
				}
				else
				{
					BitArrayUtilities.Set128(index, ref data1, ref data2, value);
				}
			}
		}

		public BitArray128(ulong initValue1, ulong initValue2)
		{
			data1 = initValue1;
			data2 = initValue2;
		}

		public BitArray128(IEnumerable<uint> bitIndexTrue)
		{
			data1 = (data2 = 0uL);
			if (bitIndexTrue == null)
			{
				return;
			}
			for (int num = bitIndexTrue.Count() - 1; num >= 0; num--)
			{
				uint num2 = bitIndexTrue.ElementAt(num);
				if (num2 < 64)
				{
					data1 |= (ulong)(1L << (int)num2);
				}
				else if (num2 < capacity)
				{
					data2 |= (ulong)(1L << (int)(num2 - 64));
				}
			}
		}

		public static BitArray128 operator ~(BitArray128 a)
		{
			if (WrappersManagerImpl.IsPatched(1499))
			{
				return WrappersManagerImpl.GetPatch(1499).__Gen_Wrap_550(a);
			}
			return new BitArray128(~a.data1, ~a.data2);
		}

		public static BitArray128 operator |(BitArray128 a, BitArray128 b)
		{
			if (WrappersManagerImpl.IsPatched(1500))
			{
				return WrappersManagerImpl.GetPatch(1500).__Gen_Wrap_551(a, b);
			}
			return new BitArray128(a.data1 | b.data1, a.data2 | b.data2);
		}

		public static BitArray128 operator &(BitArray128 a, BitArray128 b)
		{
			if (WrappersManagerImpl.IsPatched(1501))
			{
				return WrappersManagerImpl.GetPatch(1501).__Gen_Wrap_551(a, b);
			}
			return new BitArray128(a.data1 & b.data1, a.data2 & b.data2);
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1502))
			{
				return WrappersManagerImpl.GetPatch(1502).__Gen_Wrap_552(ref this, other);
			}
			return this & (BitArray128)(object)other;
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1503))
			{
				return WrappersManagerImpl.GetPatch(1503).__Gen_Wrap_552(ref this, other);
			}
			return this | (BitArray128)(object)other;
		}

		public IBitArray BitNot()
		{
			if (WrappersManagerImpl.IsPatched(1504))
			{
				return WrappersManagerImpl.GetPatch(1504).__Gen_Wrap_553(ref this);
			}
			return ~this;
		}

		public static bool operator ==(BitArray128 a, BitArray128 b)
		{
			if (WrappersManagerImpl.IsPatched(1505))
			{
				return WrappersManagerImpl.GetPatch(1505).__Gen_Wrap_554(a, b);
			}
			if (a.data1 == b.data1)
			{
				return a.data2 == b.data2;
			}
			return false;
		}

		public static bool operator !=(BitArray128 a, BitArray128 b)
		{
			if (WrappersManagerImpl.IsPatched(1506))
			{
				return WrappersManagerImpl.GetPatch(1506).__Gen_Wrap_554(a, b);
			}
			if (a.data1 == b.data1)
			{
				return a.data2 != b.data2;
			}
			return true;
		}

		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1507))
			{
				return WrappersManagerImpl.GetPatch(1507).__Gen_Wrap_555(ref this, obj);
			}
			if (obj is BitArray128 && data1.Equals(((BitArray128)obj).data1))
			{
				return data2.Equals(((BitArray128)obj).data2);
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1508))
			{
				return WrappersManagerImpl.GetPatch(1508).__Gen_Wrap_556(ref this);
			}
			return (unchecked(1755735569 * -1521134295) + data1.GetHashCode()) * -1521134295 + data2.GetHashCode();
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
