using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class NestTowerData
{
	public ulong guid;

	public int cfgId;

	public NestCoopSummonType summonType;

	public int playerId;

	public ulong npcGuid;

	public int camp;

	public Vector3 pos;

	public int angle;

	public int level;

	public KiboDuelPetAttrInfo info;

	public NestTowerData(NestCoopKibo kibo)
	{
		guid = kibo.info.petGuid.guid;
		cfgId = (int)kibo.info.petConfId;
		summonType = kibo.type;
		playerId = (int)kibo.playerId;
		npcGuid = kibo.npcGuid;
		camp = (int)kibo.camp;
		pos = kibo.pos.ToClientPos();
		angle = kibo.angle;
		info = kibo.info;
		level = (int)kibo.info.petLv;
	}
}
