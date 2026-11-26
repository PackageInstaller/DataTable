using Azur.Core.MMap;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public struct BlitBodyBoneAssetItem(BodyBoneAssetItem source)
{
	public const int Size = 8;

	public VString raceType = SODataHelper.ToVString_EmptyIsNull(source.raceType);

	public VString addressablePath = SODataHelper.AssetPathToVString(source.addressablePath);

	public Object Item = null;

	public AssetHandle handle = null;

	public void ToBytes(IMemoryWriter writer)
	{
		writer.Write(raceType.key);
		writer.Write(addressablePath.key);
	}

	public void FromBytes(IMemoryReader reader)
	{
		raceType = new VString(reader.ReadInt32());
		addressablePath = new VString(reader.ReadInt32());
	}

	public Object GetItem()
	{
		handle = AzurAssets.LoadAssetSyncVString<BodyBoneAsset>(addressablePath);
		Item = handle.AssetObject;
		return Item;
	}

	public void ReleaseItem()
	{
		handle.Release();
	}
}
