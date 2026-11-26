using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG.FillAll;
using AzurEngine.Streaming.Utils;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

namespace AzurEngine.Streaming.BRG.Tool;

public class BrgAutoProfiler : MonoBehaviour
{
	private class WsClient
	{
		public TcpClient TcpClient;

		public NetworkStream Stream;

		public bool IsHandshakeComplete;
	}

	private ProfilerRecorder setPassCallsRecorder;

	private ProfilerRecorder totalBatchesRecorder;

	private ProfilerRecorder drawCallsRecorder;

	private ProfilerRecorder trianglesRecorder;

	private ProfilerRecorder verticesRecorder;

	private ProfilerRecorder usedBuffersCountRecorder;

	private ProfilerRecorder usedBuffersBytesRecorder;

	private ProfilerRecorder shadowCastersRecorder;

	private ProfilerRecorder playerLoopRecorder;

	private ProfilerRecorder renderPipelineRecorder;

	private string guiText;

	private bool isRecordQAData;

	private bool isRecordMemoryData;

	private bool isShowTexInfo;

	private GUIStyle labelStyle;

	private Texture2D backgroundTexture;

	private bool _openPerfPanel;

	private bool _plantMonAutoInitialized;

	private Vector2 _perfScrollPos;

	private int customFontSize = 26;

	private int customGUIHeight = 700;

	private Color greenColor = new Color(0.67f, 1f, 0f);

	private Color redColor = new Color(1f, 0.61f, 0.6f);

	private StringBuilder guisb = new StringBuilder();

	private float minRenderLoopTime;

	private float maxRenderLoopTime;

	private float averagetRenderLoopTime;

	private List<float> renderLoopTimeList = new List<float>();

	private const int AutoTestSampleWindow = 30;

	private string autoTestProgressText = "";

	[SerializeField]
	private int wsPort = 8080;

	private TcpListener tcpListener;

	private List<WsClient> wsClients = new List<WsClient>();

	private Thread listenerThread;

	private bool isWsListening;

	private const int TEX_FRAME_SIZE = 165;

	private const int TEX_BATCH_FRAME_COUNT = 60;

	private const int TEX_BATCH_HEADER_SIZE = 2;

	private const int TEX_BATCH_BUF_SIZE = 9902;

	private const byte MSG_TYPE_TEXTURE_STATS = 1;

	private static readonly string[] s_ScriptMarkerNames = new string[12]
	{
		"EarlyUpdate.UpdateTextureStreamingManager", "TextureStreamingManager.Update", "TextureStreamingManager.ResetMipLevels", "TextureStreamingManager.AddRenderer", "TextureStreamingManager.AddTexture", "TextureStreamingManager.AddStreamingRendererInfo", "TextureStreamingManager.RemoveRenderer", "TextureStreamingManager.UpdateRenderers", "TextureStreamingManager.RemoveTexture", "TextureStreamingManager.UpdateStats",
		"TextureStreamingManager.UpdateLoadingState", "TextureStreamingManager.LoadMipLevels"
	};

	private static readonly ProfilerCategory[] s_ScriptMarkerCategories = new ProfilerCategory[12]
	{
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts,
		ProfilerCategory.Scripts
	};

	private byte[] _textureBatchBuf = new byte[9902];

	private int _textureFrameIndex;

	private volatile bool _textureTestActive;

	private volatile bool _texStartRequested;

	private volatile bool _texStopRequested;

	private ProfilerRecorder[] _scriptRecorders;

	public static bool IsAutoTesting { get; private set; }

	private void OnEnable()
	{
		backgroundTexture = AssetManager.Instance.NewTexture2D("BrgAutoProfiler", 1, 1);
		backgroundTexture.name = "BrgAutoProfiler_cs";
		backgroundTexture.SetPixel(0, 0, new Color(0.3f, 0.3f, 0.3f, 0.6f));
		backgroundTexture.Apply();
		setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count", 30);
		totalBatchesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count", 30);
		drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 30);
		trianglesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count", 30);
		verticesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count", 30);
		usedBuffersCountRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Used Buffers Count", 30);
		usedBuffersBytesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Used Buffers Bytes", 30);
		shadowCastersRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count", 30);
		playerLoopRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "PlayerLoop", 30);
		renderPipelineRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Inl_UniversalRenderTotal", 30);
		StartWsServer();
	}

	private void OnDisable()
	{
		StopWsServer();
		StopScriptRecorders();
		setPassCallsRecorder.Dispose();
		totalBatchesRecorder.Dispose();
		drawCallsRecorder.Dispose();
		trianglesRecorder.Dispose();
		verticesRecorder.Dispose();
		usedBuffersCountRecorder.Dispose();
		usedBuffersBytesRecorder.Dispose();
		shadowCastersRecorder.Dispose();
		playerLoopRecorder.Dispose();
		renderPipelineRecorder.Dispose();
		AssetManager.Instance.DestroyNewAsset(backgroundTexture);
	}

	public void StartAutoTest(float baselineWarmup = 2f, float baselineSample = 5f, bool revertEachStep = false)
	{
		if (!IsAutoTesting)
		{
			StartCoroutine(RunAutoTest(baselineWarmup, baselineSample, revertEachStep));
		}
	}

	private IEnumerator RunAutoTest(float baselineWarmup, float baselineSample, bool revertEachStep)
	{
		IsAutoTesting = true;
		string modeLabel = (revertEachStep ? "单项" : "叠加");
		autoTestProgressText = "采样 baseline (" + modeLabel + "模式)...";
		IReadOnlyList<AutoTestStep> registeredSteps = BrgAutoTestRegistry.Instance.Steps;
		int totalSteps = registeredSteps.Count;
		yield return new WaitForSeconds(baselineWarmup);
		yield return new WaitForSeconds(baselineSample);
		MetricWindowStats metricWindowStats = TakeWindowStats();
		MetricSnapshot baselineMedian = metricWindowStats.median;
		MetricSnapshot prevSnapshot = baselineMedian;
		WsSendText($"{{\"type\":\"autotest_baseline\",\"mode\":\"{modeLabel}\",\"currentHigh\":{metricWindowStats.high.ToJson()},\"currentLow\":{metricWindowStats.low.ToJson()},\"currentMedian\":{metricWindowStats.median.ToJson()},\"totalSteps\":{totalSteps}}}");
		_ = "[AutoTest][" + modeLabel + "] baseline: H=" + metricWindowStats.high.ToJson() + " L=" + metricWindowStats.low.ToJson() + " M=" + metricWindowStats.median.ToJson();
		for (int i = 0; i < totalSteps; i++)
		{
			AutoTestStep step = registeredSteps.get_Item(i);
			autoTestProgressText = $"自动测试中({modeLabel}): {step.name} ({i + 1}/{totalSteps})";
			step.apply?.Invoke();
			if (step.isBrg)
			{
				yield return WaitForAssetsLoaded();
			}
			else
			{
				yield return new WaitForSeconds(step.warmupTime);
			}
			yield return new WaitForSeconds(step.sampleTime);
			MetricWindowStats metricWindowStats2 = TakeWindowStats();
			string text = MetricSnapshot.DeltaToJson(prevSnapshot, metricWindowStats2.median);
			string text2 = MetricSnapshot.PctToJson(baselineMedian, prevSnapshot, metricWindowStats2.median);
			string text3 = PlantPerfMonitor.GetSnapshot().ToJson();
			string data = "{\"type\":\"autotest_step\",\"name\":\"" + EscapeJson(step.name) + "\"," + $"\"stepIndex\":{i},\"totalSteps\":{totalSteps}," + "\"isIndirect\":" + (step.isIndirect ? "true" : "false") + ",\"mode\":\"" + modeLabel + "\",\"currentHigh\":" + metricWindowStats2.high.ToJson() + ",\"currentLow\":" + metricWindowStats2.low.ToJson() + ",\"currentMedian\":" + metricWindowStats2.median.ToJson() + ",\"delta\":" + text + ",\"pct\":" + text2 + ",\"plant\":" + text3 + "}";
			WsSendText(data);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AutoTest][" + modeLabel + "] " + step.name + ": ");
			for (int j = 0; j < MetricSnapshot.MetricNames.Length; j++)
			{
				long byIndex = prevSnapshot.GetByIndex(j);
				long byIndex2 = metricWindowStats2.high.GetByIndex(j);
				long byIndex3 = metricWindowStats2.low.GetByIndex(j);
				long byIndex4 = metricWindowStats2.median.GetByIndex(j);
				long num = byIndex4 - byIndex;
				float num2 = ((baselineMedian.GetByIndex(j) != 0L) ? ((float)num / (float)baselineMedian.GetByIndex(j) * 100f) : 0f);
				float num3 = ((byIndex != 0L) ? ((float)num / (float)byIndex * 100f) : 0f);
				stringBuilder.Append($"{MetricSnapshot.MetricNames[j]}=H{byIndex2}/L{byIndex3}/M{byIndex4}(Δ{num},B{num2:F1}%,P{num3:F1}%) ");
			}
			if (revertEachStep)
			{
				if (step.revert != null)
				{
					autoTestProgressText = "还原中(" + modeLabel + "): " + step.name;
					step.revert();
					if (step.isBrg)
					{
						yield return WaitForAssetsLoaded();
					}
					else if (step.revertWaitTime > 0f)
					{
						yield return new WaitForSeconds(step.revertWaitTime);
					}
				}
				prevSnapshot = baselineMedian;
			}
			else
			{
				prevSnapshot = metricWindowStats2.median;
			}
		}
		WsSendText($"{{\"type\":\"autotest_complete\",\"mode\":\"{modeLabel}\",\"totalSteps\":{totalSteps}}}");
		autoTestProgressText = $"测试完成 ({modeLabel}, {totalSteps} steps)";
		IsAutoTesting = false;
	}

	private IEnumerator WaitForAssetsLoaded(float checkInterval = 3f)
	{
		while (true)
		{
			if (!Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().LoadingCompleted())
			{
				yield return new WaitForSeconds(checkInterval);
				continue;
			}
			yield return new WaitForSeconds(checkInterval);
			if (Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().LoadingCompleted())
			{
				break;
			}
		}
	}

	private MetricWindowStats TakeWindowStats()
	{
		return new MetricWindowStats
		{
			high = new MetricSnapshot
			{
				setPassCalls = GetRecorderNonZeroMax(setPassCallsRecorder),
				totalBatches = GetRecorderNonZeroMax(totalBatchesRecorder),
				drawCalls = GetRecorderNonZeroMax(drawCallsRecorder),
				triangles = GetRecorderNonZeroMax(trianglesRecorder),
				vertices = GetRecorderNonZeroMax(verticesRecorder),
				usedBuffersCount = GetRecorderNonZeroMax(usedBuffersCountRecorder),
				usedBuffersBytes = GetRecorderNonZeroMax(usedBuffersBytesRecorder),
				shadowCasters = GetRecorderNonZeroMax(shadowCastersRecorder)
			},
			low = new MetricSnapshot
			{
				setPassCalls = GetRecorderNonZeroMin(setPassCallsRecorder),
				totalBatches = GetRecorderNonZeroMin(totalBatchesRecorder),
				drawCalls = GetRecorderNonZeroMin(drawCallsRecorder),
				triangles = GetRecorderNonZeroMin(trianglesRecorder),
				vertices = GetRecorderNonZeroMin(verticesRecorder),
				usedBuffersCount = GetRecorderNonZeroMin(usedBuffersCountRecorder),
				usedBuffersBytes = GetRecorderNonZeroMin(usedBuffersBytesRecorder),
				shadowCasters = GetRecorderNonZeroMin(shadowCastersRecorder)
			},
			median = new MetricSnapshot
			{
				setPassCalls = GetRecorderNonZeroMedian(setPassCallsRecorder),
				totalBatches = GetRecorderNonZeroMedian(totalBatchesRecorder),
				drawCalls = GetRecorderNonZeroMedian(drawCallsRecorder),
				triangles = GetRecorderNonZeroMedian(trianglesRecorder),
				vertices = GetRecorderNonZeroMedian(verticesRecorder),
				usedBuffersCount = GetRecorderNonZeroMedian(usedBuffersCountRecorder),
				usedBuffersBytes = GetRecorderNonZeroMedian(usedBuffersBytesRecorder),
				shadowCasters = GetRecorderNonZeroMedian(shadowCastersRecorder)
			}
		};
	}

	private unsafe static long GetRecorderNonZeroMax(ProfilerRecorder recorder)
	{
		if (!recorder.Valid || recorder.Capacity == 0)
		{
			return 0L;
		}
		ProfilerRecorderSample* ptr = stackalloc ProfilerRecorderSample[recorder.Capacity];
		int num = recorder.CopyTo(ptr, recorder.Capacity);
		long num2 = 0L;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			long value = ptr[i].Value;
			if (value != 0L)
			{
				flag = true;
				if (value > num2)
				{
					num2 = value;
				}
			}
		}
		if (!flag)
		{
			return 0L;
		}
		return num2;
	}

	private unsafe static long GetRecorderNonZeroMin(ProfilerRecorder recorder)
	{
		if (!recorder.Valid || recorder.Capacity == 0)
		{
			return 0L;
		}
		ProfilerRecorderSample* ptr = stackalloc ProfilerRecorderSample[recorder.Capacity];
		int num = recorder.CopyTo(ptr, recorder.Capacity);
		long num2 = long.MaxValue;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			long value = ptr[i].Value;
			if (value != 0L)
			{
				flag = true;
				if (value < num2)
				{
					num2 = value;
				}
			}
		}
		if (!flag)
		{
			return 0L;
		}
		return num2;
	}

	private unsafe static long GetRecorderNonZeroMedian(ProfilerRecorder recorder)
	{
		if (!recorder.Valid || recorder.Capacity == 0)
		{
			return 0L;
		}
		ProfilerRecorderSample* ptr = stackalloc ProfilerRecorderSample[recorder.Capacity];
		int num = recorder.CopyTo(ptr, recorder.Capacity);
		if (num <= 0)
		{
			return 0L;
		}
		long[] array = ArrayPool<long>.Shared.Rent(num);
		try
		{
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				long value = ptr[i].Value;
				if (value != 0L)
				{
					array[num2++] = value;
				}
			}
			if (num2 == 0)
			{
				return 0L;
			}
			Array.Sort(array, 0, num2);
			return array[num2 / 2];
		}
		finally
		{
			ArrayPool<long>.Shared.Return(array);
		}
	}

	private unsafe static double GetRecorderFrameAverage(ProfilerRecorder recorder)
	{
		if (recorder.Capacity == 0)
		{
			return 0.0;
		}
		double num = 0.0;
		ProfilerRecorderSample* ptr = stackalloc ProfilerRecorderSample[recorder.Capacity];
		int num2 = recorder.CopyTo(ptr, recorder.Capacity);
		if (num2 <= 0)
		{
			return 0.0;
		}
		for (int i = 0; i < num2; i++)
		{
			num += (double)ptr[i].Value;
		}
		return num / (double)num2;
	}

	private void Update()
	{
		if (_texStartRequested)
		{
			_texStartRequested = false;
			StartTextureTestInternal();
		}
		if (_texStopRequested)
		{
			_texStopRequested = false;
			StopTextureTestInternal();
		}
		if (_textureTestActive && wsClients.Count > 0)
		{
			int num = _textureFrameIndex;
			if (num < 0 || num >= 60)
			{
				num = 0;
				_textureFrameIndex = 0;
			}
			FillTextureFrame(_textureBatchBuf, num);
			_textureFrameIndex = num + 1;
			if (_textureFrameIndex >= 60)
			{
				int textureFrameIndex = _textureFrameIndex;
				_textureFrameIndex = 0;
				_textureBatchBuf[0] = 1;
				_textureBatchBuf[1] = (byte)textureFrameIndex;
				WsSendBinary(_textureBatchBuf, 9902);
			}
		}
		if (!_openPerfPanel)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (setPassCallsRecorder.Valid)
		{
			stringBuilder.AppendLine($"SetPass Calls: {setPassCallsRecorder.LastValue:N0}");
		}
		if (totalBatchesRecorder.Valid)
		{
			stringBuilder.AppendLine($"Batches: {totalBatchesRecorder.LastValue:N0}");
		}
		if (drawCallsRecorder.Valid)
		{
			stringBuilder.AppendLine($"Draw Calls: {drawCallsRecorder.LastValue:N0}");
		}
		if (trianglesRecorder.Valid)
		{
			stringBuilder.AppendLine($"Triangles: {trianglesRecorder.LastValue:N0}");
		}
		if (verticesRecorder.Valid)
		{
			stringBuilder.AppendLine($"Vertices: {verticesRecorder.LastValue:N0}");
		}
		if (usedBuffersCountRecorder.Valid)
		{
			stringBuilder.AppendLine($"Used Buffers Count: {usedBuffersCountRecorder.LastValue:N0}");
		}
		if (usedBuffersBytesRecorder.Valid)
		{
			stringBuilder.AppendLine($"Used Buffers Bytes: {usedBuffersBytesRecorder.LastValue:N0}");
		}
		if (shadowCastersRecorder.Valid)
		{
			stringBuilder.AppendLine($"Shadow Casters Count: {shadowCastersRecorder.LastValue:N0}");
		}
		stringBuilder.AppendLine($"BRG Obj数量:{Singleton<BrgManager>.Get().GetActiveObjCount()}");
		stringBuilder.AppendLine($"BRG可见Inst量:{Singleton<BrgManager>.Get().GetVisibleInstanceCount()}");
		stringBuilder.AppendLine($"BRG Aoi数量:{Singleton<BrgManager>.Get().GetAoiObjCount()}");
		stringBuilder.AppendLine($"BRG Aoi可见Inst量:{Singleton<BrgManager>.Get().GetVisibleAoiCount()}");
		PlantPerfSnapshot snapshot = PlantPerfMonitor.GetSnapshot();
		if (snapshot.monitorEnabled)
		{
			stringBuilder.AppendLine("Plant监控: 开");
			stringBuilder.AppendLine($"Plant Group数: {snapshot.groupCount:N0}");
			stringBuilder.AppendLine($"Plant 总实例: {snapshot.totalInput:N0}");
			stringBuilder.AppendLine($"Plant 可见实例: {snapshot.totalVisible:N0}");
			stringBuilder.AppendLine($"Plant 总面数: {snapshot.totalFaces:N0}");
			stringBuilder.AppendLine($"Plant Cell数: {snapshot.totalCells:N0}");
		}
		else
		{
			stringBuilder.AppendLine("Plant监控: 关");
		}
		if (playerLoopRecorder.Valid)
		{
			stringBuilder.AppendLine($"30帧内平均: {GetRecorderFrameAverage(playerLoopRecorder) * 1E-06:N2} ms");
		}
		if (renderPipelineRecorder.Valid)
		{
			stringBuilder.AppendLine($"管线30帧内平均: {GetRecorderFrameAverage(renderPipelineRecorder) * 1E-06:N2} ms");
			if (isRecordQAData)
			{
				float num2 = (float)((double)renderPipelineRecorder.LastValue * 1E-06);
				minRenderLoopTime = Mathf.Min(num2, minRenderLoopTime);
				maxRenderLoopTime = Mathf.Max(num2, maxRenderLoopTime);
				renderLoopTimeList.Add(num2);
				averagetRenderLoopTime = 0f;
				int count = renderLoopTimeList.Count;
				for (int i = 0; i < count; i++)
				{
					averagetRenderLoopTime += renderLoopTimeList.get_Item(i);
				}
				averagetRenderLoopTime /= count;
			}
			if (renderLoopTimeList.Count > 0)
			{
				stringBuilder.AppendLine($"管线最大时长: {maxRenderLoopTime:N2} ms");
				stringBuilder.AppendLine($"管线最小时长: {minRenderLoopTime:N2} ms");
				stringBuilder.AppendLine($"管线平均时长: {averagetRenderLoopTime:N2} ms");
			}
		}
		guiText = stringBuilder.ToString();
	}

	public void OpenPerfPanel(bool openPerfPanel)
	{
		_openPerfPanel = openPerfPanel;
		if (openPerfPanel && !_plantMonAutoInitialized)
		{
			_plantMonAutoInitialized = true;
			PlantDrawer.Configs.EnablePerfMonitor = true;
		}
	}

	private void OnGUI()
	{
		if (!_openPerfPanel && !LoaderConfigs.LodDebugColor)
		{
			return;
		}
		if (labelStyle == null)
		{
			labelStyle = new GUIStyle(GUI.skin.label);
			labelStyle.normal.background = backgroundTexture;
			labelStyle.fontSize = customFontSize;
			labelStyle.normal.textColor = Color.white;
			labelStyle.alignment = TextAnchor.UpperLeft;
			labelStyle.padding = new RectOffset(6, 6, 6, 6);
			labelStyle.richText = true;
		}
		float num = 0f;
		if (_openPerfPanel)
		{
			int num2 = Mathf.Max(100, Screen.height - 180);
			GUI.Label(new Rect(10f, 10f, 100f, 26f), "字体大小");
			if (int.TryParse(GUI.TextField(new Rect(80f, 10f, 60f, 26f), customFontSize.ToString(), 4), out var result))
			{
				customFontSize = Mathf.Clamp(result, 0, 100);
			}
			GUI.Label(new Rect(150f, 10f, 80f, 26f), "面板高度");
			if (int.TryParse(GUI.TextField(new Rect(230f, 10f, 60f, 26f), customGUIHeight.ToString(), 4), out var result2))
			{
				customGUIHeight = Mathf.Clamp(result2, 100, num2);
			}
			guisb.Clear();
			BuildColoredMetric(guisb, setPassCallsRecorder, "SetPass Calls", GetSetPassThreshold());
			if (totalBatchesRecorder.Valid)
			{
				guisb.AppendLine($"Batches: {totalBatchesRecorder.LastValue:N0}");
			}
			BuildColoredMetric(guisb, drawCallsRecorder, "Draw Calls", GetDrawCallsThreshold());
			BuildColoredMetric(guisb, trianglesRecorder, "Triangles", GetTrianglesThreshold());
			if (verticesRecorder.Valid)
			{
				guisb.AppendLine($"Vertices: {verticesRecorder.LastValue:N0}");
			}
			if (usedBuffersCountRecorder.Valid)
			{
				guisb.AppendLine($"Used Buffers Count: {usedBuffersCountRecorder.LastValue:N0}");
			}
			if (usedBuffersBytesRecorder.Valid)
			{
				guisb.AppendLine($"Used Buffers Bytes: {usedBuffersBytesRecorder.LastValue:N0}");
			}
			if (shadowCastersRecorder.Valid)
			{
				guisb.AppendLine($"Shadow Casters Count: {shadowCastersRecorder.LastValue:N0}");
			}
			guisb.AppendLine($"BRG Obj数量:{Singleton<BrgManager>.Get().GetActiveObjCount()}");
			guisb.AppendLine($"BRG可见Inst量:{Singleton<BrgManager>.Get().GetVisibleInstanceCount()}");
			guisb.AppendLine($"BRG Aoi数量:{Singleton<BrgManager>.Get().GetAoiObjCount()}");
			guisb.AppendLine($"BRG Aoi可见Inst量:{Singleton<BrgManager>.Get().GetVisibleAoiCount()}");
			PlantPerfSnapshot snapshot = PlantPerfMonitor.GetSnapshot();
			if (snapshot.monitorEnabled)
			{
				guisb.AppendLine("Plant监控: 开");
				guisb.AppendLine($"Plant Group数: {snapshot.groupCount:N0}");
				guisb.AppendLine($"Plant 总实例: {snapshot.totalInput:N0}");
				guisb.AppendLine($"Plant 可见实例: {snapshot.totalVisible:N0}");
				guisb.AppendLine($"Plant 总面数: {snapshot.totalFaces:N0}");
				guisb.AppendLine($"Plant Cell数: {snapshot.totalCells:N0}");
			}
			else
			{
				guisb.AppendLine("Plant监控: 关");
			}
			if (playerLoopRecorder.Valid)
			{
				guisb.AppendLine($"30帧内平均: {GetRecorderFrameAverage(playerLoopRecorder) * 1E-06:N2} ms");
			}
			if (renderPipelineRecorder.Valid)
			{
				double avg = GetRecorderFrameAverage(renderPipelineRecorder) * 1E-06;
				float pipelineThreshold = GetPipelineThreshold();
				BuildColoredPipelineMetric(guisb, avg, pipelineThreshold);
				if (isRecordQAData)
				{
					float num3 = (float)((double)renderPipelineRecorder.LastValue * 1E-06);
					minRenderLoopTime = Mathf.Min(num3, minRenderLoopTime);
					maxRenderLoopTime = Mathf.Max(num3, maxRenderLoopTime);
					renderLoopTimeList.Add(num3);
					averagetRenderLoopTime = 0f;
					int count = renderLoopTimeList.Count;
					for (int i = 0; i < count; i++)
					{
						averagetRenderLoopTime += renderLoopTimeList.get_Item(i);
					}
					averagetRenderLoopTime /= count;
				}
				if (renderLoopTimeList.Count > 0)
				{
					guisb.AppendLine($"管线最大时长: {maxRenderLoopTime:N2} ms");
					guisb.AppendLine($"管线最小时长: {minRenderLoopTime:N2} ms");
					guisb.AppendLine($"管线平均时长: {averagetRenderLoopTime:N2} ms");
				}
			}
			if (isRecordMemoryData)
			{
				guisb.AppendLine($"allocated: {(float)UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576f:N2} MB");
				guisb.AppendLine($"reserved: {(float)UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / 1048576f:N2} MB");
				guisb.AppendLine($"monoHeap: {(float)UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong() / 1048576f:N2} MB");
				guisb.AppendLine($"monoUsed: {(float)UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() / 1048576f:N2} MB");
			}
			guiText = guisb.ToString();
			int num4 = ((isRecordQAData || renderLoopTimeList.Count > 0) ? (customGUIHeight + 100) : customGUIHeight);
			num4 += (isRecordMemoryData ? 100 : 0);
			num4 = Mathf.Min(num4, num2);
			labelStyle.fontSize = customFontSize;
			float width = 414f;
			float height = labelStyle.CalcHeight(new GUIContent(guiText), width);
			_perfScrollPos = GUI.BeginScrollView(new Rect(10f, 40f, 430f, num4), viewRect: new Rect(0f, 0f, width, height), scrollPosition: _perfScrollPos);
			GUI.Label(new Rect(0f, 0f, width, height), guiText, labelStyle);
			GUI.EndScrollView();
			if (GUI.Button(new Rect(442f, 40f, 26f, 36f), "+", labelStyle))
			{
				customGUIHeight = Mathf.Clamp(customGUIHeight + 60, 100, num2);
			}
			if (GUI.Button(new Rect(442f, 78f, 26f, 36f), "−", labelStyle))
			{
				customGUIHeight = Mathf.Clamp(customGUIHeight - 60, 100, num2);
			}
			float num5 = 50 + num4;
			if (GUI.Button(new Rect(10f, num5, 120f, 36f), isRecordQAData ? "Stop Record" : "Start Record", labelStyle))
			{
				isRecordQAData = !isRecordQAData;
				if (isRecordQAData)
				{
					renderLoopTimeList.Clear();
					minRenderLoopTime = float.MaxValue;
					maxRenderLoopTime = float.MinValue;
				}
			}
			if (GUI.Button(new Rect(140f, num5, 120f, 36f), isRecordMemoryData ? "StopMem" : "StartMem", labelStyle))
			{
				isRecordMemoryData = !isRecordMemoryData;
			}
			if (GUI.Button(new Rect(270f, num5, 120f, 36f), IsAutoTesting ? "Testing..." : "叠加测试", labelStyle) && !IsAutoTesting)
			{
				StartAutoTest();
			}
			if (GUI.Button(new Rect(400f, num5, 150f, 36f), IsAutoTesting ? "Testing..." : "单项测试", labelStyle) && !IsAutoTesting)
			{
				StartAutoTest(2f, 5f, revertEachStep: true);
			}
			if (GUI.Button(new Rect(560f, num5, 120f, 36f), isShowTexInfo ? "HideTexInfo" : "TexInfo", labelStyle))
			{
				isShowTexInfo = !isShowTexInfo;
			}
			if (GUI.Button(new Rect(690f, num5, 140f, 36f), _textureTestActive ? "Stop TexTest" : "Start TexTest", labelStyle))
			{
				if (_textureTestActive)
				{
					StopTextureTestInternal();
				}
				else
				{
					StartTextureTestInternal();
				}
			}
			if (GUI.Button(new Rect(840f, num5, 140f, 36f), PlantDrawer.Configs.EnablePerfMonitor ? "Plant:ON" : "Plant:OFF", labelStyle))
			{
				PlantDrawer.Configs.EnablePerfMonitor = !PlantDrawer.Configs.EnablePerfMonitor;
			}
			int count2;
			lock (wsClients)
			{
				count2 = wsClients.Count;
			}
			string localIPAddress = GetLocalIPAddress();
			string text = (isWsListening ? $"WS: ws://{localIPAddress}:{wsPort} ({count2})" : "WS:OFF");
			GUI.Label(new Rect(990f, num5, 500f, 36f), text, labelStyle);
			if (!string.IsNullOrEmpty(autoTestProgressText))
			{
				GUI.Label(new Rect(10f, num5 + 40f, 500f, 36f), autoTestProgressText, labelStyle);
			}
			if (isShowTexInfo)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("--- Texture Info ---");
				stringBuilder.AppendLine($"allowThreadedCreation: {Texture.allowThreadedTextureCreation}");
				stringBuilder.AppendLine($"currentTexMemory: {(float)Texture.currentTextureMemory / 1048576f:N2} MB");
				stringBuilder.AppendLine($"desiredTexMemory: {(float)Texture.desiredTextureMemory / 1048576f:N2} MB");
				stringBuilder.AppendLine($"nonStreamingCount: {Texture.nonStreamingTextureCount}");
				stringBuilder.AppendLine($"nonStreamingMemory: {(float)Texture.nonStreamingTextureMemory / 1048576f:N2} MB");
				stringBuilder.AppendLine($"streamMipmapUploadCnt: {Texture.streamingMipmapUploadCount}");
				stringBuilder.AppendLine($"streamRendererCnt: {Texture.streamingRendererCount}");
				stringBuilder.AppendLine($"streamTexCount: {Texture.streamingTextureCount}");
				stringBuilder.AppendLine($"streamDiscardUnused: {Texture.streamingTextureDiscardUnusedMips}");
				stringBuilder.AppendLine($"streamForceLoadAll: {Texture.streamingTextureForceLoadAll}");
				stringBuilder.AppendLine($"streamLoadingCount: {Texture.streamingTextureLoadingCount}");
				stringBuilder.AppendLine($"streamPendingCount: {Texture.streamingTexturePendingLoadCount}");
				stringBuilder.AppendLine($"targetTexMemory: {(float)Texture.targetTextureMemory / 1048576f:N2} MB");
				stringBuilder.AppendLine($"totalTexMemory: {(float)Texture.totalTextureMemory / 1048576f:N2} MB");
				GUI.Label(new Rect(470f, 40f, 500f, 520f), stringBuilder.ToString(), labelStyle);
			}
			num = num5 + 80f;
		}
		if (!LoaderConfigs.LodDebugColor)
		{
			return;
		}
		AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get();
		if (assetsLoader != null)
		{
			int num6 = assetsLoader.LoadingCount();
			int num7 = assetsLoader.LoadedCount();
			string text2;
			if (num6 > 0 && num7 < num6)
			{
				float num8 = (float)num7 / (float)num6;
				text2 = $"Loading: {num8:P1} ({num7}/{num6})";
			}
			else
			{
				text2 = "Loading Complete";
			}
			float y = (_openPerfPanel ? num : 10f);
			labelStyle.fontSize = customFontSize;
			GUI.Label(new Rect(10f, y, 450f, 36f), text2, labelStyle);
		}
	}

	private void BuildColoredMetric(StringBuilder sb, ProfilerRecorder recorder, string label, int threshold)
	{
		if (recorder.Valid)
		{
			long lastValue = recorder.LastValue;
			if (lastValue > threshold)
			{
				float num = ((float)lastValue / (float)threshold - 1f) * 100f;
				string text = ((num <= 30f) ? "yellow" : ("#" + ColorUtility.ToHtmlStringRGB(redColor)));
				sb.AppendLine($"<color={text}>{label}: {lastValue:N0} (+{num:F1}%)</color>");
			}
			else
			{
				sb.AppendLine($"<color=#{ColorUtility.ToHtmlStringRGB(greenColor)}>{label}: {lastValue:N0}</color>");
			}
		}
	}

	private void BuildColoredPipelineMetric(StringBuilder sb, double avg, float threshold)
	{
		if (avg > (double)threshold)
		{
			float num = (float)((avg / (double)threshold - 1.0) * 100.0);
			string arg = ((num <= 30f) ? "yellow" : ("#" + ColorUtility.ToHtmlStringRGB(redColor)));
			sb.AppendLine($"<color={arg}>管线30帧内平均: {avg:N2} ms (+{num:F1}%)</color>");
		}
		else
		{
			sb.AppendLine($"<color=#{ColorUtility.ToHtmlStringRGB(greenColor)}>管线30帧内平均: {avg:N2} ms</color>");
		}
	}

	private int GetSetPassThreshold()
	{
		int graphicsQualityLevel = DeviceGradingManager.GraphicsQualityLevel;
		if ((uint)(graphicsQualityLevel - 2) <= 1u)
		{
			return 250;
		}
		return 230;
	}

	private int GetDrawCallsThreshold()
	{
		return DeviceGradingManager.GraphicsQualityLevel switch
		{
			2 => 1100, 
			3 => 1200, 
			_ => 1000, 
		};
	}

	private int GetTrianglesThreshold()
	{
		return DeviceGradingManager.GraphicsQualityLevel switch
		{
			2 => 1000000, 
			3 => 1200000, 
			_ => 900000, 
		};
	}

	private float GetPipelineThreshold()
	{
		if (DeviceGradingManager.GraphicsQualityLevel == 2)
		{
			return 14f;
		}
		return 15f;
	}

	private static string GetLocalIPAddress()
	{
		try
		{
			using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			socket.Connect("8.8.8.8", 80);
			return ((IPEndPoint)socket.LocalEndPoint).Address.ToString();
		}
		catch
		{
			return "127.0.0.1";
		}
	}

	private void StartWsServer()
	{
		if (!isWsListening)
		{
			isWsListening = true;
			listenerThread = new Thread(WsListenLoop)
			{
				IsBackground = true
			};
			listenerThread.Start();
		}
	}

	private void StopWsServer()
	{
		isWsListening = false;
		lock (wsClients)
		{
			foreach (WsClient wsClient in wsClients)
			{
				try
				{
					wsClient.Stream?.Close();
					wsClient.TcpClient?.Close();
				}
				catch
				{
				}
			}
			wsClients.Clear();
		}
		try
		{
			tcpListener?.Stop();
		}
		catch
		{
		}
		listenerThread?.Join(1000);
	}

	private void WsListenLoop()
	{
		try
		{
			tcpListener = new TcpListener(IPAddress.Any, wsPort);
			tcpListener.Start();
			while (isWsListening)
			{
				if (tcpListener.Pending())
				{
					TcpClient tcp = tcpListener.AcceptTcpClient();
					Thread thread = new Thread(() =>
					{
						WsHandleClient(tcp);
					});
					thread.IsBackground = true;
					thread.Start();
				}
				Thread.Sleep(100);
			}
		}
		catch (Exception ex)
		{
			if (isWsListening)
			{
				Debug.LogError("[BrgAutoProfiler WS] Server error: " + ex.Message);
			}
		}
	}

	private void WsHandleClient(TcpClient tcp)
	{
		WsClient wsClient = new WsClient
		{
			TcpClient = tcp,
			Stream = tcp.GetStream()
		};
		try
		{
			if (!WsPerformHandshake(wsClient))
			{
				return;
			}
			lock (wsClients)
			{
				wsClients.Add(wsClient);
			}
			while (tcp.Connected && isWsListening)
			{
				if (!wsClient.Stream.DataAvailable)
				{
					Thread.Sleep(50);
					continue;
				}
				if (!WsReadFrame(wsClient, out var opcode, out var payload))
				{
					break;
				}
				switch (opcode)
				{
				case 1:
					if (payload != null)
					{
						HandleClientCommand(Encoding.UTF8.GetString(payload));
					}
					break;
				case 8:
					return;
				}
			}
		}
		catch
		{
		}
		finally
		{
			lock (wsClients)
			{
				wsClients.Remove(wsClient);
				if (wsClients.Count == 0 && _textureTestActive)
				{
					_texStopRequested = true;
				}
			}
			try
			{
				wsClient.Stream?.Close();
				tcp?.Close();
			}
			catch
			{
			}
		}
	}

	private void HandleClientCommand(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			if (text.IndexOf("tex_start", StringComparison.Ordinal) >= 0)
			{
				_texStartRequested = true;
			}
			else if (text.IndexOf("tex_stop", StringComparison.Ordinal) >= 0)
			{
				_texStopRequested = true;
			}
		}
	}

	private static bool WsReadFrame(WsClient client, out byte opcode, out byte[] payload)
	{
		opcode = 0;
		payload = null;
		NetworkStream stream = client.Stream;
		byte[] array = new byte[2];
		if (!ReadExact(stream, array, 0, 2))
		{
			return false;
		}
		opcode = (byte)(array[0] & 0xF);
		bool flag = (array[1] & 0x80) != 0;
		long num = array[1] & 0x7F;
		switch (num)
		{
		case 126L:
		{
			byte[] array3 = new byte[2];
			if (!ReadExact(stream, array3, 0, 2))
			{
				return false;
			}
			num = (array3[0] << 8) | array3[1];
			break;
		}
		case 127L:
		{
			byte[] array2 = new byte[8];
			if (!ReadExact(stream, array2, 0, 8))
			{
				return false;
			}
			num = 0L;
			for (int i = 0; i < 8; i++)
			{
				num = (num << 8) | array2[i];
			}
			break;
		}
		}
		byte[] array4 = null;
		if (flag)
		{
			array4 = new byte[4];
			if (!ReadExact(stream, array4, 0, 4))
			{
				return false;
			}
		}
		if (num < 0 || num > 1048576)
		{
			return false;
		}
		payload = new byte[num];
		if (!ReadExact(stream, payload, 0, (int)num))
		{
			return false;
		}
		if (flag)
		{
			for (int j = 0; j < num; j++)
			{
				payload[j] ^= array4[j & 3];
			}
		}
		return true;
	}

	private static bool ReadExact(NetworkStream s, byte[] buf, int off, int count)
	{
		while (count > 0)
		{
			int num;
			try
			{
				num = s.Read(buf, off, count);
			}
			catch
			{
				return false;
			}
			if (num <= 0)
			{
				return false;
			}
			off += num;
			count -= num;
		}
		return true;
	}

	private bool WsPerformHandshake(WsClient client)
	{
		try
		{
			byte[] array = new byte[2048];
			int count = client.Stream.Read(array, 0, array.Length);
			string text = Encoding.UTF8.GetString(array, 0, count);
			if (!text.Contains("Upgrade: websocket"))
			{
				return false;
			}
			string s = Regex.Match(text, "Sec-WebSocket-Key: (.*)").Groups.get_Item(1).Value.Trim() + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
			byte[] inArray = SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(s));
			string s2 = "HTTP/1.1 101 Switching Protocols\r\nConnection: Upgrade\r\nUpgrade: websocket\r\nSec-WebSocket-Accept: " + Convert.ToBase64String(inArray) + "\r\n\r\n";
			byte[] bytes = Encoding.UTF8.GetBytes(s2);
			client.Stream.Write(bytes, 0, bytes.Length);
			client.Stream.Flush();
			client.IsHandshakeComplete = true;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void WsSendText(string data)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		int num = 2;
		if (bytes.Length > 65535)
		{
			num += 8;
		}
		else if (bytes.Length > 125)
		{
			num += 2;
		}
		int num2 = num + bytes.Length;
		byte[] array = ArrayPool<byte>.Shared.Rent(num2);
		try
		{
			array[0] = 129;
			if (bytes.Length <= 125)
			{
				array[1] = (byte)bytes.Length;
			}
			else if (bytes.Length <= 65535)
			{
				array[1] = 126;
				array[2] = (byte)(bytes.Length >> 8);
				array[3] = (byte)(bytes.Length & 0xFF);
			}
			else
			{
				array[1] = 127;
				for (int i = 0; i < 8; i++)
				{
					array[2 + i] = (byte)((ulong)bytes.Length >> 8 * (7 - i));
				}
			}
			Buffer.BlockCopy(bytes, 0, array, num, bytes.Length);
			lock (wsClients)
			{
				for (int num3 = wsClients.Count - 1; num3 >= 0; num3--)
				{
					WsClient wsClient = wsClients.get_Item(num3);
					try
					{
						if (wsClient.TcpClient.Connected && wsClient.IsHandshakeComplete)
						{
							wsClient.Stream.Write(array, 0, num2);
							wsClient.Stream.Flush();
						}
						else
						{
							wsClients.RemoveAt(num3);
						}
					}
					catch
					{
						wsClients.RemoveAt(num3);
					}
				}
			}
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private static string EscapeJson(string s)
	{
		return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private void FillTextureFrame(byte[] buf, int frameIndex)
	{
		int num = 2 + frameIndex * 165;
		byte b = 0;
		if (Texture.allowThreadedTextureCreation)
		{
			b |= 1;
		}
		if (Texture.streamingTextureDiscardUnusedMips)
		{
			b |= 2;
		}
		if (Texture.streamingTextureForceLoadAll)
		{
			b |= 4;
		}
		buf[num] = b;
		WriteInt64LE(buf, num + 1, (long)Texture.currentTextureMemory);
		WriteInt64LE(buf, num + 9, (long)Texture.desiredTextureMemory);
		WriteInt64LE(buf, num + 17, (long)Texture.nonStreamingTextureMemory);
		WriteInt64LE(buf, num + 25, (long)Texture.targetTextureMemory);
		WriteInt64LE(buf, num + 33, (long)Texture.totalTextureMemory);
		WriteInt32LE(buf, num + 41, (int)Texture.nonStreamingTextureCount);
		WriteInt32LE(buf, num + 45, (int)Texture.streamingMipmapUploadCount);
		WriteInt32LE(buf, num + 49, (int)Texture.streamingRendererCount);
		WriteInt32LE(buf, num + 53, (int)Texture.streamingTextureCount);
		WriteInt32LE(buf, num + 57, (int)Texture.streamingTextureLoadingCount);
		WriteInt32LE(buf, num + 61, (int)Texture.streamingTexturePendingLoadCount);
		WriteInt32LE(buf, num + 65, Time.frameCount);
		ProfilerRecorder[] scriptRecorders = _scriptRecorders;
		if (scriptRecorders != null)
		{
			int num2 = scriptRecorders.Length;
			for (int i = 0; i < num2; i++)
			{
				long value = (scriptRecorders[i].Valid ? scriptRecorders[i].LastValue : 0);
				WriteInt64LE(buf, num + 69 + i * 8, value);
			}
		}
		else
		{
			int num3 = s_ScriptMarkerNames.Length;
			for (int j = 0; j < num3; j++)
			{
				WriteInt64LE(buf, num + 69 + j * 8, 0L);
			}
		}
	}

	private void StartTextureTestInternal()
	{
		StartScriptRecorders();
		_textureFrameIndex = 0;
		_textureTestActive = true;
	}

	private void StopTextureTestInternal()
	{
		_textureTestActive = false;
		_textureFrameIndex = 0;
		StopScriptRecorders();
	}

	private void StartScriptRecorders()
	{
		if (_scriptRecorders == null)
		{
			int num = s_ScriptMarkerNames.Length;
			_scriptRecorders = new ProfilerRecorder[num];
			for (int i = 0; i < num; i++)
			{
				_scriptRecorders[i] = ProfilerRecorder.StartNew(s_ScriptMarkerCategories[i], s_ScriptMarkerNames[i]);
			}
		}
	}

	private void StopScriptRecorders()
	{
		if (_scriptRecorders == null)
		{
			return;
		}
		for (int i = 0; i < _scriptRecorders.Length; i++)
		{
			if (_scriptRecorders[i].Valid)
			{
				_scriptRecorders[i].Dispose();
			}
		}
		_scriptRecorders = null;
	}

	private static void WriteInt32LE(byte[] buf, int offset, int value)
	{
		buf[offset] = (byte)(value & 0xFF);
		buf[offset + 1] = (byte)((value >> 8) & 0xFF);
		buf[offset + 2] = (byte)((value >> 16) & 0xFF);
		buf[offset + 3] = (byte)((value >> 24) & 0xFF);
	}

	private static void WriteInt64LE(byte[] buf, int offset, long value)
	{
		buf[offset] = (byte)(value & 0xFF);
		buf[offset + 1] = (byte)((value >> 8) & 0xFF);
		buf[offset + 2] = (byte)((value >> 16) & 0xFF);
		buf[offset + 3] = (byte)((value >> 24) & 0xFF);
		buf[offset + 4] = (byte)((value >> 32) & 0xFF);
		buf[offset + 5] = (byte)((value >> 40) & 0xFF);
		buf[offset + 6] = (byte)((value >> 48) & 0xFF);
		buf[offset + 7] = (byte)((value >> 56) & 0xFF);
	}

	private void WsSendBinary(byte[] payload, int length)
	{
		int num = 2;
		if (length > 65535)
		{
			num += 8;
		}
		else if (length > 125)
		{
			num += 2;
		}
		int num2 = num + length;
		byte[] array = ArrayPool<byte>.Shared.Rent(num2);
		try
		{
			array[0] = 130;
			if (length <= 125)
			{
				array[1] = (byte)length;
			}
			else if (length <= 65535)
			{
				array[1] = 126;
				array[2] = (byte)(length >> 8);
				array[3] = (byte)(length & 0xFF);
			}
			else
			{
				array[1] = 127;
				for (int i = 0; i < 8; i++)
				{
					array[2 + i] = (byte)((ulong)length >> 8 * (7 - i));
				}
			}
			Buffer.BlockCopy(payload, 0, array, num, length);
			lock (wsClients)
			{
				for (int num3 = wsClients.Count - 1; num3 >= 0; num3--)
				{
					WsClient wsClient = wsClients.get_Item(num3);
					try
					{
						if (wsClient.TcpClient.Connected && wsClient.IsHandshakeComplete)
						{
							wsClient.Stream.Write(array, 0, num2);
							wsClient.Stream.Flush();
						}
						else
						{
							wsClients.RemoveAt(num3);
						}
					}
					catch
					{
						wsClients.RemoveAt(num3);
					}
				}
				if (wsClients.Count == 0 && _textureTestActive)
				{
					StopTextureTestInternal();
				}
			}
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}
}
