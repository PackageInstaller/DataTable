using System.Collections.Generic;
using Lens.Framework.Core;
using VirtualTexture;

namespace UnityEngine.Rendering.Azur.GPUDrivenTerrain;

public class GPUDrivenTerrainManager : GPUTerrainManagerBase
{
	public bool EnableIDMap = true;

	private bool inited;

	private string sceneName;

	private string platform;

	public static string Mobile = "Mobile";

	private GPUComputeMode computeMode;

	private GPUTerrainLoadNew terrainLoad;

	private GPUTerrainConfigNew terrainConfig;

	private GPUDrivenTerrainBase terrain;

	private GPUDrivenTerrainAsset terrainAsset;

	private VTTerrainHelper vtHelper;

	private VTFeedbackHelper feedbackHelper;

	public GPUDrivenTerrainAsset TerrainAsset => terrainAsset;

	public GPUComputeMode ComputeMode => computeMode;

	public List<TerrainSector> RenderSectors => terrain.renderSectors;

	public string Platform => platform;

	public override bool Inited()
	{
		return inited;
	}

	public override void Initialize(string inSceneName, string inPlatform)
	{
		if (inited)
		{
			Clear();
		}
		sceneName = inSceneName;
		platform = inPlatform;
		terrainLoad = new GPUTerrainLoadNew(this, inPlatform);
		terrainConfig = terrainLoad.LoadGPUTerrainConfigNew(sceneName, platform, isGPUNodeGen: true);
		if (!(terrainConfig == null) && terrainConfig.isValid)
		{
			terrainConfig.Initialize();
			terrainLoad.InitLoad(inPlatform);
			terrainAsset = new GPUDrivenTerrainAsset();
			terrainAsset.Setup(terrainConfig, EnableIDMap, inPlatform);
			terrainAsset.ConfigMaterial(Mobile == platform, terrainLoad.albedoLayer, terrainLoad.normalLayer, terrainLoad.maskLayer, terrainLoad.splatID0, terrainLoad.splatID1, terrainLoad.heightMapFallback, terrainLoad.splatWeightMap0Fallback, EnableIDMap);
			terrainAsset.ConfigFallbackMaterial(terrainLoad.splatID0, terrainLoad.splatID1, terrainLoad.albedoLayer, terrainLoad.heightMapFallback, terrainLoad.splatWeightMap0Fallback, terrainLoad.splatWeightMap1Fallback);
			terrainAsset.globalTintFallback = terrainLoad.globalTintFallback;
			if (terrainAsset.globalTintFallback != null)
			{
				terrainAsset.terrainfallbackMatrial.EnableKeyword("_GLOBAL_TINT_FALLBACK");
			}
			else
			{
				terrainAsset.terrainfallbackMatrial.DisableKeyword("_GLOBAL_TINT_FALLBACK");
			}
			computeMode = GPUComputeMode.GPU;
			CreateTerrain(terrainAsset);
			terrain.InitCSKernels();
			CreateVT();
			inited = true;
		}
	}

	public override void PrepareNodeData(Camera camera)
	{
		if (NeedUpdate)
		{
			PrepareSectorData(camera);
		}
	}

	private void CreateTerrain(GPUDrivenTerrainAsset asset)
	{
		terrain = new GPUDrivenTerrain(asset, computeMode);
		terrain.EnsureTerrainMaterial();
	}

	private void CreateVT(bool force = false)
	{
		force = force || VTTerrainGlobalConfigs.UseVT;
		VTTerrainConfigOverride vTTerrainConfigOverride = terrainLoad.LoadTerrainVTConfigOverride(sceneName, platform, force);
		if (!force && null == vTTerrainConfigOverride)
		{
			return;
		}
		VTTerrainConfigs vTTerrainConfigs = terrainLoad.LoadTerrainVTConfig(sceneName, platform);
		if (!(null == vTTerrainConfigs))
		{
			if (null != vTTerrainConfigOverride)
			{
				vTTerrainConfigs = VTTerrainConfigs.MergeOverride(vTTerrainConfigs, vTTerrainConfigOverride);
			}
			VTTerrainHelper.SyncConfigs(vTTerrainConfigs, terrainConfig);
			vtHelper = new VTTerrainHelper(vTTerrainConfigs);
			vtHelper.SetMaterial(terrainAsset.terrainMaterial, terrainAsset.terrainfallbackMatrial);
			terrainAsset.terrainMaterial.EnableKeyword("_VT");
			if (!VTTerrainGlobalConfigs.UseClipmap)
			{
				feedbackHelper = new VTFeedbackHelper(vTTerrainConfigs.VT, vTTerrainConfigs.Feedback);
				feedbackHelper.RegistFeedbackObj(vtHelper.GetVTObject());
				feedbackHelper.SetWorldBounds(vTTerrainConfigs.WorldBounds, vTTerrainConfigs.PageNumPerSector, vTTerrainConfigs.SectorSize);
			}
			if (RenderSectors != null && RenderSectors.Count > 0)
			{
				vtHelper.RefreshSectors(RenderSectors);
			}
		}
	}

	private void UpdateTerrainTriggers()
	{
	}

	public void PrepareSectorData(Camera camera)
	{
		_ = UniversalRenderPipeline.asset.sceneRendererData;
		terrainLoad.RefreshLoadedDataState();
		if (terrain == null || !(camera != null))
		{
			return;
		}
		if (terrain.GenerateSector(camera))
		{
			terrainLoad.RequestTerrainTextureRes(RenderSectors);
		}
		terrain.GenerateNode();
		if (vtHelper != null)
		{
			if (!TerrainSector.NeedUpdateNode && terrainLoad.CheckGpuTerrainLoadFinished())
			{
				vtHelper.RefreshSectors(RenderSectors);
			}
			vtHelper.Update(camera.transform.position, VTGlobalConfigs.ExecuteImmediately);
		}
	}

	public void ApplySettings(GPUDrivenTerrainRenderParams inRenderParams)
	{
		if (inited && terrain != null)
		{
			terrain.ApplySettings(inRenderParams);
		}
	}

	public override void BuildPatch(Camera camera, ScriptableRenderContext context, CommandBuffer cmd)
	{
		if (inited && terrain != null && !(camera == null) && GPUTerrainManagerBase.TerrainVisible)
		{
			TerrainSector.NeedUpdateNode = terrainLoad.CheckGpuTerrainLoadFinished();
			terrain.ApplyNodeData();
			terrainAsset.terrainMaterial.EnableKeyword("_GPU_TERRAIN");
			terrainAsset.terrainfallbackMatrial.renderQueue = terrainAsset.terrainMaterial.renderQueue + 1;
			terrainAsset.terrainfallbackMatrial.EnableKeyword("_GPU_TERRAIN_FALLBACK");
			cmd.SetGlobalTexture(ShaderConstants.SplatIDMap0, terrainLoad.splatID0);
			terrain.BuildPatch(camera, context, cmd);
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
		}
	}

	public override void CopyIndirectBuffer(ScriptableRenderContext context, CommandBuffer cmd)
	{
		if (inited && terrain != null && GPUTerrainManagerBase.TerrainVisible)
		{
			terrain.CopyIndirectBuffer(context, cmd);
		}
	}

	public override void RenderPrePass(Camera camera, ScriptableRenderContext context, CommandBuffer cmd)
	{
		if (inited && terrain != null && !(camera == null) && GPUTerrainManagerBase.TerrainVisible)
		{
			if (feedbackHelper != null)
			{
				feedbackHelper.SetUpVTParam(context, cmd);
			}
			terrain.RenderPrePass(camera, context, cmd);
		}
	}

	public override void SetupVTDownSampleTex(RenderTextureDescriptor cameraTextureDescriptor)
	{
		if (feedbackHelper != null)
		{
			feedbackHelper.SetupRT(cameraTextureDescriptor);
		}
	}

	public override void RenderVTDownSample(ScriptableRenderContext context, CommandBuffer cmd, RenderTargetIdentifier feedbackIdentifier)
	{
		if (feedbackHelper != null)
		{
			feedbackHelper.DownSampleRT(context, cmd, feedbackIdentifier);
		}
	}

	public override void Render(Camera camera, ScriptableRenderContext context, CommandBuffer cmd)
	{
		if (inited && terrain != null && !(camera == null) && GPUTerrainManagerBase.TerrainVisible)
		{
			terrain.Render(camera, context, cmd);
		}
	}

	public override bool IsVTEnabled()
	{
		if (TerrainTexPassSettings.IsRenderingMain && VTTerrainGlobalConfigs.UseFeedback)
		{
			return feedbackHelper != null;
		}
		return false;
	}

	public override bool IsLoadingComplete()
	{
		return terrainLoad.CheckGpuTerrainLoadFinished();
	}

	private void DisposeVT()
	{
		if (vtHelper != null)
		{
			vtHelper.Dispose();
			vtHelper = null;
			if (terrainAsset != null && null != terrainAsset.terrainMaterial)
			{
				terrainAsset.terrainMaterial.DisableKeyword("_VT");
			}
		}
		if (feedbackHelper != null)
		{
			feedbackHelper.Dispose();
			feedbackHelper = null;
		}
	}

	public override void Clear()
	{
		if (inited)
		{
			base.Clear();
			terrainConfig = null;
			terrain?.Dispose();
			terrainAsset?.Dispose();
			terrainLoad?.Clear();
			TerrainSector.CameraCoord = TerrainSector.DefaultValue;
			DisposeVT();
			terrain = null;
			inited = false;
		}
	}
}
