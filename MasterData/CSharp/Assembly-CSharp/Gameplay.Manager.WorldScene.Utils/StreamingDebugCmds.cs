using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using AzurEngine.Events;
using AzurEngine.States;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.BrgData;
using AzurEngine.Streaming.BRG.BrgDebug;
using AzurEngine.Streaming.BRG.FillAll;
using AzurEngine.Streaming.BRG.Tool;
using AzurEngine.Streaming.HLOD.Runtime;
using AzurEngine.Streaming.Utils;
using Cinemachine;
using Gameplay.Tools.AutoRenderProfiler;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.PerfDataSender;
using Lens.Gameplay.Managers.WorldScene.Retile;
using Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Gameplay.Manager.WorldScene.Utils;

public class StreamingDebugCmds
{
	private static BrgDebugAsset _brgDebugAsset;

	private static int _selectedMatIndex;

	public static List<Vector3> simulateMultiPositions = new List<Vector3>
	{
		new Vector3(-112.748f, 205.675f, -857.897f),
		new Vector3(-117.135f, 191.706f, -696.245f)
	};

	public static bool aoi = false;

	private static bool m_fixedCamera = false;

	private const string CBRGDebugMenu = "Debug By Gameobjects";

	private const string CBRGDebugGroup = "Debug";

	private static MonoBrgDebugger debugger = null;

	private static string retileConfigName = "config";

	private static bool autoRetile = false;

	private static CommonRetileConfig globalRetilePrm = new CommonRetileConfig
	{
		Name = "Override",
		LoadRange = -1,
		TileSize = -1
	};

	private static bool _showAssetLoadMemTest;

	private static StreamingAssetLoadMemTestGui _assetLoadMemTestGui;

	public static void RegisterAllStreamingCmds()
	{
		if (Application.isPlaying)
		{
			LoadDebugConfigs();
		}
		RegisterStreamingFlowControlCmds();
		RegisterShaderErrorDetectorCmds();
		if (Application.isPlaying)
		{
			RegisterLoadingRangeCtrlCmds();
			RegisterGlobalBrgRetileAndLevelControlCmds();
			RegisterTextureStreamingCmds();
		}
		RegisterBrgHlodControlCmds();
		RegisterHizCmds();
		RegisterOtherToolsCmds();
		RegisterSceneControlCmds();
		RegisterBRGDebugCmds();
		RegisterRetileDebugCmds();
		RegisterReplaceObjectMaterialsCmds();
	}

	public static void LoadDebugConfigs()
	{
		string platform = "Standalone";
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<BrgDebugAsset>(StreamingDataPath.BrgDebugAssetPath(platform), EAssetOperationModule.BRG);
		if (assetOperation.IsValid && assetOperation.IsDone && assetOperation.Success)
		{
			_brgDebugAsset = assetOperation.GetAsset<BrgDebugAsset>();
		}
		assetOperation.Dispose();
		if (_brgDebugAsset != null)
		{
			DebugToolUI.Instance.RegisterRadioToggle("批量替换材质测试", _brgDebugAsset.matNames, () => _selectedMatIndex, (int i) =>
			{
				_selectedMatIndex = i;
				LoaderConfigs.BatchReplaceMat = i != 0;
				Singleton<BrgManager>.Get().SetDefaultMaterial(_brgDebugAsset.materials.get_Item(_selectedMatIndex));
			}, "OtherTools");
		}
	}

	private static void RegisterStreamingFlowControlCmds()
	{
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "BRGAssetDebug", () => EngineFeatureManager.IsEnabled(EngineFeature.BRGAssetDebug), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BRGAssetDebug);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BRGAssetDebug);
			}
		}, "BRGAssetDebug");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "LoadAllLodMode", () => EngineFeatureManager.IsEnabled(EngineFeature.LoadAllLodMode), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.LoadAllLodMode);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.LoadAllLodMode);
			}
		}, "LoadAllLodMode");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "EnableBRG&HLODInLoginView", () => LoaderConfigs.EnableBRGInLoginView, (bool b) =>
		{
			LoaderConfigs.EnableBRGInLoginView = b;
		}, "Disable BRG In LoginView");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "Use Last Lod", () => LoaderConfigs.ForceUseLastLod, (bool b) =>
		{
			LoaderConfigs.ForceUseLastLod = b;
		}, "It's better to execute at LoginView. Or before switch to other scene.");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "LOD Debug Color", () => LoaderConfigs.LodDebugColor, (bool b) =>
		{
			LoaderConfigs.LodDebugColor = b;
			if (b && Object.FindObjectOfType<BrgAutoProfiler>() == null)
			{
				new GameObject("PerfPanel").AddComponent<BrgAutoProfiler>();
			}
		}, "LOD0=Red, LOD1=Yellow, LOD2=Blue, LOD3+=Green");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "WorldBrgOnPerformCulling", () => LoaderConfigs.WorldBrgOnPerformCulling, (bool b) =>
		{
			LoaderConfigs.WorldBrgOnPerformCulling = b;
		}, "只中断World BRG OnPerformCulling回调的执行，包括逐物件的Culling和DrawCmds的组织等。但不影响Tile的更新");
		DebugToolUI.Instance.RegisterChildToggle("Flow Control", "Flow", "WorldBrgOnPerformCulling", "BrgVisibleCalcForceComplete", () => LoaderConfigs.BrgVisibleCalcForceComplete, (bool b) =>
		{
			LoaderConfigs.BrgVisibleCalcForceComplete = b;
		}, "Enable it will force complete visible calc in OnPerformCulling, it will break job chain. Only use it for debug.");
		DebugToolUI.Instance.RegisterChildToggle("Flow Control", "Flow", "WorldBrgOnPerformCulling", "Fade", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgStaticFade), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgStaticFade);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgStaticFade);
			}
		}, "Notice: Fade rate won't be reset after turn off");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "AoiBrgOnPerformCulling", () => LoaderConfigs.AoiBrgOnPerformCulling, (bool b) =>
		{
			LoaderConfigs.AoiBrgOnPerformCulling = b;
		}, "只中断World BRG OnPerformCulling回调的执行，包括逐渐物件的Culling和DrawCmds的组织等。但不影响Tile的更新");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "ReceiveAoiData", () => LoaderConfigs.ReceiveAoiData, (bool b) =>
		{
			LoaderConfigs.ReceiveAoiData = b;
		}, "勾选时允许接收外部AOI数据输入，未勾选时停止接收，包括添加、移除、位置、破碎、显隐更新等。");
		DebugToolUI.Instance.RegisterChildToggle("Flow Control", "Flow", "AoiBrgOnPerformCulling", "Aoi Fade", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgAoiFade), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgAoiFade);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgAoiFade);
			}
		}, "Notice: Aoi Fade rate won't be reset after turn off");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "BRG Main Thread Root Update", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgAndHlodRootUpdate), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgAndHlodRootUpdate);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgAndHlodRootUpdate);
			}
		}, "To disable it will stop all brg processing.");
		DebugToolUI.Instance.RegisterChildToggle("Flow Control", "Flow", "BRG Main Thread Root Update", "Brg Tile Update", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgTileUpdate), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgTileUpdate);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgTileUpdate);
			}
		});
		DebugToolUI.Instance.RegisterChildToggle("Flow Control", "Flow", "BRG Main Thread Root Update", "Brg Assets Update", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgAssetUpdate), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgAssetUpdate);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgAssetUpdate);
			}
		}, "Disable it will stop all brg & hlod assets loading.");
		DebugToolUI.Instance.RegisterChildToggle("Flow Control", "Flow", "BRG Main Thread Root Update", "Stop Fetch Active Tiles", () => LoaderConfigs.FetchActiveTiles, (bool b) =>
		{
			LoaderConfigs.FetchActiveTiles = b;
		}, "用于停止Tile切换后的数据更新，包括资源、Buffer、HLOD等。");
		DebugToolUI.Instance.RegisterToggle("Flow Control", "Flow", "All AOI", () => LoaderConfigs.EnableAoiNode, (bool b) =>
		{
			LoaderConfigs.EnableAoiNode = b;
			GameObject.Find("AzurWorld").SetActive(b);
		}, "Disable it will disable all aoi. Meanwhile, it will disable the [AzurWorld] node.");
		DebugToolUI.Instance.RegisterButton("Flow Control", "Flow", "FullyReleaseBrgAndHLod", () =>
		{
			Singleton<BrgManager>.Get().Reset();
		}, "It will dispose all brg & hlod data and release all resources.");
	}

	private static void RegisterShaderErrorDetectorCmds()
	{
		DebugToolUI.Instance.RegisterToggle("Shader Error", "Shader Error Detector", "Prepare Scan All Instance", () => LoaderConfigs.ScanAllInstance, (bool b) =>
		{
			LoaderConfigs.ScanAllInstance = b;
		});
		DebugToolUI.Instance.RegisterButton("Shader Error", "Shader Error Detector", "Scan All Instance", () =>
		{
			Singleton<BrgManager>.Get().AddIndex();
		}, "Only use it in Editor. it used to draw all brg instance one by one to check shader error.");
		DebugToolUI.Instance.RegisterToggle("Shader Error", "Shader Error Detector", "Use Default Mat", () => LoaderConfigs.BrgUsingDefaultMat, (bool b) =>
		{
			LoaderConfigs.BrgUsingDefaultMat = b;
			Singleton<AssetsLoader>.Get().UseDefaultMat(b);
		});
	}

	private static void RegisterLoadingRangeCtrlCmds()
	{
		DebugToolUI.Instance.RegisterVector3List("Loading Ctrl", "Range Ctrl", "模拟多点位加载", () => simulateMultiPositions, (List<Vector3> newValues) =>
		{
			simulateMultiPositions = newValues;
			Singleton<BrgManager>.Get().ExtendLoadingRange(multiPositionsMode: true, 7, simulateMultiPositions);
		}, "模拟剧情时多个相机点位预加载资源");
		DebugToolUI.Instance.RegisterButton("Loading Ctrl", "Range Ctrl", "停止模拟多点位加载", () =>
		{
			Singleton<BrgManager>.Get().ExtendLoadingRange(multiPositionsMode: false, 1);
		});
		DebugToolUI.Instance.RegisterToggle("Loading Ctrl", "Assets Loader Ctrl", "Show Asset Load Mem Test", () => _showAssetLoadMemTest, (bool b) =>
		{
			SetAssetLoadMemTestVisible(b);
		}, "Show top-left GUI for loading/releasing half scene mesh/material/hlod assets.");
		DebugToolUI.Instance.RegisterInput("Loading Ctrl", "Assets Loader Ctrl", "Mesh Queue Limit", () => Singleton<AssetsLoader>.Get().MeshRequestLimit.ToString(), (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				Singleton<AssetsLoader>.Get().MeshRequestLimit = result;
			}
		});
		DebugToolUI.Instance.RegisterInput("Loading Ctrl", "Assets Loader Ctrl", "MeshRequestLimit", () => Singleton<AssetsLoader>.Get().MeshRequestLimit.ToString(), (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				Singleton<AssetsLoader>.Get().MeshRequestLimit = result;
			}
		});
		DebugToolUI.Instance.RegisterInput("Loading Ctrl", "Assets Loader Ctrl", "MatRequestLimit", () => Singleton<AssetsLoader>.Get().MatRequestLimit.ToString(), (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				Singleton<AssetsLoader>.Get().MatRequestLimit = result;
			}
		});
		DebugToolUI.Instance.RegisterInput("Loading Ctrl", "Assets Loader Ctrl", "PrefabRequestLimit", () => Singleton<AssetsLoader>.Get().HlodRequestLimit.ToString(), (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				Singleton<AssetsLoader>.Get().HlodRequestLimit = result;
			}
		});
	}

	private static void RegisterBrgHlodControlCmds()
	{
		DebugToolUI.Instance.RegisterButton("BRG & Hlod Control", "Memory Tool", "Output Native Mem", () =>
		{
			Singleton<BrgManager>.Get().LogMem();
		}, "Output brg's native container memory info. (Mb) (Editor Only)");
		DebugToolUI.Instance.RegisterToggle("BRG & Hlod Control", "Shadow", "Brg Shadow", () => LoaderConfigs.BrgShadow, (bool b) =>
		{
			LoaderConfigs.BrgShadow = b;
		}, "Turn on/off brg's shadow.");
		DebugToolUI.Instance.RegisterChildToggle("BRG & Hlod Control", "Shadow", "Brg Shadow", "Use ShadowProxy", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgShadowProxy), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgShadowProxy);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgShadowProxy);
			}
		}, "Turn on/off brg's shadow proxy.");
		DebugToolUI.Instance.RegisterToggle("BRG & Hlod Control", "Brg", "BrgParallelBuild", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgParallelBuild), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgParallelBuild);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgParallelBuild);
			}
		}, "Turn on/off BrgParallelBuild.");
		DebugToolUI.Instance.RegisterToggle("BRG & Hlod Control", "HLOD", "Show Hlod", () => EngineFeatureManager.IsEnabled(EngineFeature.Hlod), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.Hlod);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.Hlod);
			}
			Singleton<BrgManager>.Get().ForceRefreshStreamingState();
		}, "Turn on/off hlod.");
		DebugToolUI.Instance.RegisterToggle("BRG & Hlod Control", "Brg", "TileLevelCull", () => EngineFeatureManager.IsEnabled(EngineFeature.TileLevelCull), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.TileLevelCull);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.TileLevelCull);
			}
			Singleton<BrgManager>.Get().BrgDispatcher.TileLevelCull = b;
		}, "Turn on/off TileLevelCull.");
		DebugToolUI.Instance.RegisterVector2("BRG & Hlod Control", "HLOD", "HLOD1 Range", () => LoaderConfigs.BrgHlod1Range, (Vector2 v) =>
		{
			LoaderConfigs.BrgHlod1Range = v;
		}, "It used to control the valid range of brg's hlod1. (x: min, switch to hlod1, y: max, will be cull off)");
		DebugToolUI.Instance.RegisterInput("BRG & Hlod Control", "HLOD", "HLOD0 Threshold", () => LoaderConfigs.BrgHlod0Dist.ToString(), (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				LoaderConfigs.BrgHlod0Dist = result;
			}
		});
		DebugToolUI.Instance.RegisterButton("BRG & Hlod Control", "HLOD", "Refresh HLOD", () =>
		{
			Singleton<BrgManager>.Get().ForceRefreshStreamingState();
		});
		DebugToolUI.Instance.RegisterToggle("BRG & Hlod Control", "HLOD", "WaitTargetLoadedBeforeSwitch", () => Singleton<BrgManager>.Get().GetHlodRuntime()?.WaitTargetLoadedBeforeSwitch ?? true, (bool b) =>
		{
			HlodRuntime hlodRuntime = Singleton<BrgManager>.Get().GetHlodRuntime();
			if (hlodRuntime != null)
			{
				hlodRuntime.WaitTargetLoadedBeforeSwitch = b;
			}
		}, "true(默认): BRG<->HLOD0<->HLOD1<->HLOD2 切换时等目标级加载完再切(防闪空); false: 不等待直接切(目标级可能短暂空白).");
		DebugToolUI.Instance.RegisterToggle("BRG & Hlod Control", "HLOD", "Hlod Debug Draw", () => LoaderConfigs.HlodDebugDraw, (bool b) =>
		{
			LoaderConfigs.HlodDebugDraw = b;
			GameObject gameObject = GameObject.Find("BrgGLDebugDraw");
			if (b)
			{
				if (gameObject == null)
				{
					gameObject = new GameObject("BrgGLDebugDraw");
					gameObject.AddComponent<BrgGLDebugDraw>();
				}
				BrgGLDebugDraw component = gameObject.GetComponent<BrgGLDebugDraw>();
				component.Init(Singleton<BrgManager>.Get().GetHlodRuntime());
				component.enabled = true;
			}
			else if (gameObject != null)
			{
				BrgGLDebugDraw component = gameObject.GetComponent<BrgGLDebugDraw>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		});
		DebugToolUI.Instance.RegisterInput("BRG & Hlod Control", "Brg Draw Count Control", "Max Visible Distance", () => LoaderConfigs.MaxVisibleDistance.ToString(), (string s) =>
		{
			if (float.TryParse(s, out var result))
			{
				LoaderConfigs.MaxVisibleDistance = result;
			}
		}, "It used to control the max visible distance of brg instance.");
		DebugToolUI.Instance.RegisterInput("BRG & Hlod Control", "Brg Draw Count Control", "Obj Number Rate(0-1)", () => LoaderConfigs.CutOffBrgRate.ToString(), (string s) =>
		{
			if (float.TryParse(s, out var result))
			{
				LoaderConfigs.CutOffBrgRate = result;
			}
		}, "It used to cut off the number of brg instance via a rate.");
		DebugToolUI.Instance.RegisterInput("BRG & Hlod Control", "Brg Draw Count Control", "DrawCmd Rate(0-1)", () => LoaderConfigs.CutOffBrgDrawCmdsRate.ToString(), (string s) =>
		{
			if (float.TryParse(s, out var result))
			{
				LoaderConfigs.CutOffBrgDrawCmdsRate = result;
			}
		}, "It used to cut off the number of brg draw command via a rate.");
	}

	public static void RegisterBrgRetileAndLevelControlCmds(SceneLevels sceneLevels)
	{
		if (Singleton<BrgManager>.Get().Exist())
		{
			HlodRuntime hlodRuntime = Singleton<BrgManager>.Get().GetHlodRuntime();
			if (hlodRuntime != null)
			{
				DebugToolUI.Instance.RegisterEnum<HlodExpandMode>("BRG & Hlod Control", "HLOD Expand Mode", () => (int)hlodRuntime.ExpandMode, (int v) =>
				{
					hlodRuntime.ExpandMode = (HlodExpandMode)v;
				}, "HLOD");
				DebugToolUI.Instance.RegisterInput("BRG & Hlod Control", "HLOD", "HLOD2 Grid Radius", () => hlodRuntime.GetHlod2GridRadius().ToString(), (string value) =>
				{
					if (int.TryParse(value, out var result))
					{
						hlodRuntime.SetHlod2GridRadius(result);
						Singleton<BrgManager>.Get().ForceRefreshStreamingState();
					}
				}, "Debug/GM override. Minimum radius is 2 (5x5); changing it explicitly refreshes HLOD targets.");
			}
			DebugToolUI.Instance.RegisterToggle("BRG & Hlod Control", "Hysteresis", "边缘延迟释放", () => Singleton<BrgManager>.Get().GetHysteresisEnable(), (bool b) =>
			{
				Singleton<BrgManager>.Get().SetHysteresisEnable(b);
			}, "开启后，移动到新Tile后，会等待一段时间后才释放旧Tile对应Grid的资源。");
			DebugToolUI.Instance.RegisterInput("BRG & Hlod Control", "Hysteresis", "边缘延迟释放倒计时", () => Singleton<BrgManager>.Get().GetHysteresisDuration().ToString(), (string s) =>
			{
				if (float.TryParse(s, out var result))
				{
					Singleton<BrgManager>.Get().SetHysteresisDuration(result);
				}
			}, "移动到新Tile后，等待倒计时后才释放旧Tile的资源。");
		}
		DebugToolUI.Instance.RemoveGroup("BRG Retile & Level Control", "Brg Level Control");
		DebugToolUI.Instance.RemoveGroup("BRG Retile & Level Control", "Retile");
		DebugToolUI.Instance.RemoveGroup("BRG Retile & Level Control", "Brg Level Debug");
		DebugToolUI.Instance.AddGroupDescription("BRG Retile & Level Control", "Brg Level Control", "Toggle on/off each level.");
		DebugToolUI.Instance.RegisterButton("BRG Retile & Level Control", "Brg Level Control", "Disable All Levels", () =>
		{
			EngineEventManager.Trigger(new EngineEvents.EnableLevel
			{
				disableAll = true
			});
		});
		for (int num = 0; num < sceneLevels.levelBaseInfos.Count; num++)
		{
			int i = num;
			SceneLevels.LevelBaseInfo levelInfo = sceneLevels.levelBaseInfos.get_Item(num);
			DebugToolUI.Instance.RegisterToggle("BRG Retile & Level Control", "Brg Level Control", "Level:" + levelInfo.levelName, () => Singleton<BrgManager>.Get().GetLevelStatus(i), (bool b) =>
			{
				EngineEventManager.Trigger(new EngineEvents.EnableLevel
				{
					levelName = levelInfo.levelName,
					enable = b
				});
			});
		}
		DebugToolUI.Instance.RegisterButton("BRG Retile & Level Control", "Retile", "Apply Retile Data", () =>
		{
			Singleton<BrgManager>.Get().ReInitBrg();
		});
		for (int num2 = 0; num2 < sceneLevels.levelBaseInfos.Count; num2++)
		{
			int i2 = num2;
			SceneLevels.LevelBaseInfo levelBaseInfo = sceneLevels.levelBaseInfos.get_Item(num2);
			DebugToolUI.Instance.RegisterInput("BRG Retile & Level Control", "Retile", $"Level:{levelBaseInfo.levelName} BaseSize:{levelBaseInfo.tileSize}", () => BrgDataMgr.Get().GetLevelCombineCount(i2).ToString(), (string b) =>
			{
				BrgDataMgr.Get().RetileType = RetileType.Custom;
				BrgDataMgr.Get().SetLevelCombineCount(i2, int.Parse(b));
			});
		}
		DebugToolUI.Instance.AddGroupDescription("BRG Retile & Level Control", "Brg Level Debug", "Only in Editor, to draw Gizmos of each level. ");
		for (int num3 = 0; num3 < sceneLevels.levelBaseInfos.Count; num3++)
		{
			sceneLevels.levelBaseInfos.get_Item(num3);
		}
	}

	private static void RegisterGlobalBrgRetileAndLevelControlCmds()
	{
		DebugToolUI.Instance.RegisterToggle("BRG Global Retile Control", "Global Retile Control Config", "Enable GlobalConfig", () => BrgConfigMgr.Get().enableGlobalConfig, (bool b) =>
		{
			BrgConfigMgr.Get().enableGlobalConfig = b;
			BrgDataMgr.Get().RetileType = RetileType.Global;
		}, "It's better to toggle it at LoginView, otherwise it will be valid after switching scene.");
		BrgConfigMgr.Get().Init(WorldSceneManager.currentPlatform);
		SceneConfig sceneConfig = BrgConfigMgr.Get().sceneConfig;
		for (int num = 0; num < sceneConfig.sceneInfos.Count; num++)
		{
			SceneInfo sceneInfo = sceneConfig.sceneInfos.get_Item(num);
			for (int num2 = 0; num2 < sceneInfo.levelNames.Count; num2++)
			{
				string arg = sceneInfo.levelNames.get_Item(num2);
				int num3 = sceneInfo.bakeTileSizes.get_Item(num2);
				int num4 = sceneInfo.bakeRetileRanges.get_Item(num2);
				int idx = num2;
				DebugToolUI.Instance.RegisterInput("BRG Global Retile Control", sceneInfo.sceneName ?? "", $"Level: {arg} BaseTileSize:{num3} BaseRange:{num4}", () => sceneInfo.newRetileRanges.get_Item(idx).ToString(), (string s) =>
				{
					sceneInfo.newRetileRanges.set_Item(idx, int.Parse(s));
				});
			}
		}
	}

	private static void RegisterHizCmds()
	{
		DebugToolUI.Instance.RegisterToggle("Hiz-Ctrl", "Hiz", "HizCulling", () => LoaderConfigs.HizEnable, (bool b) =>
		{
			HizFeature.enable = b;
			LoaderConfigs.HizEnable = b;
		});
		DebugToolUI.Instance.RegisterToggle("Hiz-Ctrl", "Hiz", "HizCullingDebug", () => LoaderConfigs.HizDebug, (bool b) =>
		{
			LoaderConfigs.HizDebug = b;
		});
		DebugToolUI.Instance.RegisterToggle("Hiz-Ctrl", "Hiz", "HizDebugDraw", () => LoaderConfigs.HizDebug, (bool b) =>
		{
			LoaderConfigs.HizDebugDraw = b;
		});
	}

	private static void RegisterOtherToolsCmds()
	{
		DebugToolUI.Instance.RegisterButton("OtherTools", "AOI Test", "TestLoadAllAoi", () =>
		{
			Singleton<BrgManager>.Get().TestLoadAllAoi();
		});
		DebugToolUI.Instance.RegisterButton("OtherTools", "AOI Test", "TestRemoveAllAoi", () =>
		{
			Singleton<BrgManager>.Get().TestRemoveAllAoi();
		});
		DebugToolUI.Instance.RegisterToggle("OtherTools", "AOI Test", "ShowLoadedAoiGameObjects", () => null != debugger && debugger.ShowLoadedAoiGameObjects, (bool b) =>
		{
			EnsureBrgDebugger().ShowLoadedAoiGameObjects = b;
		});
		DebugToolUI.Instance.RegisterInput("OtherTools", "Lod Control", "Lod Bias Coefficient", () => LoaderConfigs.LodBiasCoefficient.ToString(), (string s) =>
		{
			if (float.TryParse(s, out var result))
			{
				QualitySettings.lodBias = result;
				LoaderConfigs.LodBiasCoefficient = result;
			}
		});
		DebugToolUI.Instance.RegisterInput("OtherTools", "Lod Control", "Lod Refresh Move Threshold", () => LoaderConfigs.LodRefreshTranslationThreshold.ToString(), (string s) =>
		{
			if (float.TryParse(s, out var result) && result >= 0f)
			{
				LoaderConfigs.LodRefreshTranslationThreshold = result;
			}
		});
		DebugToolUI.Instance.RegisterToggle("OtherTools", "Other", "AOI", () => aoi, (bool b) =>
		{
			aoi = b;
			if (AzurWorld.AOI != null)
			{
				AzurWorld.AOI.SetAllDisable(b, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
			}
		});
		DebugToolUI.Instance.RegisterToggle("OtherTools", "Other", "FPS Unlimited/60", () => LoaderConfigs.UnlimitedFPS, (bool b) =>
		{
			LoaderConfigs.UnlimitedFPS = b;
			QualitySettings.vSyncCount = 0;
			if (LoaderConfigs.UnlimitedFPS)
			{
				Application.targetFrameRate = -1;
			}
			else
			{
				Application.targetFrameRate = 60;
			}
		}, "Enable it will set FPS to unlimited, otherwise set to 60.");
		DebugToolUI.Instance.RegisterToggle("OtherTools", "Perf Tool", "PerfPanel", () => LoaderConfigs.OpenPerfPanel, (bool b) =>
		{
			LoaderConfigs.OpenPerfPanel = b;
			if (b)
			{
				BrgAutoProfiler brgAutoProfiler = Object.FindObjectOfType<BrgAutoProfiler>();
				if (brgAutoProfiler == null)
				{
					brgAutoProfiler = new GameObject("PerfPanel").AddComponent<BrgAutoProfiler>();
				}
				brgAutoProfiler.OpenPerfPanel(b);
			}
			else
			{
				BrgAutoProfiler brgAutoProfiler2 = Object.FindObjectOfType<BrgAutoProfiler>();
				if ((bool)brgAutoProfiler2)
				{
					brgAutoProfiler2.OpenPerfPanel(b);
				}
			}
			DebugToolUI.Instance.RegisterToggle("OtherTools", "WebPerf", "SyncPerfInfo (Only PC)", () => LoaderConfigs.WebPerTool, (bool flag) =>
			{
				if (flag)
				{
					PerformanceDataSenderOptimized performanceDataSenderOptimized = Object.FindObjectOfType<PerformanceDataSenderOptimized>();
					if (performanceDataSenderOptimized == null)
					{
						performanceDataSenderOptimized = new GameObject("PerfPanel").AddComponent<PerformanceDataSenderOptimized>();
					}
					performanceDataSenderOptimized.StartServer();
				}
				else
				{
					PerformanceDataSenderOptimized performanceDataSenderOptimized2 = Object.FindObjectOfType<PerformanceDataSenderOptimized>();
					if ((bool)performanceDataSenderOptimized2)
					{
						performanceDataSenderOptimized2.StopServer();
					}
				}
			});
			DebugToolUI.Instance.RegisterButton("OtherTools", "WebPerf", "OpenWebPerf(Only PC)", () =>
			{
				Application.OpenURL(Path.GetFullPath("Assets/Scripts/Gameplay/Manager/WorldScene/Tools/PerfDataSender/P3PerfViewer.html"));
			});
		});
		DebugToolUI.Instance.RegisterToggle("OtherTools", "Perf Tool", "Open RenderProfiler", () => LoaderConfigs.OpenRenderProfiler, (bool b) =>
		{
			LoaderConfigs.OpenRenderProfiler = b;
			if (b)
			{
				AutoRenderProfiler autoRenderProfiler = Object.FindObjectOfType<AutoRenderProfiler>();
				if (autoRenderProfiler == null)
				{
					autoRenderProfiler = new GameObject("AutoRenderProfiler").AddComponent<AutoRenderProfiler>();
				}
				autoRenderProfiler.openRenderProfiler = b;
			}
			else
			{
				AutoRenderProfiler autoRenderProfiler2 = Object.FindObjectOfType<AutoRenderProfiler>();
				if ((bool)autoRenderProfiler2)
				{
					Object.Destroy(autoRenderProfiler2.gameObject);
				}
			}
		});
		DebugToolUI.Instance.RegisterButton("OtherTools", "Other", "On Screen Shader Counter", () =>
		{
			LoaderConfigs.BrgOnScreenShaderCounter = true;
			LoaderConfigs.PrefabOnScreenShaderCounter = true;
		});
		DebugToolUI.Instance.RegisterButton("OtherTools", "Other", "Print On Screen Shader Result", () =>
		{
			RenderStatsCollector.GetInstance().Log();
			RenderStatsCollector.GetInstance().Clear();
		});
	}

	private static void RegisterTextureStreamingCmds()
	{
		DebugToolUI.Instance.RegisterInput("Texture Streaming", "Control", "TS Info Capacity", () => LoaderConfigs.tsInfoCapacity.ToString(), (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				LoaderConfigs.tsInfoCapacity = result;
				QualitySettings.SetStreamingMipmapsStreamingInfoCapacity(LoaderConfigs.tsInfoCapacity);
			}
		});
		DebugToolUI.Instance.RegisterToggle("Texture Streaming", "Control", "TS Register", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgTexStreaming), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgTexStreaming);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgTexStreaming);
			}
		}, "Pause/Resume TS Register only (safe). Unregister keeps running so released resources won't leak streaming info.");
		DebugToolUI.Instance.RegisterToggle("Texture Streaming", "Control", "TS Unregister", () => EngineFeatureManager.IsEnabled(EngineFeature.BrgTexStreamingUnreg), (bool b) =>
		{
			if (b)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgTexStreamingUnreg);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgTexStreamingUnreg);
			}
		}, "Pause/Resume TS Unregister (risky: released resources may still hold streaming info). Combine with TS Register off to freeze all TS operations.");
		string address = StreamingDataPath.SceneConfigDir("Standalone") + "/GlobalLevelRegistry.asset";
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GlobalLevelRegistry>(address, EAssetOperationModule.BRG);
		GlobalLevelRegistry globalLevelRegistry = null;
		if (assetOperation.IsValid && assetOperation.IsDone && assetOperation.Success)
		{
			globalLevelRegistry = assetOperation.GetAsset<GlobalLevelRegistry>();
		}
		assetOperation.Dispose();
		if (!(globalLevelRegistry != null) || globalLevelRegistry.allLevelNames == null)
		{
			return;
		}
		foreach (string allLevelName in globalLevelRegistry.allLevelNames)
		{
			string name = allLevelName;
			DebugToolUI.Instance.RegisterToggle("Texture Streaming", "Level TS Control", name, () => !BrgDataMgr.globalTsDisabledLevelNames.Contains(name), (bool b) =>
			{
				if (b)
				{
					BrgDataMgr.globalTsDisabledLevelNames.Remove(name);
				}
				else
				{
					BrgDataMgr.globalTsDisabledLevelNames.Add(name);
				}
			}, "Toggle TextureStreaming for this level across all scenes");
		}
	}

	private static void RegisterSceneControlCmds()
	{
		DebugToolUI.Instance.RegisterInput("GM Tool", "Scene", "ChangeScene", () => LoaderConfigs.LodBiasCoefficient.ToString(), (string s) =>
		{
			if (int.TryParse(s, out var result))
			{
				AzurWorld.service.RequestEnterScene(result, 0);
			}
		});
		DebugToolUI.Instance.RegisterToggle("常用", "Other", "相机参数固定", () => m_fixedCamera, (bool v) =>
		{
			m_fixedCamera = v;
			if (m_fixedCamera)
			{
				Camera.main.transform.GetComponent<CinemachineBrain>().enabled = !m_fixedCamera;
				Camera.main.fieldOfView = 60f;
			}
			else
			{
				Camera.main.transform.GetComponent<CinemachineBrain>().enabled = m_fixedCamera;
			}
		});
		DebugToolUI.Instance.RegisterButton("常用", "ForestField", "传送至号角边", () =>
		{
			Camera main = Camera.main;
			main.transform.position = new Vector3(-208.11916f, 141.492f, -536.8698f);
			main.transform.rotation = new Quaternion(0f, 0.0013089433f, 0f, 0.99999917f);
			GameObject gameObject = AzurWorld.Instance.GetWorldNode("[Node-Player]").transform.GetChild(0).gameObject;
			gameObject.transform.position = new Vector3(-207.56784f, 140.1368f, -530.80914f);
			gameObject.transform.rotation = new Quaternion(0f, 0.012468838f, 0f, 0.9999223f);
		});
		DebugToolUI.Instance.RegisterButton("常用", "Charlulu", "夏露露-传送至村长家门", () =>
		{
			Camera main = Camera.main;
			main.transform.position = new Vector3(13.518412f, 30.430166f, -66.10466f);
			main.transform.rotation = new Quaternion(0.06404597f, 0.011179617f, -0.00071752764f, 0.9978841f);
			GameObject gameObject = AzurWorld.Instance.GetWorldNode("[Node-Player]").transform.GetChild(0).gameObject;
			gameObject.transform.position = new Vector3(102.57f, 259.6602f, 922f);
			gameObject.transform.rotation = new Quaternion(0f, -0.015199372f, 0f, 0.9998845f);
		});
		DebugToolUI.Instance.RegisterButton("常用", "NeutralField", "出生点", () =>
		{
			Camera main = Camera.main;
			main.transform.position = new Vector3(99.26534f, 261.28705f, 923.15204f);
			main.transform.rotation = new Quaternion(0f, 0.8152289f, 0f, 0.57913893f);
			GameObject gameObject = AzurWorld.Instance.GetWorldNode("[Node-Player]").transform.GetChild(0).gameObject;
			gameObject.transform.position = new Vector3(102.57f, 259.6602f, 922f);
			gameObject.transform.rotation = new Quaternion(0f, 0.8152289f, 0f, 0.57913893f);
		});
		DebugToolUI.Instance.RegisterButton("常用", "NeutralField", "Town Center", () =>
		{
			Camera main = Camera.main;
			main.transform.position = new Vector3(294.76465f, 242.8384f, 790.941f);
			main.transform.rotation = new Quaternion(0f, 0.9999727f, 0f, -0.0073914602f);
			GameObject gameObject = AzurWorld.Instance.GetWorldNode("[Node-Player]").transform.GetChild(0).gameObject;
			gameObject.transform.position = new Vector3(294.73074f, 241.28447f, 788.6427f);
			gameObject.transform.rotation = new Quaternion(0f, 0.9999727f, 0f, -0.0073914602f);
		});
		DebugToolUI.Instance.RegisterButton("常用", "NeutralField", "SnowMountLake", () =>
		{
			Camera main = Camera.main;
			main.transform.position = new Vector3(1111.5037f, 290.23438f, 1694.2242f);
			main.transform.rotation = new Quaternion(0.010768255f, 0.39423987f, -0.004619788f, 0.9189329f);
			GameObject gameObject = AzurWorld.Instance.GetWorldNode("[Node-Player]").transform.GetChild(0).gameObject;
			gameObject.transform.position = new Vector3(1115.2494f, 287.60776f, 1697.7871f);
			gameObject.transform.rotation = new Quaternion(0f, 0.39247897f, 0f, 0.919761f);
		});
		DebugToolUI.Instance.RegisterButton("常用", "NeutralField", "Lake", () =>
		{
			Camera main = Camera.main;
			main.transform.position = new Vector3(571.78625f, 204.12115f, 388.39285f);
			main.transform.rotation = new Quaternion(0.000914914f, -0.16936584f, 0.00015722666f, 0.98555285f);
			GameObject gameObject = AzurWorld.Instance.GetWorldNode("[Node-Player]").transform.GetChild(0).gameObject;
			gameObject.transform.position = new Vector3(570.28406f, 202.48595f, 392.6344f);
			gameObject.transform.rotation = new Quaternion(0f, -0.16936588f, 0f, 0.98555326f);
		});
		DebugToolUI.Instance.RegisterButton("常用", "NeutralField", "SnowMountLake", () =>
		{
			Camera main = Camera.main;
			main.transform.position = new Vector3(1111.5037f, 290.23438f, 1694.2242f);
			main.transform.rotation = new Quaternion(0.010768255f, 0.39423987f, -0.004619788f, 0.9189329f);
			GameObject gameObject = AzurWorld.Instance.GetWorldNode("[Node-Player]").transform.GetChild(0).gameObject;
			gameObject.transform.position = new Vector3(1115.2494f, 287.60776f, 1697.7871f);
			gameObject.transform.rotation = new Quaternion(0f, 0.39247897f, 0f, 0.919761f);
		});
	}

	private static MonoBrgDebugger EnsureBrgDebugger()
	{
		if (null == debugger)
		{
			debugger = new GameObject("[BRG Debug Node]", typeof(MonoBrgDebugger)).GetComponent<MonoBrgDebugger>();
		}
		return debugger;
	}

	public static void RegisterBRGDebugCmds()
	{
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Optimize", "Use Max Tile Capacity", () => BrgDispatcher_FillAll.UseMaxTileCounter, (bool b) =>
		{
			BrgDispatcher_FillAll.UseMaxTileCounter = b;
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Optimize", "Schedule Run", () => BrgDispatcher_FillAll.ScheduleRun, (bool b) =>
		{
			BrgDispatcher_FillAll.ScheduleRun = b;
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Optimize", "GPU Triple Cache", () => BrgRenderer_FillAll.UseDoubleCacheForGPUData, (bool b) =>
		{
			if (b)
			{
				BrgRenderer_FillAll.GpuBufferMode = BrgRenderer_FillAll.GpuBufferModeType.Triple;
			}
			else
			{
				BrgRenderer_FillAll.GpuBufferMode = BrgRenderer_FillAll.GpuBufferModeType.Single;
			}
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Optimize", "Clear Job", () => BrgDispatcher_FillAll.ClearByJob, (bool b) =>
		{
			BrgDispatcher_FillAll.ClearByJob = b;
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Debug", "OpenDebug", () => null != debugger, (bool v) =>
		{
			if (v)
			{
				EnsureBrgDebugger();
			}
			else if (null != debugger)
			{
				Object.DestroyImmediate(debugger.gameObject, allowDestroyingAssets: false);
				debugger = null;
			}
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Debug", "Show BRG", () => null != debugger && debugger.ShowBRG, (bool v) =>
		{
			if (null != debugger)
			{
				debugger.ShowBRG = v;
			}
		});
		DebugToolUI.Instance.RegisterButton("Debug By Gameobjects", "Debug", "Loaded Tiles", () =>
		{
			if (!(null == debugger))
			{
				debugger.Gather.LoadedTiles = true;
			}
		});
		DebugToolUI.Instance.RegisterButton("Debug By Gameobjects", "Debug", "Visible Objs", () =>
		{
			if (!(null == debugger))
			{
				debugger.Gather.ActiveObjects = true;
			}
		});
		DebugToolUI.Instance.RegisterButton("Debug By Gameobjects", "Debug", "Objs In Range", () =>
		{
			if (!(null == debugger))
			{
				debugger.Gather.ObjectsInRange = true;
			}
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Debug", "Loaded AOI", () => null != debugger && debugger.ShowLoadedAoiGameObjects, (bool b) =>
		{
			if (!(null == debugger))
			{
				debugger.ShowLoadedAoiGameObjects = b;
			}
		});
		DebugToolUI.Instance.RegisterInput("Debug By Gameobjects", "Debug", "Load Range", () => (null == debugger) ? "200.0f" : debugger.Gather.Range.ToString(), (string s) =>
		{
			if (!(null == debugger))
			{
				if (!float.TryParse(s, out var result))
				{
					MJLog.LogError("Can not parse {0} to float", s);
				}
				else
				{
					debugger.Gather.Range = result;
				}
			}
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Debug", "Range Filter", () => !(null == debugger) && debugger.Filter.ByRange, (bool v) =>
		{
			if (!(null == debugger))
			{
				debugger.Filter.ByRange = v;
			}
		});
		DebugToolUI.Instance.RegisterInput("Debug By Gameobjects", "Debug", "Filter Range", () => (null == debugger) ? "100.0f" : debugger.Filter.Range.ToString(), (string s) =>
		{
			if (!(null == debugger))
			{
				if (!float.TryParse(s, out var result))
				{
					MJLog.LogError("Can not parse {0} to float", s);
				}
				else
				{
					debugger.Filter.Range = result;
				}
			}
		});
		DebugToolUI.Instance.RegisterButton("Debug By Gameobjects", "Debug", "Refresh Ray", () =>
		{
			if (null != debugger)
			{
				debugger.Filter.RefreshRay = true;
			}
		});
		DebugToolUI.Instance.RegisterToggle("Debug By Gameobjects", "Debug", "Enable Ray", () => !(null == debugger) && debugger.Filter.ByRay, (bool v) =>
		{
			if (null != debugger)
			{
				debugger.Filter.ByRay = v;
			}
		});
		DebugToolUI.Instance.RegisterInput("Debug By Gameobjects", "Debug", "Ray Range", () => (null == debugger) ? "0.0f" : debugger.Filter.RayRadius.ToString(), (string s) =>
		{
			if (!(null == debugger))
			{
				if (!float.TryParse(s, out var result))
				{
					MJLog.LogError("Can not parse {0} to float", s);
				}
				else
				{
					debugger.Filter.RayRadius = result;
				}
			}
		});
	}

	private static void RegisterCommonConfig(RetileConfigs config, string menu, string group, CommonRetileConfig c)
	{
		DebugToolUI.Instance.RegisterInput(menu, group, c.Name, () => c.LoadRange + "," + c.TileSize, (string s) =>
		{
			string[] array = s.Split(',');
			int result2;
			int result3;
			if (array.Length < 1)
			{
				Debug.LogError(menu + " " + group + " " + c.Name + " wrong format string: " + s);
			}
			else if (array.Length == 1)
			{
				if (int.TryParse(array[0], out var result))
				{
					c.TileSize = result;
					if (autoRetile)
					{
						RetileGlobalConfig.Config = config;
						WorldSceneManager.RetileByGlobalConfig();
					}
				}
			}
			else if (int.TryParse(array[0], out result2) && int.TryParse(array[1], out result3))
			{
				c.LoadRange = result2;
				c.TileSize = result3;
				if (autoRetile)
				{
					RetileGlobalConfig.Config = config;
					WorldSceneManager.RetileByGlobalConfig();
				}
			}
		});
	}

	public static void RegisterRetileCmds()
	{
		DebugToolUI.Instance.RegisterInput("Retile", "Common", "Name", () => retileConfigName, (string s) =>
		{
			retileConfigName = s;
		});
		DebugToolUI.Instance.RegisterButton("Retile", "Common", "New", () =>
		{
			string validFileName = RetileDebugHelper.GetValidFileName(retileConfigName);
			if (!string.IsNullOrEmpty(validFileName))
			{
				RetileConfigs retileConfigs = RetileDebugHelper.CreateNewConfig();
				RetileDebugHelper.SaveConfig(validFileName, retileConfigs);
				RegisterRetileConfigCmds(retileConfigs, validFileName);
			}
		});
	}

	public static void RegisterRetileConfigCmds(RetileConfigs config, string fileName)
	{
		string text = fileName;
		string groupName = text + " Common";
		DebugToolUI.Instance.RegisterButton(text, text + " Delete", "Delete", () =>
		{
			RetileDebugHelper.DeleteConfig(fileName);
		});
		DebugToolUI.Instance.RegisterButton(text, groupName, "Apply", () =>
		{
			RetileDebugHelper.SaveConfig(fileName, config);
			RetileGlobalConfig.Config = config;
			WorldSceneManager.RetileByGlobalConfig();
		});
		TryLoadRetileDebugCmds(text, config);
	}

	public static void RegisterRetileDebugCmds()
	{
		RegisterRetileCmds();
		foreach (string validFileName in RetileDebugHelper.GetValidFileNames())
		{
			RetileConfigs retileConfigs = RetileDebugHelper.LoadByFileName(validFileName);
			if (retileConfigs != null)
			{
				RegisterRetileConfigCmds(retileConfigs, validFileName);
			}
		}
	}

	public static void RegisterReplaceObjectMaterialsCmds()
	{
	}

	private static void SetAssetLoadMemTestVisible(bool visible)
	{
		_showAssetLoadMemTest = visible;
		if (visible)
		{
			EnsureAssetLoadMemTestGui().enabled = true;
		}
		else if (_assetLoadMemTestGui != null)
		{
			_assetLoadMemTestGui.ReleaseAll();
			_assetLoadMemTestGui.enabled = false;
		}
	}

	private static StreamingAssetLoadMemTestGui EnsureAssetLoadMemTestGui()
	{
		if (_assetLoadMemTestGui != null)
		{
			return _assetLoadMemTestGui;
		}
		GameObject gameObject = new GameObject("[AssetLoadMemTestGui]");
		Object.DontDestroyOnLoad(gameObject);
		_assetLoadMemTestGui = gameObject.AddComponent<StreamingAssetLoadMemTestGui>();
		return _assetLoadMemTestGui;
	}

	internal static void OnAssetLoadMemTestGuiDestroyed(StreamingAssetLoadMemTestGui gui)
	{
		if (_assetLoadMemTestGui == gui)
		{
			_assetLoadMemTestGui = null;
			_showAssetLoadMemTest = false;
		}
	}

	private static void TryLoadRetileDebugCmds(string menu, RetileConfigs config)
	{
		DebugToolUI.Instance.RegisterInput(menu, menu + " Global", globalRetilePrm.Name, () => globalRetilePrm.LoadRange + "," + globalRetilePrm.TileSize, (string s) =>
		{
			string[] array = s.Split(',');
			int result2;
			int result3;
			if (array.Length < 1)
			{
				Debug.LogError(menu + " Global Override wrong format string: " + s);
			}
			else if (array.Length == 1)
			{
				if (int.TryParse(array[0], out var result))
				{
					globalRetilePrm.TileSize = result;
					RetileDebugHelper.SetLimit(config, globalRetilePrm.TileSize, globalRetilePrm.LoadRange);
					if (autoRetile)
					{
						RetileGlobalConfig.Config = config;
						WorldSceneManager.RetileByGlobalConfig();
					}
				}
			}
			else if (int.TryParse(array[0], out result2) && int.TryParse(array[1], out result3))
			{
				globalRetilePrm.LoadRange = result2;
				globalRetilePrm.TileSize = result3;
				RetileDebugHelper.SetLimit(config, globalRetilePrm.TileSize, globalRetilePrm.LoadRange);
				if (autoRetile)
				{
					RetileGlobalConfig.Config = config;
					WorldSceneManager.RetileByGlobalConfig();
				}
			}
		});
		string text = menu + " Prefab";
		for (int num = 0; num < config.Prefab.Overrides.Count; num++)
		{
			RegisterCommonConfig(config, menu, text, config.Prefab.Overrides.get_Item(num));
		}
		RegisterCommonConfig(config, menu, menu + " Plant", config.Plant);
		RegisterCommonConfig(config, menu, menu + " Nav", config.Nav);
		RegisterCommonConfig(config, menu, menu + " Light", config.Light);
		RegisterCommonConfig(config, menu, menu + " Footstep", config.Footstep);
	}
}
