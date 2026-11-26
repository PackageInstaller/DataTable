using UnityEngine;
using VirtualTexture;
using VirtualTexture.Clipmap;

namespace Lens.Framework.Core;

public class MonoVTTerrainDebug : MonoBehaviour
{
	public VTObject VTObj;

	public VTTerrainHelper Helper;

	[Header("Clipmap Debug")]
	[Tooltip("Clipmap模式下从ClipObject获取的数据引用")]
	public ClipObject ClipmapObj;

	[Tooltip("Clipmap模式的PT纹理（Texture2DArray[]）")]
	public Texture2DArray[] ClipmapPhysicalTextures;

	[Tooltip("Clipmap模式的IT纹理")]
	public RenderTexture ClipmapIndirectionTex;

	[Header("Keep generate")]
	public bool ForceRefreshAllPages;

	[Header("Triggers")]
	public bool Reload;

	public bool Unload;

	public bool UseVT;

	public bool UseClipmap = true;

	public bool ExecuteImmediately;

	[Tooltip("使用新 System 架构（VTIndirectionSystem/VTPhysicalSystem/VTPageCollectorSystem）")]
	public bool UseNewSystemArchitecture;

	[Header("Common")]
	public bool UseFeedback = true;

	[Header("Feedback Test")]
	public VTFeedbackTestParams FeedbackTest = new VTFeedbackTestParams();

	[Header("VT Textures")]
	public Texture[] Textures;

	public RenderTexture IndirectionTex;

	public Texture[] EncodeTextures;

	[Header("Terrain Mat")]
	public Material TerrainMat;

	[Header("Material Debug")]
	public int DebugIndex;

	public int _VTPageIndex;

	public Vector4 _mipPrm = new Vector4(1f, 0f, 0f, 0f);

	public int _ITMip;

	[Header("Tex")]
	public bool RecoverTex;

	public bool SetTex;

	public Texture2D MainTex;

	public Texture2D _PTTest;

	[Header("Output")]
	public int _OutputTerrain;

	public bool LogError = true;

	public bool LogWarning;

	public bool Log;

	public bool OpenDebug = true;

	[Header("生成调试的Gobj")]
	public bool GenObjs;

	public int MinMip = -1;

	[Header("Stats Actions")]
	[Tooltip("刷新统计信息")]
	public bool RefreshStats;

	[Tooltip("打印详细报告到控制台")]
	public bool PrintReport;

	[Tooltip("打印所有Tile详细信息")]
	public bool PrintAllTiles;

	[Header("精度问题调试")]
	[Tooltip("检测精度问题：遍历所有Page，找出高精度Mip已加载但Indirection中为低精度的Page")]
	public bool DetectPrecisionIssue;

	[Tooltip("检测的Mip层级范围（从0到此值，包含）")]
	public int DetectMipRange = 1;

	[Header("坐标查询调试")]
	[Tooltip("查询的世界空间 X 坐标")]
	public float QueryWorldX;

	[Tooltip("查询的世界空间 Z 坐标")]
	public float QueryWorldZ;

	[Tooltip("查询的 Mip 层级")]
	public int QueryMip;

	[Tooltip("勾选后查询指定世界坐标对应的 Page 和 Cell 信息")]
	public bool QueryPageInfo;

	[Header("Clipmap Configs Debug")]
	[Tooltip("勾选后每帧将下方调试值覆盖到运行时 ClipConfigs，修改后立即生效。取消勾选后已覆盖值会残留，可点上方 Reload 重建恢复")]
	public bool OverrideClipConfigs;

	[Tooltip("IT 更新模式：Rebuild=每帧全量重建IT, Incremental=事件驱动增量补丁, Auto=自动选择")]
	public EClipITUpdateMode DebugITUpdateMode = EClipITUpdateMode.Auto;

	[Tooltip("勾选使用全量遍历所有Page(ClipPageValidateJob)，否则仅遍历LoadRange内(ClipPageUpdateJob)")]
	public bool DebugUseFullValidate;

	[Tooltip("每帧最大处理 Page 数量")]
	public int DebugMaxPagePerFrame = 4;

	[Tooltip("Auto 模式：累计 page 更新数达此阈值触发 Rebuild（0=不触发）")]
	public int DebugAutoRebuildAccumulatedThreshold = 50;

	[Tooltip("Auto 模式：单帧 page 更新数达此阈值触发 Rebuild（0=不触发）")]
	public int DebugAutoRebuildFrameThreshold = 20;

	[Header("Clipmap Configs Current (只读)")]
	[Tooltip("当前运行时实际生效的 IT 更新模式")]
	[SerializeField]
	private EClipITUpdateMode _currentITUpdateMode;

	[Tooltip("当前运行时实际生效的 UseFullValidate")]
	[SerializeField]
	private bool _currentUseFullValidate;

	[Tooltip("当前运行时实际生效的 MaxPagePerFrame")]
	[SerializeField]
	private int _currentMaxPagePerFrame;

	[Tooltip("当前运行时实际生效的 AutoRebuildAccumulatedThreshold")]
	[SerializeField]
	private int _currentAutoRebuildAccumulatedThreshold;

	[Tooltip("当前运行时实际生效的 AutoRebuildFrameThreshold")]
	[SerializeField]
	private int _currentAutoRebuildFrameThreshold;

	private void OnEnable()
	{
		VTTerrainGlobalConfigs.UseVT = UseVT;
		VTTerrainGlobalConfigs.UseClipmap = UseClipmap;
		VTTerrainGlobalConfigs.TriggerDebugAction = true;
		VTTerrainGlobalConfigs.DebugAction = OnDebugAction;
	}

	private void OnDisable()
	{
		VTTerrainGlobalConfigs.DebugAction = null;
	}

	private void OnDebugAction(VTTerrainHelper helper)
	{
		Helper = helper;
		if (helper.UseClipmap)
		{
			ClipmapObj = helper.GetClipObject();
			if (ClipmapObj != null && ClipmapObj.Datas != null)
			{
				ClipmapPhysicalTextures = ClipmapObj.Datas.PhysicalTextures;
				ClipmapIndirectionTex = ClipmapObj.Datas.PageDatas.IndirectionTexture;
				if (ClipmapPhysicalTextures != null)
				{
					Textures = new Texture[ClipmapPhysicalTextures.Length];
					for (int i = 0; i < ClipmapPhysicalTextures.Length; i++)
					{
						Textures[i] = ClipmapPhysicalTextures[i];
					}
				}
				IndirectionTex = ClipmapIndirectionTex;
			}
		}
		else
		{
			VTObj = helper.GetVTObject();
			Texture[] textures = VTObj.PhysicalTable.Textures;
			Textures = textures;
			IndirectionTex = VTObj.IndirectionTable.Rt;
		}
		VTTerrainConfigs vTTerrainConfigs = helper.GetVTTerrainConfigs();
		TerrainMat = vTTerrainConfigs.TerrainMat;
		FeedbackTest.WorldBounds = vTTerrainConfigs.WorldBounds;
		FeedbackTest.PageSize = vTTerrainConfigs.SectorSize / vTTerrainConfigs.PageNumPerSector;
		FeedbackTest.IndirectionSize = ((!helper.UseClipmap) ? ((VTObj != null) ? VTObj.IndirectionTable.TexWidth : 0) : ((ClipmapIndirectionTex != null) ? ClipmapIndirectionTex.width : 0));
		if (null != _PTTest && TerrainMat != null)
		{
			TerrainMat.SetTexture("_PTTest", _PTTest);
		}
		Update();
	}

	private void Update()
	{
		VTGlobalConfigs.ExecuteImmediately = ExecuteImmediately;
		VTGlobalConfigs.UseNewSystemArchitecture = UseNewSystemArchitecture;
		VTGlobalConfigs.ForceRefreshAllPages = ForceRefreshAllPages;
		if (Reload)
		{
			Reload = false;
			VTTerrainGlobalConfigs.TriggerReload = true;
		}
		if (Unload)
		{
			Unload = false;
			VTTerrainGlobalConfigs.TriggerUnload = true;
		}
		if (UseVT != VTTerrainGlobalConfigs.UseVT)
		{
			VTTerrainGlobalConfigs.TriggerUseVT = true;
		}
		VTTerrainGlobalConfigs.UseFeedback = UseFeedback;
		VTLogger.NeedLog = Log;
		VTLogger.NeedLogWarning = LogWarning;
		VTLogger.NeedLogError = LogError;
		VTLogger.NeedDebug = OpenDebug;
		UpdateClipConfigsDebug();
		if (null == TerrainMat)
		{
			return;
		}
		TerrainMat.SetInt("_OutputTerrain", _OutputTerrain);
		VTTerrainGlobalConfigs.GlobalDebugIndex = DebugIndex;
		bool flag = Helper != null && Helper.UseClipmap;
		if (!flag)
		{
			TerrainMat.SetInt("_VTPageIndex", _VTPageIndex);
			TerrainMat.SetInt("_ITMip", _ITMip);
			TerrainMat.SetVector("_mipPrm", _mipPrm);
		}
		if (SetTex)
		{
			SetTex = false;
			if (flag)
			{
				TerrainMat.SetTexture("_PTTest", _PTTest);
			}
			else
			{
				TerrainMat.SetTexture("_PTTex0", MainTex);
				TerrainMat.SetTexture("_PTTest", _PTTest);
			}
		}
		if (RecoverTex)
		{
			RecoverTex = false;
			if (!flag && Textures != null && Textures.Length != 0)
			{
				TerrainMat.SetTexture("_PTTex0", Textures[0]);
			}
		}
		if (GenObjs)
		{
			GenObjs = false;
			if (!flag)
			{
				VTPageDebugger.CreatePageObjs(VTObj, MinMip);
			}
		}
		UpdateFeedbackTest();
	}

	private void UpdateFeedbackTest()
	{
		if (VTObj != null)
		{
			if (FeedbackTest.ShowCameraPage)
			{
				CalculateCameraPageIndex();
			}
			if (FeedbackTest.TriggerManual)
			{
				FeedbackTest.TriggerManual = false;
				TriggerManualFeedback();
			}
			if (FeedbackTest.TriggerBatch)
			{
				FeedbackTest.TriggerBatch = false;
				TriggerBatchFeedback();
			}
			if (FeedbackTest.TriggerCameraSurrounding)
			{
				FeedbackTest.TriggerCameraSurrounding = false;
				FeedbackTest.BatchCenterX = FeedbackTest.CameraPageX;
				FeedbackTest.BatchCenterY = FeedbackTest.CameraPageY;
				FeedbackTest.BatchRadius = FeedbackTest.CameraSurroundingRadius;
				FeedbackTest.BatchMip = FeedbackTest.CameraSurroundingMip;
				TriggerBatchFeedback();
			}
			if (FeedbackTest.TriggerNextRecorded)
			{
				FeedbackTest.TriggerNextRecorded = false;
				TriggerNextRecordedFeedback();
			}
			if (FeedbackTest.TriggerAllRecorded)
			{
				FeedbackTest.TriggerAllRecorded = false;
				TriggerAllRecordedFeedback();
			}
			if (FeedbackTest.RecordedData != null)
			{
				FeedbackTest.RemainingCount = FeedbackTest.RecordedData.Count - FeedbackTest.PlaybackIndex;
			}
		}
	}

	private void CalculateCameraPageIndex()
	{
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		Vector3 position = main.transform.position;
		float num = position.x - FeedbackTest.WorldBounds.xMin;
		float num2 = position.z - FeedbackTest.WorldBounds.yMin;
		FeedbackTest.CameraPageX = (int)(num / (float)FeedbackTest.PageSize);
		FeedbackTest.CameraPageY = (int)(num2 / (float)FeedbackTest.PageSize);
		if (FeedbackTest.IndirectionSize > 0)
		{
			FeedbackTest.CameraPageX %= FeedbackTest.IndirectionSize;
			FeedbackTest.CameraPageY %= FeedbackTest.IndirectionSize;
			if (FeedbackTest.CameraPageX < 0)
			{
				FeedbackTest.CameraPageX += FeedbackTest.IndirectionSize;
			}
			if (FeedbackTest.CameraPageY < 0)
			{
				FeedbackTest.CameraPageY += FeedbackTest.IndirectionSize;
			}
		}
	}

	private void TriggerManualFeedback()
	{
		if (VTObj != null && FeedbackTest.LogTrigger)
		{
			_ = VTObj.SelfIndex;
		}
	}

	private void TriggerBatchFeedback()
	{
		if (VTObj != null && FeedbackTest.IndirectionSize > 0)
		{
			_ = FeedbackTest.LogTrigger;
			_ = FeedbackTest.LogTrigger;
		}
	}

	private void TriggerNextRecordedFeedback()
	{
		if (VTObj != null && FeedbackTest.RecordedData != null && FeedbackTest.RecordedData.Count != 0)
		{
			if (FeedbackTest.PlaybackIndex >= FeedbackTest.RecordedData.Count)
			{
				FeedbackTest.PlaybackIndex = 0;
				return;
			}
			FeedbackTest.RecordedData.get_Item(FeedbackTest.PlaybackIndex);
			FeedbackTest.PlaybackIndex++;
			_ = FeedbackTest.LogTrigger;
		}
	}

	private void TriggerAllRecordedFeedback()
	{
		if (VTObj != null && FeedbackTest.RecordedData != null && FeedbackTest.RecordedData.Count != 0)
		{
			if (FeedbackTest.PlaybackIndex >= FeedbackTest.RecordedData.Count)
			{
				FeedbackTest.PlaybackIndex = 0;
				return;
			}
			_ = FeedbackTest.RecordedData.Count;
			_ = FeedbackTest.PlaybackIndex;
			_ = FeedbackTest.LogTrigger;
			FeedbackTest.PlaybackIndex = FeedbackTest.RecordedData.Count;
		}
	}

	private void UpdateClipConfigsDebug()
	{
		if (ClipmapObj != null && ClipmapObj.Configs != null)
		{
			ClipConfigs configs = ClipmapObj.Configs;
			if (OverrideClipConfigs)
			{
				configs.ITUpdateMode = DebugITUpdateMode;
				configs.UseFullValidate = DebugUseFullValidate;
				configs.MaxPagePerFrame = DebugMaxPagePerFrame;
				configs.AutoRebuildAccumulatedThreshold = DebugAutoRebuildAccumulatedThreshold;
				configs.AutoRebuildFrameThreshold = DebugAutoRebuildFrameThreshold;
			}
			_currentITUpdateMode = configs.ITUpdateMode;
			_currentUseFullValidate = configs.UseFullValidate;
			_currentMaxPagePerFrame = configs.MaxPagePerFrame;
			_currentAutoRebuildAccumulatedThreshold = configs.AutoRebuildAccumulatedThreshold;
			_currentAutoRebuildFrameThreshold = configs.AutoRebuildFrameThreshold;
		}
	}
}
