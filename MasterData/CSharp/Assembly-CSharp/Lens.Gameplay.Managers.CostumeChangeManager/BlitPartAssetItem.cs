using Azur.Core.MMap;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public struct BlitPartAssetItem(PartAssetItem source)
{
	public const int Size = 16;

	public int partType = (int)source.partType;

	public VString partName = SODataHelper.ToVString_EmptyIsNull(source.partName);

	public int lodLv = (int)source.lodLv;

	public VString path = SODataHelper.ToVString_EmptyIsNull(source.addressablePath);

	public void ToBytes(IMemoryWriter writer)
	{
		writer.Write(partType);
		writer.Write(partName.key);
		writer.Write(lodLv);
	}

	public void FromBytes(IMemoryReader reader)
	{
		partType = reader.ReadInt32();
		partName = new VString(reader.ReadInt32());
		lodLv = reader.ReadInt32();
	}
}
