namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
	public struct BitArray8 : IBitArray
	{
		[SerializeField]
		private byte data;

		public uint capacity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1418))
				{
					return WrappersManagerImpl.GetPatch(1418).__Gen_Wrap_487(ref this);
				}
				return 8u;
			}
		}

		public bool allFalse
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1419))
				{
					return WrappersManagerImpl.GetPatch(1419).__Gen_Wrap_488(ref this);
				}
				return data == 0;
			}
		}

		public bool allTrue
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1420))
				{
					return WrappersManagerImpl.GetPatch(1420).__Gen_Wrap_488(ref this);
				}
				return data == byte.MaxValue;
			}
		}

		public string humanizedData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1421))
				{
					return WrappersManagerImpl.GetPatch(1421).__Gen_Wrap_489(ref this);
				}
				return string.Format("{0, " + capacity + "}", Convert.ToString(data, 2)).Replace(' ', '0');
			}
		}

		public bool this[uint index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1422))
				{
					return WrappersManagerImpl.GetPatch(1422).__Gen_Wrap_491(ref this, index);
				}
				return BitArrayUtilities.Get8(index, data);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1424))
				{
					WrappersManagerImpl.GetPatch(1424).__Gen_Wrap_493(ref this, index, value);
				}
				else
				{
					BitArrayUtilities.Set8(index, ref data, value);
				}
			}
		}

		public BitArray8(byte initValue)
		{
			data = initValue;
		}

		public BitArray8(IEnumerable<uint> bitIndexTrue)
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
					data |= (byte)(1 << (int)num2);
				}
			}
		}

		public static BitArray8 operator ~(BitArray8 a)
		{
			if (WrappersManagerImpl.IsPatched(1426))
			{
				return WrappersManagerImpl.GetPatch(1426).__Gen_Wrap_494(a);
			}
			return new BitArray8((byte)(~a.data));
		}

		public static BitArray8 operator |(BitArray8 a, BitArray8 b)
		{
			if (WrappersManagerImpl.IsPatched(1427))
			{
				return WrappersManagerImpl.GetPatch(1427).__Gen_Wrap_495(a, b);
			}
			return new BitArray8((byte)(a.data | b.data));
		}

		public static BitArray8 operator &(BitArray8 a, BitArray8 b)
		{
			if (WrappersManagerImpl.IsPatched(1428))
			{
				return WrappersManagerImpl.GetPatch(1428).__Gen_Wrap_495(a, b);
			}
			return new BitArray8((byte)(a.data & b.data));
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1429))
			{
				return WrappersManagerImpl.GetPatch(1429).__Gen_Wrap_496(ref this, other);
			}
			return this & (BitArray8)(object)other;
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (WrappersManagerImpl.IsPatched(1430))
			{
				return WrappersManagerImpl.GetPatch(1430).__Gen_Wrap_496(ref this, other);
			}
			return this | (BitArray8)(object)other;
		}

		public IBitArray BitNot()
		{
			if (WrappersManagerImpl.IsPatched(1431))
			{
				return WrappersManagerImpl.GetPatch(1431).__Gen_Wrap_497(ref this);
			}
			return ~this;
		}

		public static bool operator ==(BitArray8 a, BitArray8 b)
		{
			if (WrappersManagerImpl.IsPatched(1432))
			{
				return WrappersManagerImpl.GetPatch(1432).__Gen_Wrap_498(a, b);
			}
			return a.data == b.data;
		}

		public static bool operator !=(BitArray8 a, BitArray8 b)
		{
			if (WrappersManagerImpl.IsPatched(1433))
			{
				return WrappersManagerImpl.GetPatch(1433).__Gen_Wrap_498(a, b);
			}
			return a.data != b.data;
		}

		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1434))
			{
				return WrappersManagerImpl.GetPatch(1434).__Gen_Wrap_499(ref this, obj);
			}
			if (obj is BitArray8)
			{
				return ((BitArray8)obj).data == data;
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1435))
			{
				return WrappersManagerImpl.GetPatch(1435).__Gen_Wrap_500(ref this);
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
