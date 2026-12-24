namespace VGame.TranslucentImage
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct ActiveRegionMergeJob : IJob
	{
		[Unity.Collections.ReadOnly]
		public NativeList<ActiveRegion> activeRegions;

		[Unity.Collections.ReadOnly]
		public NativeList<Matrix4x4> vpMatrices;

		public Vector2 screenSize;

		public Rect viewport;

		public NativeArray<Rect> merged;

		public unsafe void Execute()
		{
			float num = 1f;
			float num2 = 1f;
			float num3 = 0f;
			float num4 = 0f;
			Vector2 vector = new Vector2(1f / screenSize.x, 1f / screenSize.y);
			for (int i = 0; i < activeRegions.Length; i++)
			{
				ActiveRegion activeRegion = activeRegions[i];
				Rect rect = activeRegion.rect;
				Vector2* ptr = stackalloc Vector2[4]
				{
					new Vector2(rect.x, rect.y),
					new Vector2(rect.x, rect.yMax),
					new Vector2(rect.xMax, rect.yMax),
					new Vector2(rect.xMax, rect.y)
				};
				for (int j = 0; j < 4; j++)
				{
					Vector3 vector2 = activeRegion.localToWorld.MultiplyPoint3x4(ptr[j]);
					Vector2 vector5;
					if (activeRegion.IsWorldSpace)
					{
						Vector4 vector3 = vector2;
						vector3.w = 1f;
						Vector4 vector4 = vpMatrices[activeRegion.vpMatrixCacheIndex.index] * vector3;
						vector5 = new Vector2(vector4.x, vector4.y) / vector4.w * 0.5f + new Vector2(0.5f, 0.5f);
					}
					else
					{
						vector5 = vector2 * vector;
						vector5 = (vector5 - viewport.min) / viewport.size;
					}
					num = Mathf.Min(num, vector5.x);
					num2 = Mathf.Min(num2, vector5.y);
					num3 = Mathf.Max(num3, vector5.x);
					num4 = Mathf.Max(num4, vector5.y);
				}
			}
			merged[0] = new Rect(num, num2, num3 - num, num4 - num2);
		}
	}
}
