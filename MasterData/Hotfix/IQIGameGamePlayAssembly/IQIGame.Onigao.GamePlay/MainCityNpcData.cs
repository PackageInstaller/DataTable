using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class MainCityNpcData
{
	public int id;

	public int cid;

	public bool active;

	public Vector3Int pos;

	public bool activeCheckPoint;

	public Vector3POD dirEuler;

	internal void Init(MainCityNpcPOD npcPOD)
	{
		id = npcPOD.id;
		cid = npcPOD.cid;
		active = npcPOD.active;
		pos = ((npcPOD.pos == null) ? default(Vector3Int) : new Vector3Int((int)npcPOD.pos.x, (int)npcPOD.pos.y, (int)npcPOD.pos.z));
		activeCheckPoint = npcPOD.activeCheckPoint;
		dirEuler = npcPOD.dirEuler;
	}
}
