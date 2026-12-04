using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace IQIGame.Collections;

public static class NativeColliderUtility
{
	[BurstCompile]
	public struct MinMaxFilterJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4> sphere;

		[ReadOnly]
		public NativeArray<NativeObb> obb;

		[WriteOnly]
		public NativeArray<float3x2> result;

		public void Execute(int index)
		{
			float3 minRes = new float3(float.MaxValue, float.MaxValue, float.MaxValue);
			float3 maxRes = new float3(float.MinValue, float.MinValue, float.MinValue);
			if (sphere.Length > index)
			{
				float4 float5 = sphere.get_Item(index);
				float3 min = new float3(float5.x - float5.w, float5.y - float5.w, float5.z - float5.w);
				float3 max = new float3(float5.x + float5.w, float5.y + float5.w, float5.z + float5.w);
				MinMaxFilter(min, max, ref minRes, ref maxRes);
			}
			if (obb.Length > index)
			{
				float3 res = new float3(float.MaxValue, float.MaxValue, float.MaxValue);
				float3 res2 = new float3(float.MinValue, float.MinValue, float.MinValue);
				for (int i = 0; i < 8; i++)
				{
					float3 corner = obb.get_Item(index).GetCorner(i);
					MinFilter(corner, ref res);
					MaxFilter(corner, ref res2);
				}
				MinMaxFilter(res, res2, ref minRes, ref maxRes);
			}
			result.set_Item(index, new float3x2(minRes, maxRes));
		}
	}

	[BurstCompile]
	public struct BoundCollectJob : IJob
	{
		[ReadOnly]
		public NativeArray<float3x2> minmax;

		[WriteOnly]
		public NativeArray<float3x2> boundResult;

		public void Execute()
		{
			float3 minRes = new float3(float.MaxValue, float.MaxValue, float.MaxValue);
			float3 maxRes = new float3(float.MinValue, float.MinValue, float.MinValue);
			for (int i = 0; i < minmax.Length; i++)
			{
				float3 c = minmax.get_Item(i).c0;
				float3 c2 = minmax.get_Item(i).c1;
				MinMaxFilter(c, c2, ref minRes, ref maxRes);
			}
			boundResult.set_Item(0, new float3x2(minRes, maxRes));
		}
	}

	public struct ObbPlanesJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<NativeObb> obb;

		[WriteOnly]
		public NativeArray<float4x4> result;

		public void Execute(int index)
		{
			if (obb.Length > index)
			{
				int num = index * 6;
				result.set_Item(num++, obb.get_Item(index).GetPlane(0));
				result.set_Item(num++, obb.get_Item(index).GetPlane(1));
				result.set_Item(num++, obb.get_Item(index).GetPlane(2));
				result.set_Item(num++, obb.get_Item(index).GetPlane(3));
				result.set_Item(num++, obb.get_Item(index).GetPlane(4));
				result.set_Item(num++, obb.get_Item(index).GetPlane(5));
			}
		}
	}

	[BurstCompile]
	public struct ObbPlanesCullingJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4x4> planes;

		[ReadOnly]
		public float3 lightNormal;

		[WriteOnly]
		public int frontCount;

		public void Execute(int index)
		{
		}
	}

	public static void MinFilter(float3 min, ref float3 res)
	{
		float x = ((min.x < res.x) ? min.x : res.x);
		float y = ((min.y < res.y) ? min.y : res.y);
		float z = ((min.z < res.z) ? min.z : res.z);
		res = new float3(x, y, z);
	}

	public static void MaxFilter(float3 max, ref float3 res)
	{
		float x = ((max.x > res.x) ? max.x : res.x);
		float y = ((max.y > res.y) ? max.y : res.y);
		float z = ((max.z > res.z) ? max.z : res.z);
		res = new float3(x, y, z);
	}

	public static void MinMaxFilter(float3 min, float3 max, ref float3 minRes, ref float3 maxRes)
	{
		MinFilter(min, ref minRes);
		MaxFilter(max, ref maxRes);
	}

	public static void GetOBBCorners(float3 p, float3 x, float3 y, float3 z, ref NativeArray<float3> corners)
	{
		if (corners.IsCreated && corners.Length >= 8)
		{
			corners.set_Item(0, p + x + y + z);
			corners.set_Item(1, p - x + y + z);
			corners.set_Item(2, p - x + y - z);
			corners.set_Item(3, p + x + y - z);
			corners.set_Item(4, p + x - y + z);
			corners.set_Item(5, p - x - y + z);
			corners.set_Item(6, p - x - y - z);
			corners.set_Item(7, p + x - y - z);
		}
	}
}
