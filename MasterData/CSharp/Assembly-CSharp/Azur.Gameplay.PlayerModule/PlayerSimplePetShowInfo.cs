using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerSimplePetShowInfo : IStoreData<SimplePetShowInfo>
{
	public ulong guid;

	public uint configId;

	public uint rank;

	public uint lv;

	public uint posIndex;

	public uint special;

	public void Populate(SimplePetShowInfo data)
	{
		if (data.ShouldSerializeGuid())
		{
			guid = data.id;
		}
		if (data.ShouldSerializeId())
		{
			configId = data.id;
		}
		if (data.ShouldSerializeRank())
		{
			rank = data.rank;
		}
		if (data.ShouldSerializeLv())
		{
			lv = data.lv;
		}
		if (data.ShouldSerializeSpecial())
		{
			special = data.special;
		}
	}
}
