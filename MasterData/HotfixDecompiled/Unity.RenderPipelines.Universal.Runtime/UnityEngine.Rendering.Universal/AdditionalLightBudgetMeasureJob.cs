namespace UnityEngine.Rendering.Universal
{
	[BurstCompile(FloatMode = FloatMode.Fast, DisableSafetyChecks = true, OptimizeFor = OptimizeFor.Performance)]
	internal struct AdditionalLightBudgetMeasureJob : IJobFor
	{
		public const int k_SampleCount = 16;

		public const int k_BatchSize = 4;

		private const float k_MinWeightDepthSq = 0.25f;

		private const float k_MaxSampleLit = 16f;

		[Unity.Collections.ReadOnly]
		public NativeArray<VisibleLight> visibleLights;

		[Unity.Collections.ReadOnly]
		public NativeArray<byte> lights;

		[Unity.Collections.ReadOnly]
		public NativeArray<float4> lightParams;

		[Unity.Collections.ReadOnly]
		public NativeArray<float4> sampleTable;

		[WriteOnly]
		public NativeArray<float> meanLit;

		public float4x4 worldToView;

		public float2 viewPlaneHalfSize;

		public float near;

		public float far;

		public bool isOrthographic;

		private float3 ToView(float3 v, float w)
		{
			float3 xyz = math.mul(worldToView, new float4(v, w)).xyz;
			xyz.z = 0f - xyz.z;
			return xyz;
		}

		public void Execute(int item)
		{
			meanLit[item] = (((lights[item] & 1) != 0) ? MeanLitInFrustum(item) : 0f);
		}

		private float MeanLitInFrustum(int item)
		{
			VisibleLight visibleLight = visibleLights[item];
			float4 float5 = lightParams[item];
			float4x4 float4x5 = visibleLight.localToWorldMatrix;
			float3 float6 = ToView(float4x5.c3.xyz, 1f);
			float3 float7 = math.normalize(ToView(float4x5.c0.xyz, 0f));
			float3 float8 = math.normalize(ToView(float4x5.c1.xyz, 0f));
			float3 float9 = math.normalize(ToView(float4x5.c2.xyz, 0f));
			float num = math.max(visibleLight.range, 0.001f);
			float num2 = 1f / (num * num);
			float num3 = 1f - float5.w;
			float2 float10 = (isOrthographic ? float2.zero : viewPlaneHalfSize);
			float2 float11 = (isOrthographic ? viewPlaneHalfSize : float2.zero);
			float4 x = 0f;
			float4 x2 = 0f;
			for (int i = 0; i < 4; i++)
			{
				float4 float12 = sampleTable[i * 4];
				float4 float13 = sampleTable[i * 4 + 1];
				float4 float14 = sampleTable[i * 4 + 2] * num;
				float4 float15 = sampleTable[i * 4 + 3];
				float4 float16 = 1f - float15 * num3;
				float4 float17 = math.sqrt(math.max(0f, 1f - float16 * float16));
				float4 float18 = float17 * float12 * float14;
				float4 float19 = float17 * float13 * float14;
				float4 float20 = float16 * float14;
				float4 x3 = float6.x + float7.x * float18 + float8.x * float19 + float9.x * float20;
				float4 x4 = float6.y + float7.y * float18 + float8.y * float19 + float9.y * float20;
				float4 float21 = float6.z + float7.z * float18 + float8.z * float19 + float9.z * float20;
				float4 float22 = float21 * float10.x + float11.x;
				float4 float23 = float21 * float10.y + float11.y;
				bool4 c = (float21 >= near) & (float21 <= far) & (math.abs(x3) <= float22) & (math.abs(x4) <= float23);
				float4 float24 = math.max(float14 * float14, 0.0001f);
				float4 float25 = float24 * num2;
				float4 float26 = math.saturate(1f - float25 * float25);
				float4 float27 = math.saturate(float16 * float5.y + float5.z);
				float4 float28 = float26 * float26 / float24 * (float27 * float27);
				float4 b = (isOrthographic ? ((float4)1f) : (1f / math.max(float21 * float21, 0.25f)));
				b = math.select(0f, b, c);
				x += b;
				x2 += b * math.min(float5.x * float28, 16f);
			}
			float num4 = math.csum(x);
			float num5 = math.csum(x2);
			if (!(num4 > 0f))
			{
				return 0f;
			}
			return num5 / num4;
		}
	}
}
