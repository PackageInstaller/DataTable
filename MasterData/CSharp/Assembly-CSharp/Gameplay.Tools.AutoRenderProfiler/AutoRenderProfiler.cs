using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Azur.Gameplay.Core.Asset;
using AzurEngine.Events;
using AzurEngine.States;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.BrgData;
using AzurEngine.Streaming.BRG.FillAll;
using UnityEngine;

namespace Gameplay.Tools.AutoRenderProfiler;

public class AutoRenderProfiler : MonoBehaviour
{
	private int frameCount = 30;

	private int waitSeconds = 2;

	private RenderProfiler renderProfiler;

	private Coroutine samplingCoroutine;

	private Dictionary<string, ProfilerData> profilerDatas;

	private GUIStyle labelStyle;

	private Texture2D backgroundTexture;

	public bool openRenderProfiler;

	private int customFontSize = 30;

	private int customGUIRectHeight = 100;

	private int customGUIHeight = 300;

	private string guiText;

	private StringBuilder guisb;

	private int dataCount;

	private string profilerString = "";

	private void Start()
	{
		backgroundTexture = AssetManager.Instance.NewTexture2D("BrgAutoProfiler", 1, 1);
		backgroundTexture.name = "BrgAutoProfiler_cs";
		Color color = new Color(0.3f, 0.3f, 0.3f, 0.6f);
		backgroundTexture.SetPixel(0, 0, color);
		backgroundTexture.Apply();
		guisb = new StringBuilder();
		dataCount = 0;
		renderProfiler = new RenderProfiler(frameCount);
		profilerDatas = new Dictionary<string, ProfilerData>();
	}

	public void StartSampling(string filePath)
	{
		samplingCoroutine = StartCoroutine(UpdateSampling(filePath));
	}

	public void StopSampling()
	{
		if (samplingCoroutine != null)
		{
			StopCoroutine(samplingCoroutine);
			samplingCoroutine = null;
		}
	}

	private IEnumerator UpdateSampling(string filePath)
	{
		renderProfiler.Reset();
		renderProfiler.StartProfiling();
		yield return StartCoroutine(HlodEnable(isEnable: false));
		renderProfiler.Reset();
		renderProfiler.StartProfiling();
		yield return new WaitForSeconds(waitSeconds);
		profilerDatas.Add("Hlod", renderProfiler.GetProfilerDataAverage());
		List<SceneLevels.LevelBaseInfo> levelData = BrgDataMgr.Get().sceneLevels.levelBaseInfos;
		for (int i = 0; i < levelData.Count; i++)
		{
			yield return StartCoroutine(BRGLevelEnable(i, isEnable: false));
			renderProfiler.Reset();
			renderProfiler.StartProfiling();
			yield return new WaitForSeconds(waitSeconds);
			profilerDatas.Add(levelData.get_Item(i).levelName, renderProfiler.GetProfilerDataAverage());
			yield return StartCoroutine(BRGLevelEnable(i, isEnable: true));
		}
		renderProfiler.StopProfiling();
		renderProfiler.Reset();
		yield return StartCoroutine(HlodEnable(isEnable: true));
		ProcessData();
		WriteToCsv(filePath);
		profilerDatas.Clear();
	}

	private void ProcessData()
	{
		ProfilerData profilerData = profilerDatas.get_Item("Hlod");
		foreach (string item in new List<string>(profilerDatas.Keys))
		{
			if (!(item == "Hlod"))
			{
				ProfilerData value = new ProfilerData
				{
					setPassCalls = profilerData.setPassCalls - profilerDatas.get_Item(item).setPassCalls,
					totalBatches = profilerData.totalBatches - profilerDatas.get_Item(item).totalBatches,
					drawCalls = profilerData.drawCalls - profilerDatas.get_Item(item).drawCalls,
					triangles = profilerData.triangles - profilerDatas.get_Item(item).triangles,
					vertices = profilerData.vertices - profilerDatas.get_Item(item).vertices,
					playerLoopTime = profilerData.playerLoopTime - profilerDatas.get_Item(item).playerLoopTime,
					renderPipelineTime = profilerData.renderPipelineTime - profilerDatas.get_Item(item).renderPipelineTime
				};
				profilerDatas.set_Item(item, value);
			}
		}
	}

	private void WriteToCsv(string filePath)
	{
		try
		{
			using FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
			if (fileStream == null || !fileStream.CanWrite)
			{
				Debug.LogError("无法写入文件流，请确保 FileStream 已正确初始化。");
				return;
			}
			if (profilerDatas.Count > 0)
			{
				using StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8, 8192, leaveOpen: true);
				streamWriter.WriteLine("状态,SetPassCalls,totalBatches,DrawCalls,Triangles,Vertices,playerLoopTime,renderPipelineTime");
				foreach (KeyValuePair<string, ProfilerData> profilerData in profilerDatas)
				{
					streamWriter.WriteLine(profilerData.Key + "," + $"{profilerData.Value.setPassCalls},{profilerData.Value.totalBatches},{profilerData.Value.drawCalls},{profilerData.Value.triangles},{profilerData.Value.vertices}," + $"{profilerData.Value.playerLoopTime},{profilerData.Value.renderPipelineTime}");
				}
			}
			fileStream.Close();
			dataCount++;
			profilerString = "自动抓取数据完毕，文件输出路径: " + filePath;
		}
		catch (Exception ex)
		{
			profilerString = "写入CSV失败: " + ex.Message;
		}
	}

	public void OnDestroy()
	{
		renderProfiler.OnDestroy();
		profilerDatas = null;
		StopSampling();
		AssetManager.Instance.DestroyNewAsset(backgroundTexture);
	}

	private IEnumerator HlodEnable(bool isEnable)
	{
		if (isEnable)
		{
			EngineFeatureManager.EnableFeature(EngineFeature.Hlod);
		}
		else
		{
			EngineFeatureManager.DisableFeature(EngineFeature.Hlod);
		}
		Singleton<BrgManager>.Get().ForceRefreshStreamingState();
		yield return new WaitForSeconds(1f);
	}

	private IEnumerator BRGLevelEnable(int i, bool isEnable)
	{
		EngineEventManager.Trigger(new EngineEvents.EnableLevel
		{
			levelIndex = i,
			enable = isEnable
		});
		yield return new WaitUntil(() => Singleton<AssetsLoader>.Get().LoadingCount() == Singleton<AssetsLoader>.Get().LoadedCount());
	}

	private void OnGUI()
	{
		if (!openRenderProfiler)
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
		}
		guisb.Clear();
		guisb.AppendLine("当前性能数据储存数量:" + dataCount);
		guisb.AppendLine(profilerString);
		guiText = guisb.ToString();
		GUI.Label(new Rect(10f, 10f, 100f, 26f), "字体大小");
		string text = customFontSize.ToString();
		text = GUI.TextField(new Rect(80f, 10f, 60f, 26f), text, 4);
		if (int.TryParse(text, out var result))
		{
			customFontSize = Mathf.Clamp(result, 0, 100);
		}
		GUI.Label(new Rect(150f, 10f, 80f, 26f), "面板高度");
		string text2 = customGUIHeight.ToString();
		text2 = GUI.TextField(new Rect(230f, 10f, 60f, 26f), text2, 4);
		if (int.TryParse(text2, out var result2))
		{
			customGUIHeight = Mathf.Clamp(result2, 0, 1000);
		}
		labelStyle.fontSize = customFontSize;
		GUI.Label(new Rect(10f, customGUIRectHeight, 450f, customGUIHeight), guiText, labelStyle);
		if (GUI.Button(new Rect(10f, customGUIRectHeight + 10 + customGUIHeight, 120f, 50f), "Record", labelStyle))
		{
			profilerString = "抓取数据中…………";
			string text3 = Application.persistentDataPath + "/RenderProfilerData";
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			string path = $"AutoRenderProfiler_{DateTime.Now:yyyy-MM-dd-HH-mm-ss}.csv";
			string filePath = Path.Combine(text3, path);
			StartSampling(filePath);
		}
	}
}
