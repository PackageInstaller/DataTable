using System;
using UnityEngine;

public sealed class ViewTrapezoidCulling : IDisposable
{
	private ComputeBuffer pointsBuffer;

	private ComputeBuffer argsBuffer;

	private ComputeBuffer cullingResult;

	private void ResizeCullingBuffer(int length)
	{
		if ((cullingResult?.count ?? 0) < length)
		{
			cullingResult?.Release();
			cullingResult = new ComputeBuffer(length, 16, ComputeBufferType.Append);
		}
		cullingResult.SetCounterValue(0u);
	}

	public void SetupBuffers(ComputeBuffer pBuffer, ComputeBuffer aBuffer)
	{
		pointsBuffer = pBuffer;
		argsBuffer = aBuffer;
		ResizeCullingBuffer(pointsBuffer.count);
	}

	public ComputeBuffer Culling(ComputeShader cs, Vector4[] TrapezoidPoints)
	{
		int kernelIndex = cs.FindKernel("CullingMain");
		cs.SetBuffer(kernelIndex, "pointsBuffer", pointsBuffer);
		cs.SetBuffer(kernelIndex, "cullingResult", cullingResult);
		int count = pointsBuffer.count;
		cs.SetVectorArray("trapezoidClockwise", TrapezoidPoints);
		cs.Dispatch(kernelIndex, 1 + count / 512, 1, 1);
		ComputeBuffer.CopyCount(cullingResult, argsBuffer, 4);
		return cullingResult;
	}

	public void Dispose()
	{
		cullingResult?.Release();
	}
}
