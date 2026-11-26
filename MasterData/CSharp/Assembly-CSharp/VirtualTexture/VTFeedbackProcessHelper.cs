using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Mathematics;

namespace VirtualTexture;

public static class VTFeedbackProcessHelper
{
	[MethodImpl((MethodImplOptions)256)]
	public static NativeList<uint4> GetMipBucket(VTFeedbackProcessData data, int mip)
	{
		return mip switch
		{
			0 => data.PageBucketsMip0, 
			1 => data.PageBucketsMip1, 
			2 => data.PageBucketsMip2, 
			3 => data.PageBucketsMip3, 
			_ => data.PageBucketsMip4, 
		};
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool IsMipBucketsInitialized(VTFeedbackProcessData data)
	{
		if (data.PageBucketsMip0.IsCreated && data.PageBucketsMip1.IsCreated && data.PageBucketsMip2.IsCreated && data.PageBucketsMip3.IsCreated)
		{
			return data.PageBucketsMip4.IsCreated;
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool IsHeapDataInitialized(VTFeedbackProcessData data)
	{
		if (data.HeapArray.IsCreated && data.PositionMapArray.IsCreated && data.LruKeysArray.IsCreated)
		{
			return data.HeapCount > 0;
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool IsPageDataInitialized(VTFeedbackProcessData data)
	{
		if (data.PageDataArray.IsCreated)
		{
			return data.MipOffsets.IsCreated;
		}
		return false;
	}
}
