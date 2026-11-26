using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[SOData(typeof(PartIndexer))]
public class PartIndexerSOData : ISOData, IPartIndexer
{
	public class SerializeInfo
	{
		public int partItemCount;

		public int baseBoneItemCount;

		public BlitPartAssetItem[] partItems;

		public BlitBodyBoneAssetItem[] baseBoneItems;

		public int GetSize()
		{
			return 12 + partItemCount * 16 + baseBoneItemCount * 8;
		}

		public void FromSource(PartIndexer source)
		{
			baseBoneItemCount = -1;
			List<BodyBoneAssetItem> list = source.baseBoneItems;
			int count = list.Count;
			baseBoneItems = new BlitBodyBoneAssetItem[count];
			for (int i = 0; i < count; i++)
			{
				BodyBoneAssetItem bodyBoneAssetItem = list.get_Item(i);
				if (bodyBoneAssetItem != null)
				{
					baseBoneItemCount++;
					baseBoneItems[baseBoneItemCount] = new BlitBodyBoneAssetItem(bodyBoneAssetItem);
				}
			}
			partItemCount = -1;
			List<PartAssetItem> list2 = source.partItems;
			int count2 = list2.Count;
			partItems = new BlitPartAssetItem[count2];
			for (int j = 0; j < count2; j++)
			{
				PartAssetItem partAssetItem = list2.get_Item(j);
				if (partAssetItem != null)
				{
					partItemCount++;
					partItems[partItemCount] = new BlitPartAssetItem(partAssetItem);
				}
			}
		}

		public void ToBytes(IMemoryWriter writer)
		{
			writer.Write(partItemCount);
			writer.Write(baseBoneItemCount);
			for (int i = 0; i < partItemCount; i++)
			{
				partItems[i].ToBytes(writer);
			}
			for (int j = 0; j < baseBoneItemCount; j++)
			{
				baseBoneItems[j].ToBytes(writer);
			}
		}

		public void FromBytes(IMemoryReader reader)
		{
			partItemCount = reader.ReadInt32();
			baseBoneItemCount = reader.ReadInt32();
			partItems = new BlitPartAssetItem[partItemCount];
			for (int i = 0; i < partItemCount; i++)
			{
				partItems[i] = default;
				partItems[i].FromBytes(reader);
			}
			baseBoneItems = new BlitBodyBoneAssetItem[baseBoneItemCount];
			for (int j = 0; j < baseBoneItemCount; j++)
			{
				baseBoneItems[j] = default;
				baseBoneItems[j].FromBytes(reader);
			}
		}
	}

	private SerializeInfo m_SerializeInfo;

	public Dictionary<VString, List<BlitPartAssetItem>> lodGroupDict;

	public void FromSource(object sourceObj)
	{
		PartIndexer source = sourceObj as PartIndexer;
		m_SerializeInfo = new SerializeInfo();
		m_SerializeInfo.FromSource(source);
		InitData();
	}

	public void InitData()
	{
		lodGroupDict = new Dictionary<VString, List<BlitPartAssetItem>>();
		BlitPartAssetItem[] partItems = m_SerializeInfo.partItems;
		for (int i = 0; i < partItems.Length; i++)
		{
			BlitPartAssetItem item = partItems[i];
			if (lodGroupDict.TryGetValue(item.partName, out var value))
			{
				value.Add(item);
				continue;
			}
			value = new List<BlitPartAssetItem> { item };
			lodGroupDict.Add(item.partName, value);
		}
	}

	public int CalculateBytesLength()
	{
		return m_SerializeInfo.GetSize();
	}

	public void FromBytes(IMemoryReader reader)
	{
		if (m_SerializeInfo == null)
		{
			m_SerializeInfo = new SerializeInfo();
		}
		m_SerializeInfo.FromBytes(reader);
	}

	public void ToBytes(IMemoryWriter writer)
	{
		m_SerializeInfo.ToBytes(writer);
	}

	public PartAsset.LodLv GetBottomLod(string partName)
	{
		VString key = VString.SmartToVString(partName);
		if (lodGroupDict.TryGetValue(key, out var value) && value.Count > 0)
		{
			return (PartAsset.LodLv)value.get_Item(value.Count - 1).lodLv;
		}
		return PartAsset.LodLv.lod0;
	}

	public PartAssetItem GetDescPartAssetItem(string partName, PartAsset.LodLv lodLv, bool isLodSuffix = true)
	{
		VString.SmartToVString(partName);
		return null;
	}

	public BodyBoneAsset GetBodyBoneAsset(string raceType)
	{
		VString vString = VString.SmartToVString(raceType);
		BlitBodyBoneAssetItem[] baseBoneItems = m_SerializeInfo.baseBoneItems;
		for (int i = 0; i < baseBoneItems.Length; i++)
		{
			if (baseBoneItems[i].raceType == vString)
			{
				return baseBoneItems[i].GetItem() as BodyBoneAsset;
			}
		}
		return null;
	}

	public void ReleaseBodyBoneAsset(string raceType)
	{
		VString vString = VString.SmartToVString(raceType);
		BlitBodyBoneAssetItem[] baseBoneItems = m_SerializeInfo.baseBoneItems;
		for (int i = 0; i < baseBoneItems.Length; i++)
		{
			if (baseBoneItems[i].raceType == vString)
			{
				baseBoneItems[i].ReleaseItem();
			}
		}
	}
}
