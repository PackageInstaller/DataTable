namespace Unity.Mathematics.Geometry
{
	[Serializable]
	[Il2CppEagerStaticClassConstruction]
	internal struct MinMaxAABB(float3 min, float3 max) : IEquatable<MinMaxAABB>
	{
		public float3 Min = min;

		public float3 Max = max;

		public float3 Extents => Max - Min;

		public float3 HalfExtents => (Max - Min) * 0.5f;

		public float3 Center => (Max + Min) * 0.5f;

		public bool IsValid => math.all(Min <= Max);

		public float SurfaceArea
		{
			get
			{
				float3 x = Max - Min;
				return 2f * math.dot(x, x.yzx);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public static MinMaxAABB CreateFromCenterAndExtents(float3 center, float3 extents)
		{
			return CreateFromCenterAndHalfExtents(center, extents * 0.5f);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static MinMaxAABB CreateFromCenterAndHalfExtents(float3 center, float3 halfExtents)
		{
			return new MinMaxAABB(center - halfExtents, center + halfExtents);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Contains(float3 point)
		{
			return math.all((point >= Min) & (point <= Max));
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Contains(MinMaxAABB aabb)
		{
			return math.all((Min <= aabb.Min) & (Max >= aabb.Max));
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Overlaps(MinMaxAABB aabb)
		{
			return math.all((Max >= aabb.Min) & (Min <= aabb.Max));
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Expand(float signedDistance)
		{
			Min -= signedDistance;
			Max += signedDistance;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Encapsulate(MinMaxAABB aabb)
		{
			Min = math.min(Min, aabb.Min);
			Max = math.max(Max, aabb.Max);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Encapsulate(float3 point)
		{
			Min = math.min(Min, point);
			Max = math.max(Max, point);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(MinMaxAABB other)
		{
			if (Min.Equals(other.Min))
			{
				return Max.Equals(other.Max);
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override string ToString()
		{
			return $"MinMaxAABB({Min}, {Max})";
		}
	}
}
