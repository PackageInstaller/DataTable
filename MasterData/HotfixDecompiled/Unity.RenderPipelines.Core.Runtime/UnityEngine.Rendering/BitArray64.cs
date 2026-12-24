namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
	public struct BitArray64 : IBitArray
	{
		[SerializeField]
		private ulong data;

		public uint capacity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1473))
				{
					return WrappersManagerImpl.GetPatch(1473).__Gen_Wrap_529(ref this);
				}
				return 64u;
			}
		}

		public bool allFalse
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1474))
				{
					return WrappersManagerImpl.GetPatch(1474).__Gen_Wrap_530(ref this);
				}
				return data == 0;
			}
		}

		public bool allTrue
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1475))
				{
					return WrappersManagerImpl.GetPatch(1475).__Gen_Wrap_530(ref this);
				}
				return data == ulong.MaxValue;
			}
		}

		public string humanizedData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1476))
				{
					return WrappersManagerImpl.GetPatch(1476).__Gen_Wrap_531(ref this);
				}
				return Regex.Replace(string.Format("{0, " + capacity + "}", Convert.ToString((long)data, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');
			}
		}

		public bool this[uint index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1477))
				{
					return WrappersManagerImpl.GetPatch(1477).__Gen_Wrap_533(ref this, index);
				}
				return BitArrayUtilities.Get64(index, data);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1479))
				{
					WrappersManagerImpl.GetPatch(1479).__Gen_Wrap_535(ref this, index, value);
				}
				else
				{
					BitArrayUtilities.Set64(index, ref data, value);
				}
			}
		}

		public BitArray64(ulong initValue)
		{
			data = initValue;
		}

		public BitArray64(IEnumerable<uint> bitIndexTrue)
		{
			data = 0uL;
			if (bitIndexTrue == null)
			{
				return;
			}
			for (int num = bitIndexTrue.Count() - 1; num >= 0; num--)
			{
				uint num2 = bitIndexTrue.ElementAt(num);
				if (num2 < capacity)
				{
					data |= (ulong)(1L << (int)num2);
				}
			}
		}

		public static BitArray64 operator ~(BitArray64 a)
		{
			if (WrappersManagerImpl.IsPatched(1481))
			{
				return WrappersManagerImpl.GetPatch(1481).__Gen_Wrap_536(a);
			}
			return new BitArray64(~a.data);
		}

		public static BitArray64 operator |(BitArray64 a, BitArray64 b)
		{
			if (WrappersManagerImpl.IsPatched(1482))
			{
				return WrappersManagerImpl.GetPatch(1482).__Gen_Wrap_537(a, b);
			}
			return new BitArray64(a.data | b.data);
		}

		public static BitArray64 operator &(BitArray64 a, BitArray64 b)
		{
			if (WrappersManagerImpl.IsPatched(1483))
			{
				return WrappersManagerImpl.GetPatch(1483).__Gen_Wrap_537(a, b);
			}
			return new BitArray64(a.data & b.data);
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1484))
			{
				return WrappersManagerImpl.GetPatch(1484).__Gen_Wrap_538(ref this, other);
			}
			return this & (BitArray64)(object)other;
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1485))
			{
				return WrappersManagerImpl.GetPatch(1485).__Gen_Wrap_538(ref this, other);
			}
			return this | (BitArray64)(object)other;
		}

		public IBitArray BitNot()
		{
			if (WrappersManagerImpl.IsPatched(1486))
			{
				return WrappersManagerImpl.GetPatch(1486).__Gen_Wrap_539(ref this);
			}
			return ~this;
		}

		public static bool operator ==(BitArray64 a, BitArray64 b)
		{
			if (WrappersManagerImpl.IsPatched(1487))
			{
				return WrappersManagerImpl.GetPatch(1487).__Gen_Wrap_540(a, b);
			}
			return a.data == b.data;
		}

		public static bool operator !=(BitArray64 a, BitArray64 b)
		{
			if (WrappersManagerImpl.IsPatched(1488))
			{
				return WrappersManagerImpl.GetPatch(1488).__Gen_Wrap_540(a, b);
			}
			return a.data != b.data;
		}

		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1489))
			{
				return WrappersManagerImpl.GetPatch(1489).__Gen_Wrap_541(ref this, obj);
			}
			if (obj is BitArray64)
			{
				return ((BitArray64)obj).data == data;
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1490))
			{
				return WrappersManagerImpl.GetPatch(1490).__Gen_Wrap_542(ref this);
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
