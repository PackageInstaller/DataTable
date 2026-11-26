using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

public static class PlayableObjectUuidBuilder
{
	public static ulong Build(int playableId, int playableObjectId, int worldSpawnerId)
	{
		return EntityManager.GetUUID(playableObjectId, playableId, 0, FightObjType.FOPuzzleObj);
	}
}
