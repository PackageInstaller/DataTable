using System;
using System.Collections.Generic;
using Azur.Core.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units;
using Azur.Perf;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TaggedAlloc;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Profiling;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class WorldAssetDebugPanel : MonoBehaviour, IPanelProvider
{
	private delegate void AssetInfoAction(ref Utf16ValueStringBuilder sb);

	public class GOLoaderCountInfo
	{
		public List<string> names = new List<string>();

		public int pathCount;

		public int cacheCount;

		public int useCount;

		public Action<string, string, bool, int, int> updateAction;

		public void Reset()
		{
			names.Clear();
			pathCount = 0;
			cacheCount = 0;
			useCount = 0;
			if (updateAction == null)
			{
				updateAction = Update;
			}
		}

		public void Update(string name, string path, bool isOpen, int cachedCount, int usingCount)
		{
			if (!names.Contains(name))
			{
				names.Add(name);
			}
			pathCount++;
			cacheCount += cachedCount;
			useCount += usingCount;
		}
	}

	private const float OneMB = 1048576f;

	public LButton pre_btn;

	public Transform btnRoot;

	public LTextMeshProUGUI richText;

	private int csvCount;

	private LButton requireSizeToCsv;

	private Utf16ValueStringBuilder content;

	private EditableTextString editableTextString;

	private Dictionary<string, AssetInfoAction> assetDic = new Dictionary<string, AssetInfoAction>();

	private GOLoaderCountInfo _goLoaderCountInfo = new GOLoaderCountInfo();

	private const float RefreshInterval = 0.5f;

	private float _nextRefreshTime;

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}

	private void Awake()
	{
		InitButton();
		InitAssetDict();
		InitAssetItem();
		content = ZString.CreateStringBuilder();
		editableTextString = default;
	}

	private void Update()
	{
		float unscaledTime = Time.unscaledTime;
		if (!(unscaledTime < _nextRefreshTime))
		{
			_nextRefreshTime = unscaledTime + 0.5f;
			UpdateAssetItem();
		}
	}

	private void InitButton()
	{
		foreach (var item in new List<(string, UnityAction, Action<LButton>)>
		{
			("回收资源", OnUnLoad, null),
			("UnloadUnused", OnUnloadUnused, null),
			("Entity快照", EntityManager.GMOutput, null),
			("导出Lua", OnRequireMemoryToCsv, (LButton btn) =>
			{
				requireSizeToCsv = btn;
			})
		})
		{
			LButton lButton = UnityEngine.Object.Instantiate(pre_btn, btnRoot);
			lButton.GetComponentInChildren<Text>().text = item.Item1;
			lButton.onClick.RemoveAllListeners();
			lButton.onClick.AddListener(item.Item2);
			item.Item3?.Invoke(lButton);
		}
		pre_btn.gameObject.SetActive(value: false);
	}

	private void InitAssetDict()
	{
		assetDic.Add("AB数量", ResourcesCount);
		assetDic.Add("Lua", LuaMemory);
		assetDic.Add("Lua引用C#", LuaRefCs);
		assetDic.Add("系统", SystemMemory);
		assetDic.Add("默认AOI参数", AoiParam);
		assetDic.Add("采集物", CollectItemCount);
		assetDic.Add("AOI/实体数量", ShowAOIItem);
		assetDic.Add("使用/缓存数量", BattleCount);
		assetDic.Add("Managed", ShowManagedMemory);
		assetDic.Add("Native", ShowNativeMemory);
		assetDic.Add("Graphics", ShowGraphicsMemory);
		assetDic.Add("ClassM", ClassManagerCount);
		assetDic.Add("CacheCollection", CacheCollectionInfo);
		assetDic.Add("UI数量", UICount);
		assetDic.Add("JSONSerializer缓存对象", CanvasFsDataCacheCout);
		assetDic.Add("GOLoader数量", GOLoaderCount);
		assetDic.Add("低内存设备", IsLowMemoryDevice);
	}

	private void InitAssetItem()
	{
	}

	private void UpdateAssetItem()
	{
		foreach (KeyValuePair<string, AssetInfoAction> item in assetDic)
		{
			content.Append(item.Key);
			content.Append(":");
			item.Value(ref content);
			content.Append("\n");
		}
		editableTextString.RefreshText(richText, in content);
		content.Clear();
	}

	private void OnUnLoad()
	{
		CacheCollectionMgr.me.GMClear();
		MemoryClearUtils.ClearWithoutUnused();
		AzurWorld.unitMatrix.ClearPool();
	}

	private void OnUnloadUnused()
	{
		MemoryClearUtils.GCClear(MemoryClearUtils.EClearFlags.ResourcesUnloadUnusedAssets);
	}

	private void OnRequireMemoryToCsv()
	{
		LuaStatistics.GetRequireSize(toFile: true);
		requireSizeToCsv.GetComponentInChildren<LText>().text = ZString.Format("导出 Lua({0})", ++csvCount);
	}

	private void ResourcesCount(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("{0}/资源{1}/实例{2}", AzurAssets.GetDebugBundleNumber(), AzurAssets.GetDebugProviderNumber(), PrefabManager.Instance.DebugAllInstantiatedObjectsCount());
	}

	private void NativeObjects(ref Utf16ValueStringBuilder sb)
	{
		int arg = 0;
		if (TagConfig.Enabled)
		{
			List<(string tag, TagStatsRegistry.Stats s)> nativeObjectsNum = TagStatsRegistry.GetNativeObjectsNum();
			int num = 0;
			int num2 = 0;
			foreach (var item2 in nativeObjectsNum)
			{
				TagStatsRegistry.Stats item = item2.s;
				num += (int)item.AllocCount;
				num2 += (int)item.FreeCount;
			}
			arg = num - num2;
		}
		sb.AppendFormat("{0}个", arg);
	}

	private void LuaMemory(ref Utf16ValueStringBuilder sb)
	{
		long num = LuaManager.GetLuaEnv().Memory;
		sb.AppendFormat("{0}M", Math.Round((float)num / 1024f, 1));
		if (LuaStatistics.doRequireCheck)
		{
			sb.AppendFormat(", require {0}M", Math.Round(LuaStatistics.totolRequire / 1024f, 1));
		}
		ObjectTranslator translator = LuaManager.GetLuaEnv().translator;
		sb.AppendFormat("/Delegate {0}", translator.delegateCount);
	}

	private void SystemMemory(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("内存{0}M/显存{1}M", SystemInfo.systemMemorySize, SystemInfo.graphicsMemorySize);
	}

	private void LuaRefCs(ref Utf16ValueStringBuilder sb)
	{
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		int luaCSCount = luaEnv.translator.GetLuaCSCount(luaEnv.L);
		sb.AppendFormat("{0}/被引用{1}", luaCSCount, luaEnv.luaRefCnt);
	}

	private void AoiParam(ref Utf16ValueStringBuilder sb)
	{
		if (AzurWorld.AOI != null && AzurWorld.AOI.RangeGetter != null)
		{
			sb.AppendFormat("距离{0}", AzurWorld.AOI.RangeGetter.GetAOIVisibleRange());
			sb.AppendFormat("|高度{0}", AzurWorld.AOI.RangeGetter.GetQualityData().invisibleHeight);
		}
	}

	private void ShowAOIItem(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("NPC({0}/{1})物品({2}/{3})怪物({4}/{5})", GameRuntimeStats.npcInAOI, GameRuntimeStats.npcCount, GameRuntimeStats.itemInAOI, GameRuntimeStats.itemCount, GameRuntimeStats.monsterInAOI, GameRuntimeStats.monsterCount);
	}

	private void BattleCount(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("特效({0}/{1})技能({2}/{3})Model({4}/{5})", GameRuntimeStats.effectUsedCount, GameRuntimeStats.effectCachedCount, GameRuntimeStats.skillUsedCount, GameRuntimeStats.skillCachedCount, GameRuntimeStats.modelUsedCount, GameRuntimeStats.modelCachedCount);
	}

	private void ClassManagerCount(ref Utf16ValueStringBuilder sb)
	{
		ClassPoolsInfo classManagerPoolsInfo = GameRuntimeStats.ClassManagerPoolsInfo;
		sb.AppendFormat("用{0}/缓{1}/弃{2}", classManagerPoolsInfo.usingCount, classManagerPoolsInfo.cacheCount, classManagerPoolsInfo.discardCount);
	}

	private void CacheCollectionInfo(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("{0}/{1}/{2}", CacheCollectionMgr.me.cacheCollectionCount, CacheCollectionMgr.me.cacheObjectCount, CacheCollectionMgr.me.cacheObjectWeakRefCount);
	}

	private void UICount(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("StackUI:{0} <-> ", GameRuntimeStats.uiStackCount);
		sb.AppendFormat("FreedomUI:{0}", GameRuntimeStats.uiFreeCount);
	}

	private void CanvasFsDataCacheCout(ref Utf16ValueStringBuilder sb)
	{
		int canvasFsDataCacheCount = GameRuntimeStats.CanvasFsDataCacheCount;
		sb.Append(canvasFsDataCacheCount);
	}

	private void GOLoaderCount(ref Utf16ValueStringBuilder sb)
	{
		_goLoaderCountInfo.Reset();
		PrefabManager.Instance.ForEachCachedLoader(_goLoaderCountInfo.updateAction);
		sb.AppendFormat("  池子：{0} 资源：{1}\n    缓存中：{2} 使用中：{3}", _goLoaderCountInfo.names.Count, _goLoaderCountInfo.pathCount, _goLoaderCountInfo.cacheCount, _goLoaderCountInfo.useCount);
	}

	private void AssetPreloaderCount(ref Utf16ValueStringBuilder sb)
	{
		int arg = 0;
		int arg2 = 0;
		sb.AppendFormat("  加载器：{0} 资源：{1}", arg, arg2);
	}

	private void IsLowMemoryDevice(ref Utf16ValueStringBuilder sb)
	{
		sb.Append(DeviceGradeHelper.IsLowMemoryDevice() ? "是" : "否");
		sb.Append("\t内存等级: ");
		sb.Append(RuntimePerf.memoryLevel);
	}

	private void ShowManagedMemory(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("{0:0.0}M/{1:0.0}M/GC{2}", (float)Profiler.GetMonoUsedSizeLong() / 1048576f, (float)Profiler.GetMonoHeapSizeLong() / 1048576f, GC.CollectionCount(0));
	}

	private void ShowNativeMemory(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("{0:0}({1:0})+{2:0}={3:0}M", (float)Profiler.usedHeapSizeLong / 1048576f, (float)Profiler.GetTotalAllocatedMemoryLong() / 1048576f, (float)Profiler.GetTotalUnusedReservedMemoryLong() / 1048576f, (float)Profiler.GetTotalReservedMemoryLong() / 1048576f);
	}

	private void ShowGraphicsMemory(ref Utf16ValueStringBuilder sb)
	{
		sb.AppendFormat("显{0:0}M/图{1:0}M", (float)Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576f, (float)Texture.currentTextureMemory / 1048576f);
	}

	private void CollectItemCount(ref Utf16ValueStringBuilder sb)
	{
		if (AzurWorld.AOI?.CondMgr == null)
		{
			sb.Append("AOI未初始化");
			return;
		}
		AOIItemCreateCondMgr condMgr = AzurWorld.AOI.CondMgr;
		int curCreateCount = condMgr.GetCurCreateCount(EAOICheckType.LDCollectItem);
		int curCreateCount2 = condMgr.GetCurCreateCount(EAOICheckType.LACollectItem);
		sb.Append(curCreateCount + curCreateCount2);
		int arg = 0;
		BreakableItemMgr breakableItemMgr = AzurWorld.breakableItemMgr;
		if (breakableItemMgr != null)
		{
			arg = breakableItemMgr.TrackedBrgAddCount - breakableItemMgr.TrackedBrgRemoveCount;
		}
		sb.AppendFormat(" BRG追踪:{0}", arg);
	}
}
