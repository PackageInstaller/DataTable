using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public class EntityServerData : IClass
{
	public ulong uuid;

	public int containerObjId;

	public int index;

	public FightObjType fightObjType;

	public FightObjState fightObjState = FightObjState.FOSNormal;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		uuid = 0uL;
		containerObjId = 0;
		index = 0;
		fightObjType = FightObjType.FONone;
		fightObjState = FightObjState.FOSNormal;
	}

	public void Init(ulong paramUUID)
	{
		uuid = paramUUID;
		EntityManager.ConvertUUID2WorldObjInfo(uuid, ref fightObjType, ref containerObjId, ref index);
	}
}
