using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerModPartInfo : IStoreData<PartInfo>
{
	public uint type;

	public uint id;

	public List<PlayerModColorPair> colors = new List<PlayerModColorPair>();

	public void Populate(PartInfo data)
	{
		if (data.ShouldSerializeType())
		{
			type = data.type;
		}
		if (data.ShouldSerializeId())
		{
			id = data.id;
		}
		if (data.colors == null)
		{
			return;
		}
		colors.Clear();
		foreach (ColorPair color in data.colors)
		{
			new PlayerModColorPair().Populate(color);
		}
	}
}
