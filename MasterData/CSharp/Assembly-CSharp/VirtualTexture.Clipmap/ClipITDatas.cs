using UnityEngine;

namespace VirtualTexture.Clipmap;

public class ClipITDatas
{
	public ComputeBuffer RequestBuffer;

	public int RequestBufferCapacity;

	public ComputeShader ITComputeShader;

	public int WriteITKernel;

	public int ITSize;
}
