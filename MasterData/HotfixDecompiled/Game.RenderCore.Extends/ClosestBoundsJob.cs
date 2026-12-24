[BurstCompile]
internal struct ClosestBoundsJob : IJob
{
	public Quaternion lightRotation;

	public NativeList<Bounds> BoundsList;

	public NativeArray<Vector3> s_boundOffsets;

	public NativeReference<Vector3> centerWS;

	public NativeReference<Bounds> outBounds;

	public NativeReference<float> halfDis;

	public NativeReference<float> size;

	public void Execute()
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, lightRotation, Vector3.one);
		Matrix4x4 inverse = matrix4x.inverse;
		bool flag = false;
		Bounds bounds = default;
		Bounds value = default;
		for (int i = 0; i < BoundsList.Length; i++)
		{
			Bounds bounds2 = BoundsList[i];
			Vector3 extents = bounds2.extents;
			Vector3 center = bounds2.center;
			Matrix4x4 matrix4x2 = inverse;
			for (int j = 0; j < 8; j++)
			{
				Vector3 vector = s_boundOffsets[j];
				Vector3 point = center;
				point.x += vector.x * extents.x;
				point.y += vector.y * extents.y;
				point.z += vector.z * extents.z;
				Vector3 vector2 = matrix4x2.MultiplyPoint3x4(point);
				if (!flag)
				{
					bounds = new Bounds(vector2, Vector3.zero);
					flag = true;
					value = bounds2;
				}
				else
				{
					bounds.Encapsulate(vector2);
					value.Encapsulate(bounds2);
				}
			}
		}
		outBounds.Value = value;
		centerWS.Value = matrix4x.MultiplyPoint3x4(bounds.center);
		size.Value = Mathf.Max(bounds.extents.x, bounds.extents.y);
		halfDis.Value = bounds.extents.z;
	}
}
