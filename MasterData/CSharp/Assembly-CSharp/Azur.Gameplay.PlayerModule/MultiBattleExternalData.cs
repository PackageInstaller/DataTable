using Lens.Gameplay.UI;

namespace Azur.Gameplay.PlayerModule;

public class MultiBattleExternalData : MultiTeamExternalData
{
	public MultiBattleExternalData(EMultiTeamType teamType)
		: base(teamType)
	{
	}

	public MultiBattleExternalData()
	{
	}

	public override void Dispose()
	{
	}
}
