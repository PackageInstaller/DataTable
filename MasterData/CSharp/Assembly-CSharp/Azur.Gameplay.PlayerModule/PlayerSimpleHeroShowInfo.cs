using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerSimpleHeroShowInfo : IStoreData<SimpleHeroShowInfo>
{
	public ulong guid;

	public uint configId;

	public uint lv;

	public uint posIndex;

	public uint skin;

	public void Populate(SimpleHeroShowInfo data)
	{
		if (data.ShouldSerializeId())
		{
			guid = data.id;
		}
		if (data.ShouldSerializeConfig())
		{
			configId = data.config;
		}
		if (data.ShouldSerializeLv())
		{
			lv = data.lv;
		}
		if (data.ShouldSerializePos())
		{
			posIndex = data.pos;
		}
		if (data.ShouldSerializeSkin())
		{
			skin = data.skin;
		}
	}
}
