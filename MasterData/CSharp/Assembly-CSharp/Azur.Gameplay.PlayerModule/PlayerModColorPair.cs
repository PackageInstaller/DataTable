using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerModColorPair : IStoreData<ColorPair>
{
	public uint index;

	public uint colorId;

	public void Populate(ColorPair data)
	{
		index = data.index;
		colorId = data.colorId;
	}
}
