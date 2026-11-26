using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Lens.Gameplay.Modules.Azur;
using TaggedAlloc;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

public class BRGProvider
{
	public BRGProviderData BrgProviderData;

	private Dictionary<int, int> m_PrefabID2IndexDict = new Dictionary<int, int>();

	private Dictionary<int, int> m_AOIObjID2IndexDict = new Dictionary<int, int>();

	private int m_RandomAOIObjID;

	private Dictionary<int, int> m_WorldItemIdToAssetId = new Dictionary<int, int>();

	private Dictionary<int, int> m_HomeObjectBrgIdToAssetId = new Dictionary<int, int>();

	private Dictionary<int, Dictionary<int, VString>> m_BreakableItemIdToAssetPath = new Dictionary<int, Dictionary<int, VString>>();

	private Dictionary<int, Dictionary<int, VString>> m_HomeIdToAssetPath = new Dictionary<int, Dictionary<int, VString>>();

	private List<int> m_MaterialPathList = new List<int>();

	private List<int> m_MeshPathList = new List<int>();

	private Dictionary<RangeFilter, int> m_RangeFilter2IndexDict = new Dictionary<RangeFilter, int>();

	private NativeList<LodData> m_LodDataList;

	private NativeHashMap<int, LodData> m_LodDataDict;

	private NativeList<RendererData> m_RendererDataList;

	private NativeHashMap<int, RendererData> m_RendererDataDict;

	private NativeList<SubRendererData> m_SubRendererDataList;

	private NativeHashMap<int, SubRendererData> m_SubRendererDataDict;

	private NativeList<RangeFilter> m_RangeFilterList;

	private NativeHashMap<int, RangeFilter> m_RangeFilterDict;

	private NativeList<AoiPrototype> m_AoiPrototypeList;

	private NativeHashMap<int, AoiPrototype> m_AoiPrototypeDict;

	public bool HaveInit { get; private set; }

	public NativeList<AoiPrototype> AoiPrototypeList => m_AoiPrototypeList;

	public NativeList<LodData> LodDataList => m_LodDataList;

	public NativeList<RendererData> RendererDataList => m_RendererDataList;

	public NativeList<SubRendererData> SubRendererDataList => m_SubRendererDataList;

	public NativeList<RangeFilter> RangeFilterList => m_RangeFilterList;

	public void Init()
	{
		Dispose();
		m_LodDataList = NativeTagFactory.CreateList<LodData>(Allocator.Persistent, "BRGProvider");
		m_LodDataDict = NativeTagFactory.CreateHashMap<int, LodData>(16, Allocator.Persistent, "BRGProvider");
		m_RendererDataList = NativeTagFactory.CreateList<RendererData>(Allocator.Persistent, "BRGProvider");
		m_RendererDataDict = NativeTagFactory.CreateHashMap<int, RendererData>(16, Allocator.Persistent, "BRGProvider");
		m_SubRendererDataList = NativeTagFactory.CreateList<SubRendererData>(Allocator.Persistent, "BRGProvider");
		m_SubRendererDataDict = NativeTagFactory.CreateHashMap<int, SubRendererData>(16, Allocator.Persistent, "BRGProvider");
		m_RangeFilterList = NativeTagFactory.CreateList<RangeFilter>(Allocator.Persistent, "BRGProvider");
		m_RangeFilterDict = NativeTagFactory.CreateHashMap<int, RangeFilter>(16, Allocator.Persistent, "BRGProvider");
		m_AoiPrototypeList = NativeTagFactory.CreateList<AoiPrototype>(Allocator.Persistent, "BRGProvider");
		m_AoiPrototypeDict = NativeTagFactory.CreateHashMap<int, AoiPrototype>(16, Allocator.Persistent, "BRGProvider");
		InjectBRGDatas();
	}

	public void Dispose()
	{
		UnityContainerUtils.SafeDispose(ref m_LodDataList);
		UnityContainerUtils.SafeDispose(ref m_LodDataDict);
		UnityContainerUtils.SafeDispose(ref m_RendererDataList);
		UnityContainerUtils.SafeDispose(ref m_RendererDataDict);
		UnityContainerUtils.SafeDispose(ref m_SubRendererDataList);
		UnityContainerUtils.SafeDispose(ref m_SubRendererDataDict);
		UnityContainerUtils.SafeDispose(ref m_RangeFilterList);
		UnityContainerUtils.SafeDispose(ref m_RangeFilterDict);
		UnityContainerUtils.SafeDispose(ref m_AoiPrototypeList);
		UnityContainerUtils.SafeDispose(ref m_AoiPrototypeDict);
		m_MaterialPathList.Clear();
		m_MeshPathList.Clear();
		ClearTempBrgData();
	}

	public int GetIndexByAOIObjId(int aoiObjId)
	{
		if (!m_AOIObjID2IndexDict.TryGetValue(aoiObjId, out var value))
		{
			return -1;
		}
		return value;
	}

	public int AddBRGRender(int prefabID, Matrix4x4 trs, bool isBatchHandle)
	{
		if (m_PrefabID2IndexDict.TryGetValue(prefabID, out var value))
		{
			int num = ++m_RandomAOIObjID;
			m_AOIObjID2IndexDict.Add(num, value);
			if (!isBatchHandle)
			{
				AzurWorld.breakableItemMgr?.RegisterArtObj(num);
				Singleton<BrgManager>.Get().AddAoiObj(num, trs);
			}
			return num;
		}
		return 0;
	}

	public void RemoveBRGRender(int aoiObjID)
	{
		if (m_AOIObjID2IndexDict.TryGetValue(aoiObjID, out var _))
		{
			AzurWorld.breakableItemMgr?.UnregisterArtObj(aoiObjID);
			Singleton<BrgManager>.Get().RemoveAoiObj(aoiObjID);
			m_AOIObjID2IndexDict.Remove(aoiObjID);
		}
	}

	public void RemoveBRGRenderData(int aoiObjID)
	{
		m_AOIObjID2IndexDict.Remove(aoiObjID);
	}

	public VString GetMeshPathByAssetId(int assetId)
	{
		if (m_WorldItemIdToAssetId.TryGetValue(assetId, out var value))
		{
			return GetBrgDataAssetPath(value, assetId, BRGItemType.WorldItem);
		}
		if (m_HomeObjectBrgIdToAssetId.TryGetValue(assetId, out var value2))
		{
			return GetBrgDataAssetPath(value2, assetId, BRGItemType.HomeObject);
		}
		return "".ToVString();
	}

	public VString GetMeshPath(int meshIndex)
	{
		int assetId = m_MeshPathList.get_Item(meshIndex);
		return GetMeshPathByAssetId(assetId);
	}

	public int GetMeshCount()
	{
		return m_MeshPathList.Count;
	}

	public VString GetMaterialPathByAssetId(int assetId)
	{
		if (m_WorldItemIdToAssetId.TryGetValue(assetId, out var value))
		{
			return GetBrgDataAssetPath(value, assetId, BRGItemType.WorldItem);
		}
		if (m_HomeObjectBrgIdToAssetId.TryGetValue(assetId, out var value2))
		{
			return GetBrgDataAssetPath(value2, assetId, BRGItemType.HomeObject);
		}
		return "".ToVString();
	}

	public VString GetMaterialPath(int materialIndex)
	{
		int assetId = m_MaterialPathList.get_Item(materialIndex);
		return GetMaterialPathByAssetId(assetId);
	}

	public int GetMatCount()
	{
		return m_MaterialPathList.Count;
	}

	private VString GetBrgDataAssetPath(int itemId, int assetId, BRGItemType brgItemType)
	{
		Dictionary<int, VString> value;
		switch (brgItemType)
		{
		case BRGItemType.WorldItem:
			if (!m_BreakableItemIdToAssetPath.TryGetValue(itemId, out value))
			{
				TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(itemId);
				value = ((data2 != null) ? GetParseWorldItemBrgData(itemId, EBrgDataItemType.BreakableItem, data2.GetBrgMatDataHashList(), data2.GetBrgMatDataPathList(), data2.GetBrgMeshDataHashList(), data2.GetBrgMeshDataPathList()) : null);
			}
			break;
		case BRGItemType.HomeObject:
			if (!m_HomeIdToAssetPath.TryGetValue(itemId, out value))
			{
				TDHomeObjectBrg data = TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>.GetData(itemId);
				value = ((data != null) ? GetParseWorldItemBrgData(itemId, EBrgDataItemType.HomeObjItem, data.GetBrgMatDataHashList(), data.GetBrgMatDataPathList(), data.GetBrgMeshDataHashList(), data.GetBrgMeshDataPathList()) : null);
			}
			break;
		default:
			value = null;
			break;
		}
		if (value != null)
		{
			if (value.TryGetValue(assetId, out var value2))
			{
				return value2;
			}
			MJLog.LogError("BrgAssetLoadError: 未能找到对应的brgAsset数据 itemId is {0}, assetId is {1}, brgItemType:{2}", itemId, assetId, brgItemType, ELogModule.WorldItem);
		}
		return "".ToVString();
	}

	private Dictionary<int, VString> GetParseWorldItemBrgData(int id, EBrgDataItemType type, List<int> brgDataMatHashList, List<List<string>> brgDataMatPathStr, List<int> brgDataMeshHashList, List<List<string>> brgDataMeshPathStr)
	{
		Dictionary<int, VString> value = null;
		switch (type)
		{
		case EBrgDataItemType.BreakableItem:
			if (!m_BreakableItemIdToAssetPath.TryGetValue(id, out value))
			{
				m_BreakableItemIdToAssetPath.Add(id, new Dictionary<int, VString>());
				value = m_BreakableItemIdToAssetPath.get_Item(id);
			}
			break;
		case EBrgDataItemType.HomeObjItem:
			if (!m_HomeIdToAssetPath.TryGetValue(id, out value))
			{
				m_HomeIdToAssetPath.Add(id, new Dictionary<int, VString>());
				value = m_HomeIdToAssetPath.get_Item(id);
			}
			break;
		}
		for (int i = 0; i < brgDataMatHashList.Count; i++)
		{
			string brgDataFirstPath = GetBrgDataFirstPath(brgDataMatPathStr, i);
			if (brgDataFirstPath == null)
			{
				MJLog.LogError("BrgDataParseError: 材质brg路径数据缺失 id is {0}, type is {1}, index is {2}, hash is {3}", id, type, i, brgDataMatHashList.get_Item(i), ELogModule.WorldItem);
			}
			else
			{
				value.TryAdd(brgDataMatHashList.get_Item(i), VString.AssetPathToVString(brgDataFirstPath));
			}
		}
		for (int j = 0; j < brgDataMeshHashList.Count; j++)
		{
			string brgDataFirstPath2 = GetBrgDataFirstPath(brgDataMeshPathStr, j);
			if (brgDataFirstPath2 == null)
			{
				MJLog.LogError("BrgDataParseError: 网格brg路径数据缺失 id is {0}, type is {1}, index is {2}, hash is {3}", id, type, j, brgDataMeshHashList.get_Item(j), ELogModule.WorldItem);
			}
			else
			{
				value.TryAdd(brgDataMeshHashList.get_Item(j), VString.AssetPathToVString(brgDataFirstPath2));
			}
		}
		return value;
	}

	private static string GetBrgDataFirstPath(List<List<string>> brgDataPathStr, int index)
	{
		if (brgDataPathStr == null || index >= brgDataPathStr.Count)
		{
			return null;
		}
		List<string> list = brgDataPathStr.get_Item(index);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		return list.get_Item(0);
	}

	public void ClearTempBrgData()
	{
		m_WorldItemIdToAssetId.Clear();
		m_HomeObjectBrgIdToAssetId.Clear();
		m_BreakableItemIdToAssetPath.Clear();
		m_HomeIdToAssetPath.Clear();
	}

	private void InjectBRGDatas()
	{
		if (HaveInit)
		{
			MJLog.LogError("BRGProvider 已经进行过初始化!!!");
			return;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<BRGRenderDataAsset>("World/BRG/RenderDatas/ast_brg_datas.asset", EAssetOperationModule.BRG);
		BRGRenderDataAsset asset = assetOperation.GetAsset<BRGRenderDataAsset>();
		m_RangeFilter2IndexDict.Clear();
		List<BRGRenderData> list = new List<BRGRenderData>();
		list.AddRange(asset.baseBrgRenderDatas);
		list.AddRange(asset.breakableDatas);
		foreach (BRGRenderData item in list)
		{
			_ = m_AoiPrototypeList.Length;
			InstObj instObj = ParseBaseRenderData(item);
			AoiPrototype value = item.Convert2BRGNativeData(m_AoiPrototypeList.Length, instObj);
			m_PrefabID2IndexDict.Add(item.prefabHash, m_AoiPrototypeList.Length);
			m_AoiPrototypeDict.Add(m_AoiPrototypeList.Length, value);
			m_AoiPrototypeList.Add(in value);
		}
		HaveInit = true;
		BrgProviderData = new BRGProviderData
		{
			LodDataList = m_LodDataList,
			RendererDataList = m_RendererDataList,
			SubRendererDataList = m_SubRendererDataList,
			RangeFilterList = m_RangeFilterList
		};
		assetOperation.Dispose();
	}

	private InstObj ParseBaseRenderData(BRGRenderData extendData)
	{
		BaseBRGRenderBlock baseRenderBlock = extendData.baseRenderBlock;
		int num = 0;
		int num2 = 0;
		int num3 = m_RangeFilterList.Length;
		if (m_RangeFilter2IndexDict.TryGetValue(baseRenderBlock.filter, out var value))
		{
			num3 = value;
		}
		else
		{
			m_RangeFilter2IndexDict.Add(baseRenderBlock.filter, num3);
			m_RangeFilterDict.Add(num3, baseRenderBlock.filter);
			m_RangeFilterList.Add(in baseRenderBlock.filter);
		}
		InstObj result = new InstObj
		{
			aabb = baseRenderBlock.objBounds.ToAABB(),
			objScreenSize = baseRenderBlock.objScreenSize,
			lodDataIdsStartIndex = m_LodDataList.Length,
			lodDataCount = (ushort)baseRenderBlock.lodDataList.Length,
			rangeFilterIndex = num3,
			lodSrths = baseRenderBlock.lodSrths
		};
		for (int i = 0; i < baseRenderBlock.lodDataList.Length; i++)
		{
			LODData lODData = baseRenderBlock.lodDataList[i];
			int num4 = 0;
			LodData value2 = new LodData
			{
				rendererIdsStartIndex = (uint)m_RendererDataList.Length,
				rendererCount = (ushort)lODData.allRenderUnits.Length
			};
			for (int j = 0; j < lODData.allRenderUnits.Length; j++)
			{
				BRGRenderUnit bRGRenderUnit = lODData.allRenderUnits[j];
				RendererData value3 = new RendererData
				{
					subRendererIdsStartIndex = (uint)m_SubRendererDataList.Length,
					subRendererCount = (ushort)bRGRenderUnit.matAssetIds.Length
				};
				for (int k = 0; k < bRGRenderUnit.matAssetIds.Length; k++)
				{
					SubRendererData value4 = new SubRendererData
					{
						meshId = m_MeshPathList.Count,
						matIndex = m_MaterialPathList.Count,
						subeMeshIndex = (ushort)k,
						negScale = 0
					};
					num4++;
					num++;
					if (extendData.worldItemId > 0)
					{
						m_WorldItemIdToAssetId.TryAdd(int.Parse(bRGRenderUnit.matAssetIds[k]), extendData.worldItemId);
					}
					else if (extendData.homeObjectBrgId > 0)
					{
						m_HomeObjectBrgIdToAssetId.TryAdd(int.Parse(bRGRenderUnit.matAssetIds[k]), extendData.homeObjectBrgId);
					}
					m_MaterialPathList.Add(int.Parse(bRGRenderUnit.matAssetIds[k]));
					m_SubRendererDataDict.Add(m_SubRendererDataList.Length, value4);
					m_SubRendererDataList.Add(in value4);
				}
				m_RendererDataDict.Add(m_RendererDataList.Length, value3);
				m_RendererDataList.Add(in value3);
				if (extendData.worldItemId > 0)
				{
					m_WorldItemIdToAssetId.TryAdd(bRGRenderUnit.meshAssetId, extendData.worldItemId);
				}
				else if (extendData.homeObjectBrgId > 0)
				{
					m_HomeObjectBrgIdToAssetId.TryAdd(bRGRenderUnit.meshAssetId, extendData.homeObjectBrgId);
				}
				m_MeshPathList.Add(bRGRenderUnit.meshAssetId);
			}
			value2.subRendererCount = (ushort)num4;
			if (i == 0)
			{
				num2 = num4;
			}
			m_LodDataDict.Add(m_LodDataList.Length, value2);
			m_LodDataList.Add(in value2);
		}
		result.subRendererCount = (ushort)num;
		result.lod0SubRendererCount = (ushort)num2;
		return result;
	}
}
