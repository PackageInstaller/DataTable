using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using UnityEngine;
using UnityEngine.Scripting;

namespace Azur.Gameplay.Core;

public static class MemoryClearUtils
{
	[Flags]
	public enum EClearFlags
	{
		None = 0,
		Model = 1,
		Effect = 2,
		Graph = 4,
		Skill = 8,
		AnimatorController = 0x10,
		Timeline = 0x20,
		AnimatorTimeline = 0x40,
		BakeAnimation = 0x80,
		CharacterControl = 0x100,
		FSM = 0x200,
		MountControl = 0x400,
		Texture = 0x800,
		Class = 0x1000,
		LuaGC = 0x2000,
		LuaTick = 0x4000,
		Pool = 0x8000,
		Prefab = 0x10000,
		CSharpGC = 0x20000,
		ScriptFullGC = 0x40000,
		Asset = 0x80000,
		ResourcesUnloadUnusedAssets = 0x100000,
		AnimatorStateTimeLineConfigPreloadData = 0x200000,
		GraphGC = 0x400000,
		UIGC = 0x800000,
		FullClear = -1,
		ScriptsGC = 0x22000
	}

	private static readonly Dictionary<EClearFlags, Action> s_GCAction = new Dictionary<EClearFlags, Action>
	{
		[EClearFlags.Model] = GCModel,
		[EClearFlags.Effect] = GCEffect,
		[EClearFlags.Graph] = GCGraph,
		[EClearFlags.Skill] = GCSkill,
		[EClearFlags.AnimatorController] = GCAnimatorController,
		[EClearFlags.Timeline] = GCTimeline,
		[EClearFlags.AnimatorTimeline] = GCAnimatorTimeline,
		[EClearFlags.BakeAnimation] = GCBakeAnimation,
		[EClearFlags.CharacterControl] = GCCharacterControl,
		[EClearFlags.FSM] = GCFSM,
		[EClearFlags.MountControl] = GCMountControl,
		[EClearFlags.Texture] = GCTexture,
		[EClearFlags.Class] = GCClass,
		[EClearFlags.LuaGC] = GCLua,
		[EClearFlags.LuaTick] = GCLuaTick,
		[EClearFlags.Pool] = GCPool,
		[EClearFlags.Prefab] = GCPrefab,
		[EClearFlags.CSharpGC] = GCCSharp,
		[EClearFlags.ScriptFullGC] = FullGCScripts,
		[EClearFlags.Asset] = GCAsset,
		[EClearFlags.ResourcesUnloadUnusedAssets] = ResourcesUnloadUnusedAssets,
		[EClearFlags.AnimatorStateTimeLineConfigPreloadData] = GCAnimatorStateTimeLineConfigPreloadData,
		[EClearFlags.GraphGC] = GCAllGraph,
		[EClearFlags.UIGC] = GCUI,
		[EClearFlags.FullClear] = () =>
		{
			ClearFull();
		}
	};

	private static readonly EClearFlags[] s_DefaultGCOrder = new EClearFlags[25]
	{
		EClearFlags.Model,
		EClearFlags.Graph,
		EClearFlags.Effect,
		EClearFlags.Skill,
		EClearFlags.AnimatorController,
		EClearFlags.Timeline,
		EClearFlags.AnimatorTimeline,
		EClearFlags.BakeAnimation,
		EClearFlags.CharacterControl,
		EClearFlags.FSM,
		EClearFlags.MountControl,
		EClearFlags.AnimatorStateTimeLineConfigPreloadData,
		EClearFlags.Texture,
		EClearFlags.UIGC,
		EClearFlags.Class,
		EClearFlags.Pool,
		EClearFlags.Prefab,
		EClearFlags.GraphGC,
		EClearFlags.Asset,
		EClearFlags.LuaGC,
		EClearFlags.CSharpGC,
		EClearFlags.LuaTick,
		EClearFlags.ScriptFullGC,
		EClearFlags.ResourcesUnloadUnusedAssets,
		EClearFlags.FullClear
	};

	private static readonly EClearFlags[] s_FullGCOrder = new EClearFlags[19]
	{
		EClearFlags.Model,
		EClearFlags.Graph,
		EClearFlags.Effect,
		EClearFlags.Skill,
		EClearFlags.AnimatorController,
		EClearFlags.Timeline,
		EClearFlags.AnimatorTimeline,
		EClearFlags.BakeAnimation,
		EClearFlags.CharacterControl,
		EClearFlags.FSM,
		EClearFlags.MountControl,
		EClearFlags.Texture,
		EClearFlags.Class,
		EClearFlags.Pool,
		EClearFlags.Prefab,
		EClearFlags.GraphGC,
		EClearFlags.Asset,
		EClearFlags.ScriptFullGC,
		EClearFlags.ResourcesUnloadUnusedAssets
	};

	private static bool s_ignoreDelayDestroyTime = true;

	public static float lastClearFullTime { get; private set; }

	public static void ClearFull(bool ignoreDelayDestroyTime = true)
	{
		s_ignoreDelayDestroyTime = ignoreDelayDestroyTime;
		GCClear(s_FullGCOrder);
		s_ignoreDelayDestroyTime = true;
		lastClearFullTime = Time.time;
	}

	public static void ClearWithoutUnused()
	{
		GCClear(~EClearFlags.ResourcesUnloadUnusedAssets);
	}

	public static void GCClear(EClearFlags flags)
	{
		if (flags == EClearFlags.FullClear)
		{
			ClearFull();
			return;
		}
		for (int i = 0; i < s_DefaultGCOrder.Length; i++)
		{
			if (flags.HasFlag(s_DefaultGCOrder[i]))
			{
				s_GCAction.get_Item(s_DefaultGCOrder[i])();
			}
		}
	}

	public static void GCClear(IList<EClearFlags> flags)
	{
		for (int i = 0; i < flags.Count; i++)
		{
			if (s_GCAction.TryGetValue(flags.get_Item(i), out var value))
			{
				value();
			}
			else
			{
				Debug.LogError($"{flags.get_Item(i)} not found gc action");
			}
		}
	}

	public static void GCLuaTick()
	{
		LuaManager.GetLuaEnv()?.Tick();
	}

	public static void FullGCCSharp()
	{
		GarbageCollector.Mode gCMode = GarbageCollector.GCMode;
		GarbageCollector.GCMode = GarbageCollector.Mode.Manual;
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
		GarbageCollector.GCMode = gCMode;
	}

	public static void FullGCScripts()
	{
		for (int i = 0; i < 2; i++)
		{
			GCLua();
			FullGCCSharp();
			GCLuaTick();
		}
	}

	public static void GCModel()
	{
		Singleton<ModelManager>.Instance.ManualGC();
	}

	public static void GCEffect()
	{
		Singleton<EffectManager>.Instance.ManualGC();
	}

	public static void GCGraph()
	{
		Singleton<GraphManager>.Instance.ManualGC();
	}

	public static void GCSkill()
	{
		Singleton<SkillConfigManager>.Instance.ManualGC();
	}

	public static void GCAnimatorController()
	{
		Singleton<AnimatorControllerManager>.Instance.ManualGC();
	}

	public static void GCTimeline()
	{
		Singleton<TimelineManager>.Instance.ManualGC();
	}

	public static void GCAnimatorTimeline()
	{
		Singleton<AnimatorTimelineManager>.Instance.ManualGC();
	}

	public static void GCBakeAnimation()
	{
		Singleton<BakeAnimationConfigManager>.Instance.ManualGC();
	}

	public static void GCCharacterControl()
	{
		Singleton<CharacterControlConfigManager>.Instance.ManualGC();
	}

	public static void GCFSM()
	{
		Singleton<FSMManager>.Instance.ManualGC();
	}

	public static void GCMountControl()
	{
		Singleton<MountControlConfigManager>.Instance.ManualGC();
	}

	public static void GCTexture()
	{
		Singleton<TextureManager>.Instance.ManualGC();
		DynamicAtlasManager.ForceGarbage();
	}

	public static void GCClass()
	{
		AudioManager.ClearCache();
		ClassManager.ManualGC();
	}

	public static void GCLua()
	{
		LuaManager.GetLuaEnv()?.FullGc();
	}

	public static void GCPool()
	{
		PoolManager.Instance.ClearAllCache();
	}

	public static void GCPrefab()
	{
		PrefabManager.Instance.ReleaseAccidentGameObjects();
		PrefabManager.Instance.DisposeAllLoaderUnUsings();
	}

	public static void GCUI()
	{
		AzurWorld.HUDMgr.DoGc();
		UIManager.CleanHidePage();
	}

	public static void GCCSharp()
	{
		GC.Collect();
	}

	public static void GCAsset()
	{
		AssetManager.Instance.DisposeAllCachedReferences();
		AzurAssets.UnloadAllPackagesUnusedAssets(needResUnloadUnusedAssets: false, s_ignoreDelayDestroyTime);
	}

	public static UniTask GCAssetAsync()
	{
		return AzurAssets.UnloadAllPackagesUnusedAssets(needResUnloadUnusedAssets: false, s_ignoreDelayDestroyTime);
	}

	public static void ResourcesUnloadUnusedAssets()
	{
		Resources.UnloadUnusedAssets();
	}

	public static UniTask ResourcesUnloadUnusedAssetsAsync()
	{
		return Resources.UnloadUnusedAssets().ToUniTask();
	}

	public static void GCAllGraph()
	{
	}

	public static void GCAnimatorStateTimeLineConfigPreloadData()
	{
		CommonManager<AnimatorStateTimeLineConfigPreloadData>.ManualUpdate();
	}
}
