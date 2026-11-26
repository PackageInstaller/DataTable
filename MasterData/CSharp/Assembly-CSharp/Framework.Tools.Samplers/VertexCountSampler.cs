using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;

namespace Framework.Tools.Samplers;

public class VertexCountSampler : ISampler
{
	private ProfilerRecorder setPassCallsRecorder;

	private ProfilerRecorder totalBatchesRecorder;

	private ProfilerRecorder drawCallsRecorder;

	private ProfilerRecorder trianglesRecorder;

	private ProfilerRecorder verticesRecorder;

	private ProfilerRecorder playerLoopRecorder;

	private ProfilerRecorder renderPipelineRecorder;

	public Vector3 position;

	public Vector3 rotation;

	public long setPassCalls;

	public long totalBatches;

	public long drawCalls;

	public long triangles;

	public long vertices;

	public float playerLoopTime;

	public float renderPipelineTime;

	public float frameTime;

	public int frameCount;

	public string timestamp;

	private MapLimitConfig limitConfig;

	private long maxSetPassCalls;

	private long maxTotalBatches;

	private long maxDrawCalls;

	private long maxTriangles;

	private long maxVertices;

	private FileStream saveStream;

	private List<string> m_exceedList = new List<string>();

	public VertexCountSampler(FileStream fileStream, MapLimitConfig config)
	{
		Initialize();
		limitConfig = config;
		saveStream = fileStream;
		maxSetPassCalls = (long)((float)limitConfig.SetPassCall * limitConfig.threshold) + limitConfig.SetPassCall;
		maxTotalBatches = (long)((float)limitConfig.Batches * limitConfig.threshold) + limitConfig.Batches;
		maxDrawCalls = (long)((float)limitConfig.DrawCall * limitConfig.threshold) + limitConfig.DrawCall;
		maxTriangles = (long)((float)limitConfig.Triangles * limitConfig.threshold) + limitConfig.Triangles;
		maxVertices = (long)((float)limitConfig.Vertices * limitConfig.threshold) + limitConfig.Vertices;
	}

	private void StartProfiling()
	{
		setPassCallsRecorder.Start();
		totalBatchesRecorder.Start();
		drawCallsRecorder.Start();
		trianglesRecorder.Start();
		verticesRecorder.Start();
		playerLoopRecorder.Start();
		renderPipelineRecorder.Start();
	}

	public void Reset()
	{
		setPassCallsRecorder.Reset();
		totalBatchesRecorder.Reset();
		drawCallsRecorder.Reset();
		trianglesRecorder.Reset();
		verticesRecorder.Reset();
		playerLoopRecorder.Reset();
		renderPipelineRecorder.Reset();
	}

	public void Dispose()
	{
		setPassCallsRecorder.Dispose();
		totalBatchesRecorder.Dispose();
		drawCallsRecorder.Dispose();
		trianglesRecorder.Dispose();
		verticesRecorder.Dispose();
		playerLoopRecorder.Dispose();
		renderPipelineRecorder.Dispose();
	}

	private void UpdatePerformanceData()
	{
		if (setPassCallsRecorder.Valid)
		{
			setPassCalls = setPassCallsRecorder.LastValue;
		}
		if (totalBatchesRecorder.Valid)
		{
			totalBatches = totalBatchesRecorder.LastValue;
		}
		if (drawCallsRecorder.Valid)
		{
			drawCalls = drawCallsRecorder.LastValue;
		}
		if (trianglesRecorder.Valid)
		{
			triangles = trianglesRecorder.LastValue;
		}
		if (verticesRecorder.Valid)
		{
			vertices = verticesRecorder.LastValue;
		}
		if (playerLoopRecorder.Valid)
		{
			playerLoopTime = (float)playerLoopRecorder.LastValue / 1000000f;
		}
		if (renderPipelineRecorder.Valid)
		{
			renderPipelineTime = (float)renderPipelineRecorder.LastValue / 1000000f;
		}
		frameTime = Time.deltaTime * 1000f;
		frameCount = Time.frameCount;
	}

	public void Initialize()
	{
		setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
		totalBatchesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Total Batches Count");
		drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
		trianglesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
		verticesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count");
		playerLoopRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "PlayerLoop", 30);
		renderPipelineRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Inl_UniversalRenderTotal", 30);
	}

	public void Sample(Vector3 position, Vector3 rotation)
	{
		this.position = position;
		this.rotation = rotation;
		UpdatePerformanceData();
		WriteToCsv();
		Reset();
		StartProfiling();
	}

	public void Stop()
	{
		Dispose();
	}

	private void WriteToCsv()
	{
		if (saveStream == null || !saveStream.CanWrite)
		{
			Debug.LogError("无法写入文件流，请确保 FileStream 已正确初始化。");
			return;
		}
		if (setPassCalls > maxSetPassCalls)
		{
			m_exceedList.Add($"SetPassCalls={setPassCalls}");
		}
		if (totalBatches > maxTotalBatches)
		{
			m_exceedList.Add($"Batches={totalBatches}");
		}
		if (drawCalls > maxDrawCalls)
		{
			m_exceedList.Add($"DrawCalls={drawCalls}");
		}
		if (triangles > maxTriangles)
		{
			m_exceedList.Add($"Triangles={triangles}");
		}
		if (vertices > maxVertices)
		{
			m_exceedList.Add($"Vertices={vertices}");
		}
		if (m_exceedList.Count > 0)
		{
			string text = string.Join(";", m_exceedList);
			using (StreamWriter streamWriter = new StreamWriter(saveStream, Encoding.UTF8, 8192, leaveOpen: true))
			{
				streamWriter.WriteLine($"{position.x}|{position.y}|{position.z}," + $"{rotation.x}|{rotation.y}|{rotation.z}," + $"{setPassCalls},{drawCalls},{triangles},{vertices}," + text);
			}
			m_exceedList.Clear();
		}
	}
}
