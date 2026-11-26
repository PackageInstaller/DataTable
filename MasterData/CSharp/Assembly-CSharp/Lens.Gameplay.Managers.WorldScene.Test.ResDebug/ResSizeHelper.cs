using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class ResSizeHelper
{
	public static long CalculateTextureSize(Texture texture)
	{
		_ = texture.width;
		_ = texture.height;
		uint blockSize = GraphicsFormatUtility.GetBlockSize(texture.graphicsFormat);
		uint blockWidth = GraphicsFormatUtility.GetBlockWidth(texture.graphicsFormat);
		uint blockHeight = GraphicsFormatUtility.GetBlockHeight(texture.graphicsFormat);
		int num = ((texture.mipmapCount > 1) ? 4 : 3);
		long result = texture.width * texture.height * blockSize / blockWidth / blockHeight * num / 3;
		Debug.Log($"{texture.graphicsFormat} {blockSize}, {blockWidth}, {blockHeight}", texture);
		return result;
	}

	public static long CalculateTextureSizeByU(Texture texture)
	{
		return Profiler.GetRuntimeMemorySizeLong(texture);
	}

	public static long CalculateMeshSize(Mesh mesh)
	{
		long num = (long)mesh.GetVertexBufferStride(0) * (long)mesh.vertexCount;
		int num2 = ((mesh.indexFormat == IndexFormat.UInt32) ? 4 : 2);
		long num3 = 0L;
		for (int i = 0; i < mesh.subMeshCount; i++)
		{
			num3 += num2 * mesh.GetIndexCount(i);
		}
		return num + num3;
	}

	public static long GetResSize(Object obj)
	{
		if (obj is Texture)
		{
			return CalculateTextureSizeByU((Texture)obj);
		}
		if (obj is Mesh)
		{
			return CalculateMeshSize((Mesh)obj);
		}
		return Profiler.GetRuntimeMemorySizeLong(obj);
	}
}
