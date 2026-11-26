using System.Collections.Generic;
using AzurEngine.Streaming.AssetsLoader;
using UnityEngine;

namespace Azur.Core.MMap;

[SOData(typeof(AssetInfos))]
public class AssetInfosSOData : ISOData
{
	public VString[] meshes;

	public VString[] mats;

	public VString[] hlods;

	public List<Vector3Int> hlodIdxes = new List<Vector3Int>();

	public VString[] prefabs;

	public void FromSource(object sourceObj)
	{
		AssetInfos assetInfos = sourceObj as AssetInfos;
		meshes = SODataHelper.ConvertAssetPath(assetInfos.meshes);
		mats = SODataHelper.ConvertAssetPath(assetInfos.mats);
		hlods = SODataHelper.ConvertAssetPath(assetInfos.hlods);
		hlodIdxes = assetInfos.hlodIdxes;
		prefabs = SODataHelper.ConvertAssetPath(assetInfos.prefabs);
	}

	public int CalculateBytesLength()
	{
		return 0 + SODataHelper.GetBytesLength(meshes) + SODataHelper.GetBytesLength(mats) + SODataHelper.GetBytesLength(hlods) + SODataHelper.GetBytesLength(hlodIdxes) + SODataHelper.GetBytesLength(prefabs);
	}

	public void ToBytes(IMemoryWriter writer)
	{
		SODataHelper.Write(writer, meshes);
		SODataHelper.Write(writer, mats);
		SODataHelper.Write(writer, hlods);
		SODataHelper.Write(writer, hlodIdxes);
		SODataHelper.Write(writer, prefabs);
	}

	public void FromBytes(IMemoryReader reader)
	{
		SODataHelper.Read(reader, out meshes);
		SODataHelper.Read(reader, out mats);
		SODataHelper.Read(reader, out hlods);
		SODataHelper.Read(reader, out hlodIdxes);
		SODataHelper.Read(reader, out prefabs);
	}
}
