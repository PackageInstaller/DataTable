using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class CultivationLevelData : IStoreData<HomeLevelNewBase>
{
	public uint Level { get; private set; }

	public uint Exp { get; private set; }

	public void Populate(HomeLevelNewBase data)
	{
		Level = data.level;
		Exp = data.exp;
	}
}
