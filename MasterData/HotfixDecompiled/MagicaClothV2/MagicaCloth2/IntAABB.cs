namespace MagicaCloth2
{
	[Serializable]
	public struct IntAABB(int3 min, int3 max) : IEquatable<IntAABB>
	{
		public int3 Min = min;

		public int3 Max = max;

		public int3 Extents
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(12))
				{
					return WrappersManagerImpl.GetPatch(12).__Gen_Wrap_3(ref this);
				}
				return Max - Min;
			}
		}

		public int3 Center
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(13))
				{
					return WrappersManagerImpl.GetPatch(13).__Gen_Wrap_3(ref this);
				}
				return (Max + Min) / 2;
			}
		}

		public bool IsValid
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(14))
				{
					return WrappersManagerImpl.GetPatch(14).__Gen_Wrap_4(ref this);
				}
				return math.all(Min <= Max);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(0)]
		public bool Contains(int3 point)
		{
			if (WrappersManagerImpl.IsPatched(15))
			{
				return WrappersManagerImpl.GetPatch(15).__Gen_Wrap_5(ref this, point);
			}
			return math.all((point >= Min) & (point <= Max));
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(1)]
		public bool Contains(IntAABB aabb)
		{
			if (WrappersManagerImpl.IsPatched(16))
			{
				return WrappersManagerImpl.GetPatch(16).__Gen_Wrap_6(ref this, aabb);
			}
			return math.all((Min <= aabb.Min) & (Max >= aabb.Max));
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Overlaps(IntAABB aabb)
		{
			if (WrappersManagerImpl.IsPatched(17))
			{
				return WrappersManagerImpl.GetPatch(17).__Gen_Wrap_6(ref this, aabb);
			}
			return math.all((Max >= aabb.Min) & (Min <= aabb.Max));
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Expand(int signedDistance)
		{
			if (WrappersManagerImpl.IsPatched(18))
			{
				WrappersManagerImpl.GetPatch(18).__Gen_Wrap_7(ref this, signedDistance);
				return;
			}
			Min -= signedDistance;
			Max += signedDistance;
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(0)]
		public void Encapsulate(IntAABB aabb)
		{
			if (WrappersManagerImpl.IsPatched(19))
			{
				WrappersManagerImpl.GetPatch(19).__Gen_Wrap_8(ref this, aabb);
				return;
			}
			Min = math.min(Min, aabb.Min);
			Max = math.max(Max, aabb.Max);
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(1)]
		public void Encapsulate(int3 point)
		{
			if (WrappersManagerImpl.IsPatched(20))
			{
				WrappersManagerImpl.GetPatch(20).__Gen_Wrap_9(ref this, point);
				return;
			}
			Min = math.min(Min, point);
			Max = math.max(Max, point);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(IntAABB other)
		{
			if (WrappersManagerImpl.IsPatched(21))
			{
				return WrappersManagerImpl.GetPatch(21).__Gen_Wrap_6(ref this, other);
			}
			if (Min.Equals(other.Min))
			{
				return Max.Equals(other.Max);
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(22))
			{
				return WrappersManagerImpl.GetPatch(22).__Gen_Wrap_10(ref this);
			}
			return $"AABB({Min}, {Max})";
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
