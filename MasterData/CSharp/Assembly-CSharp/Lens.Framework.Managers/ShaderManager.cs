using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Tools.RuntimeDebug;
using UnityEngine;
using YooAsset;

namespace Lens.Framework.Managers;

public class ShaderManager : Singleton<ShaderManager>
{
	public Action<int, int> OnWarmupProgress;

	public static bool isRunning;

	public static bool warmDone;

	private int warmUpCnt;

	private int warmUpStep = 10;

	private List<string> shaderPath = new List<string>
	{
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Common_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Lit_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_UI_Effect_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Default_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Stone_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Standard_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Mesh_UI_Effect3D_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_TMP_Distance Field_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Terrain_IceLake_Mesh_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Terrain_Default_Mesh_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Standard_Simple Lit_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_VolumeLight_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_StoneVertexBlend_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_River_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Ribbon_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Reduced Lit_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_PlantsWithShadow_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_LitDecal_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_LitAtlas_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Lake_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Ice_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Crystal_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_BakeBillboard_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Trail_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Toon_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SSDecal_ShapeControl_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SSDecal_Particle_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SSDecal_NormalObject_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ScreenFX_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_RadialWhiteBlackBlur_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_RadialBlur_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Particle_Packed_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Particle_Optimaize_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ParallaxOcclusionMapping_Fissure_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Lightning_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Fog_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Weapon_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Standard_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Standard_Transparent_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_NewFace_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_LOD_Standard_Lite_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_LOD_Ramp_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Hair_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Vuplex_Default Web Shader_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_VisualizeDebug_Simple_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Unlit_Texture_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Unlit_ImpostorPreview_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_UI_ColorWheel_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_UI_ColorPickerAlpha_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Spine_Skeleton_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_Spine_Blend Modes_Skeleton PMA Screen_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Spine_Blend Modes_Skeleton PMA Multiply_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Spine_Blend Modes_Skeleton PMA Additive_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Thunder_Cloud_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Thunder_Bolt_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Star_GalaxyAdd_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Star_Galaxy_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Skybox_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_MotionInteractionRenderElement_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Cloud_Wisp_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Cloud_Layer_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Weather_Cloud_Layer2_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_UVCenterScale_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_UI_BrightnessContrastSaturation_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_UI_2DOutline_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_UI_2DOutline_01_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_UI_2DColorMask_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_TopLayer_UI_Blur3DBackGround_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Text_NewOutlineBillboard_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Text_NewOutLine_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Text_DamageTextNoInstancing_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Text_DamageText_Instancing_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_StarRing_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_SSCrosswire_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_SSCrosswire_Loading_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_ScreenSpaceEllipse_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_SampleBlur_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Mesh_FlaotingBar_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Map_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_UI_PolarCoordinatesDissolved_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_UI_MultiDissolveImage_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_UI_ImageDissolve_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_UI_Battle3D_billboard_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_RectGuide_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_Palette_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_NewDefault_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_MiniMapArrowShader_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_liquid2D_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_HP_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_Dialogue_Eyeblink_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_CircleGuide_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Image_BlurImage_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_Desaturate_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_DefaultMask_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_DefaultInstanced_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI_BackGround_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_UI3D_UI_3D_Fronting_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Tools_AtlasShaderNew_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_TMP_Mobile_Distance Field_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Waterlike_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Water_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Water Tank_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Water Surface_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_UnlitBackGround_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Unlit_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Time Board_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Sunya_Lod2_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Sunya_Lod1_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_StoneSnow_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Stone22_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SplineObjectsTrail_Effect_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SplineObjectsToon_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SplineObjects_Effect_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Simulate_Flocks_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SimpleWater_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SimpleVolumetricCloud_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SimpleUnlit_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SimpleDecal_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_ShadowCaster_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_SDFAO_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Rain_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_PrototypePureColor_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_ProBuilder_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Plants_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_New_Sunya_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_LensFlareUnlit_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Ivy_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_ImposterPlantsWithShadowMobile_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_ImposterPlantsWithShadowHigh_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_GrassInst_New_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Grass_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_GlassBottle_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Glass_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Flicker_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Far Cloud_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Far Cloud Simple_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_FakeInterior2D_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_FakeExposure_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_FakeAoDecal_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_DeferredDecal_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_CausticsDecal_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Box Fog No Light_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_BlackHoleCube_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Billboard_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_Billboard Light_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Scene_ Underwater Surface_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_WSTexture_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Water Flow_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Stencil_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SSTexture_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Spline Flow_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SpiritFX_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ShiningCross_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Shine_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ShadowCaster_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SceneScanOutline_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SceneScan_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_SceneExtend_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ScanLine_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_RippleWithRefraction_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Refraction_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_RadialScanBlur_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ParallaxLayer_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_KiboBlack_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Invisible_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ImmuneBuff_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_HitAirWall_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Glass_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Ghost_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_FullScreenDarken_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_FlowmapTemp_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Flowmap_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_FlipBook_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Fissure_UnderGround_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Fissure_GroundMask_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Effect_TrailWater_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Dispersion_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_DepthDiff_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_DepthColor_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_ColorOffset_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_Butterfly2_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_AirWall_Twirl_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_6WayLightmapCloud_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_2LayerFlowSimple_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Effect_2Layerflow_Simple_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Stencil_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_SimpleAlphaTest_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Simple_Instance_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_NewHair_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_LOD_WeaponEffect_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_LOD_HairRamp_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Face_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Eyes_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Eyebrow_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_LRP_Character_Expression_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Live2D Cubism_Unlit_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Live2D Cubism_Mask_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Koenigz_Unlit Occlusion Tag Vertex_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Hidden_TopdownDepth_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Hidden_TextCore_Distance Field SSD_variant.shadervariants",
		"Assets/ResourcesAssets/Shaders/Gen/ast_Hidden_Scene_InvisiableWall_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Hidden_ALINE_Surface_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Hidden_ALINE_Outline_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Hidden_ALINE_Font_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Custom_CharacterFire_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_CGMA_Autogrid_URP_variant.shadervariants", "Assets/ResourcesAssets/Shaders/Gen/ast_Autodesk Interactive_variant.shadervariants"
	};

	public int warmUpTotal;

	public static void Init(Options options = null)
	{
		WarmupAllShadersAsync().AsUniTask().Forget();
	}

	public static async Task WarmupAllShadersAsync()
	{
		AssetInfo[] allShaderInfo = AzurAssets.GetAssetInfos(AzurAssets.DefaultPackageName, YooAssetSettings.AssetTagFlag.Shader);
		int totalCnt = allShaderInfo.Length;
		int curCnt = 0;
		isRunning = true;
		if (totalCnt > 0)
		{
			for (int i = 0; i < totalCnt; i++)
			{
				string assetPath = allShaderInfo[i].AssetPath;
				try
				{
					Stopwatch sw1 = Stopwatch.StartNew();
					AssetOperation mainHdl = AssetManager.Instance.LoadAssetAsync<ShaderVariantCollection>(assetPath, EAssetOperationModule.Effect);
					await mainHdl.Task;
					sw1.Stop();
					if (mainHdl.Success)
					{
						ShaderVariantCollection collection = mainHdl.GetAsset<ShaderVariantCollection>();
						if (collection != null)
						{
							if (!collection.isWarmedUp)
							{
								Stopwatch sw2 = Stopwatch.StartNew();
								int warmedUpCount = 0;
								long num = 0L;
								while (warmedUpCount < collection.variantCount)
								{
									Stopwatch stopwatch = Stopwatch.StartNew();
									collection.WarmUpProgressively(1);
									warmedUpCount++;
									stopwatch.Stop();
									num += stopwatch.ElapsedMilliseconds;
									if (num >= 1)
									{
										await UniTask.Yield();
										num = 0L;
									}
								}
								sw2.Stop();
								if (totalCnt > 0)
								{
									_ = (float)i * 100f / (float)totalCnt;
								}
								goto IL_0275;
							}
							curCnt++;
							continue;
						}
						mainHdl.GetAssetHandleWrapper().Handle.GetAssetInfo();
						goto IL_0275;
					}
					goto IL_02a2;
					IL_0275:
					curCnt++;
					goto IL_02a2;
				}
				catch (Exception)
				{
					goto IL_02a2;
				}
				IL_02a2:
				await UniTask.Yield();
			}
		}
		isRunning = false;
		warmDone = true;
	}

	public void RegisterGM()
	{
		RuntimeDebugActionHelper.RegisterInput("管线调试", "设置预热shader数量", (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				SetWarmUpStep(result);
			}
		});
		RuntimeDebugActionHelper.RegisterButton("管线调试", "预热指定数量Shader", () =>
		{
			WarmupShaders();
		});
	}

	public void SetWarmUpStep(int step)
	{
		warmUpStep = step;
	}

	public void WarmupShaders()
	{
		WarmupShadersAsync().Forget();
	}

	public async UniTask WarmupShadersAsync()
	{
		AssetInfo[] allShaderInfo = AzurAssets.GetAssetInfos(AzurAssets.DefaultPackageName, YooAssetSettings.AssetTagFlag.Shader);
		int total = (warmUpTotal = allShaderInfo.Length);
		int finished = 0;
		Stopwatch totalStopwatch = Stopwatch.StartNew();
		int curMax = warmUpCnt + warmUpStep;
		for (int i = warmUpCnt; i < curMax && i < total; i++)
		{
			string assetPath = allShaderInfo[i].AssetPath;
			try
			{
				Stopwatch sw1 = Stopwatch.StartNew();
				AssetOperation mainHdl = AssetManager.Instance.LoadAssetAsync<ShaderVariantCollection>(assetPath, EAssetOperationModule.Effect);
				await mainHdl.Task;
				sw1.Stop();
				if (mainHdl.Success)
				{
					ShaderVariantCollection asset = mainHdl.GetAsset<ShaderVariantCollection>();
					if (asset != null)
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						asset.WarmUp();
						stopwatch.Stop();
						finished++;
						if (total > 0)
						{
							_ = (float)i * 100f / (float)total;
						}
					}
					else
					{
						mainHdl.GetAssetHandleWrapper().Handle.GetAssetInfo();
					}
				}
				mainHdl.Dispose();
			}
			catch (Exception)
			{
			}
		}
		warmUpCnt += warmUpStep;
		totalStopwatch.Stop();
	}
}
