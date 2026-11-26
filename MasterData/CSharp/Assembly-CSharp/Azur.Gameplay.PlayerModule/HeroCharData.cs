using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class HeroCharData : IStoreData<SCCharDataRsp>
{
	public uint heroConfigId;

	public Dictionary<uint, HeroCharDataSingle> infoDic = new Dictionary<uint, HeroCharDataSingle>();

	public void Populate(SCCharDataRsp data)
	{
		heroConfigId = data.heroId;
		foreach (CharDataSingle info in data.infos)
		{
			if (!infoDic.ContainsKey(info.typeId))
			{
				infoDic.set_Item(info.typeId, new HeroCharDataSingle());
			}
			infoDic.get_Item(info.typeId).Populate(info);
		}
	}
}
