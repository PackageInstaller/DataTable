namespace UnityEngine.Rendering.Universal
{
	[BurstCompile]
	internal struct LightMinMaxZJob : IJobFor
	{
		public Fixed2<float4x4> worldToViews;

		[Unity.Collections.ReadOnly]
		public NativeArray<VisibleLight> lights;

		public NativeArray<float2> minMaxZs;

		public void Execute(int index)
		{
			int index2 = index % lights.Length;
			VisibleLight visibleLight = lights[index2];
			float4x4 float4x5 = visibleLight.localToWorldMatrix;
			float3 xyz = float4x5.c3.xyz;
			int index3 = index / lights.Length;
			float4x4 a = worldToViews[index3];
			float3 xyz2 = math.mul(a, math.float4(xyz, 1f)).xyz;
			xyz2.z *= -1f;
			float2 value = math.float2(xyz2.z - visibleLight.range, xyz2.z + visibleLight.range);
			if (visibleLight.lightType == LightType.Spot)
			{
				float num = math.radians(visibleLight.spotAngle) * 0.5f;
				float num2 = math.cos(num);
				float num3 = visibleLight.range * num2;
				float3 xyz3 = float4x5.c2.xyz;
				float3 xyz4 = xyz + xyz3 * num3;
				float3 xyz5 = math.mul(a, math.float4(xyz4, 1f)).xyz;
				xyz5.z *= -1f;
				float x = MathF.PI / 2f - num;
				float num4 = visibleLight.range * num2 * math.sin(num) / math.sin(x);
				float3 float5 = xyz5 - xyz2;
				float num5 = math.sqrt(1f - float5.z * float5.z / math.dot(float5, float5));
				if (0f - float5.z < num3 * num2)
				{
					value.x = math.min(xyz2.z, xyz5.z - num5 * num4);
				}
				if (float5.z < num3 * num2)
				{
					value.y = math.max(xyz2.z, xyz5.z + num5 * num4);
				}
			}
			value.x = math.max(value.x, 0f);
			value.y = math.max(value.y, 0f);
			minMaxZs[index] = value;
		}
	}
}
