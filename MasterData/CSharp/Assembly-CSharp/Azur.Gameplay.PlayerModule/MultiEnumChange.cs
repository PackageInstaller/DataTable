using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class MultiEnumChange
{
	public void ChangeSystemToWorldEnum(EMultiTeamType input, out WorldMapSceneType worldType)
	{
		worldType = WorldMapSceneType.WmstInit;
		switch (input)
		{
		case EMultiTeamType.MultiBattle:
			worldType = WorldMapSceneType.WmstMultiCampaign;
			break;
		case EMultiTeamType.MultiNest:
			worldType = WorldMapSceneType.WmstNestCoop;
			break;
		case EMultiTeamType.MultiKiboDuelArena:
			worldType = WorldMapSceneType.WmstKiboduelArena;
			break;
		}
	}

	public void ChangeWorldToSystemEnum(WorldMapSceneType input, out EMultiTeamType multiTeamType)
	{
		multiTeamType = EMultiTeamType.None;
		switch (input)
		{
		case WorldMapSceneType.WmstMultiCampaign:
			multiTeamType = EMultiTeamType.MultiBattle;
			break;
		case WorldMapSceneType.WmstNestCoop:
			multiTeamType = EMultiTeamType.MultiNest;
			break;
		case WorldMapSceneType.WmstKiboduelArena:
			multiTeamType = EMultiTeamType.MultiKiboDuelArena;
			break;
		}
	}
}
