namespace YIUIFramework
{
	public struct SphereBounds(Vector3 center, float radius)
	{
		public Vector3 Center { get; set; } = center;

		public float Radius { get; set; } = radius;

		[IDTag(0)]
		public bool Intersects(SphereBounds bounds)
		{
			if (WrappersManagerImpl.IsPatched(2530))
			{
				return WrappersManagerImpl.GetPatch(2530).__Gen_Wrap_494(ref this, bounds);
			}
			float sqrMagnitude = (Center - bounds.Center).sqrMagnitude;
			float num = Radius + bounds.Radius;
			return sqrMagnitude <= num * num;
		}

		[IDTag(1)]
		public bool Intersects(Bounds bounds)
		{
			if (WrappersManagerImpl.IsPatched(2533))
			{
				return WrappersManagerImpl.GetPatch(2533).__Gen_Wrap_495(ref this, bounds);
			}
			if (bounds.Contains(Center))
			{
				return true;
			}
			Vector3 min = bounds.min;
			Vector3 max = bounds.max;
			float num = 0f;
			float num2 = 0f;
			if (Center.x < min.x)
			{
				num = Center.x - min.x;
				num2 += num * num;
			}
			else if (Center.x > max.x)
			{
				num = Center.x - max.x;
				num2 += num * num;
			}
			if (Center.y < min.y)
			{
				num = Center.y - min.y;
				num2 += num * num;
			}
			else if (Center.y > max.y)
			{
				num = Center.y - max.y;
				num2 += num * num;
			}
			if (Center.z < min.z)
			{
				num = Center.z - min.z;
				num2 += num * num;
			}
			else if (Center.z > max.z)
			{
				num = Center.z - max.z;
				num2 += num * num;
			}
			return num2 <= Radius * Radius;
		}
	}
}
