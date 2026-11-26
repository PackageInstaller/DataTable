using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Units;

public readonly struct WorldItemServerCreateContext
{
	public FightObjType ObjType { get; }

	public int WorldMapId { get; }

	public int PlayableId { get; }

	public int PlayableObjectId { get; }

	public bool IsValid
	{
		get
		{
			if (ObjType != FightObjType.FOMapItem || WorldMapId <= 0 || PlayableId != 0 || PlayableObjectId != 0)
			{
				if (ObjType == FightObjType.FOPuzzleObj && WorldMapId == 0 && PlayableId > 0 && PlayableObjectId > 0)
				{
					return PlayableObjectId <= 16777215;
				}
				return false;
			}
			return true;
		}
	}

	public ulong GetRequestGuid()
	{
		if (!IsValid)
		{
			return 0uL;
		}
		return EntityManager.GetUUID((ObjType != FightObjType.FOMapItem) ? PlayableObjectId : 0, (ObjType == FightObjType.FOMapItem) ? WorldMapId : PlayableId, 0, ObjType);
	}

	private WorldItemServerCreateContext(FightObjType objType, int worldMapId, int playableId, int playableObjectId)
	{
		ObjType = objType;
		WorldMapId = worldMapId;
		PlayableId = playableId;
		PlayableObjectId = playableObjectId;
	}

	public static WorldItemServerCreateContext ForWorldMap(int worldMapId)
	{
		return new WorldItemServerCreateContext(FightObjType.FOMapItem, worldMapId, 0, 0);
	}

	public static WorldItemServerCreateContext ForPlayable(int playableId, int playableObjectId)
	{
		return new WorldItemServerCreateContext(FightObjType.FOPuzzleObj, 0, playableId, playableObjectId);
	}
}
