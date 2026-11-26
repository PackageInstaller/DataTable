using System.Collections.Generic;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupCreateArgs : IClass
{
	public FightObjType objType;

	public int objID;

	public int groupID;

	public int worldID;

	public int spawnerID;

	public int taskID;

	public bool hideViewWhenCreate;

	public int dyNamicAllServerEnemyNum;

	public Vector3 position;

	public Quaternion rotation = Quaternion.identity;

	public IReadOnlyList<EnemyDisplaySlot> slots;

	public float aoiRange;

	public float corpseTime;

	public bool isFromServerSync;

	public bool isLocalDirectCreate;

	public int forceDungeonID = -1;

	public int forceWorldMapIdInDungeon = -1;

	public List<int> randomPropertySkills;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		objType = FightObjType.FONone;
		objID = 0;
		groupID = 0;
		worldID = 0;
		spawnerID = 0;
		taskID = 0;
		hideViewWhenCreate = false;
		position = Vector3.zero;
		rotation = Quaternion.identity;
		slots = null;
		aoiRange = 0f;
		corpseTime = 0f;
		dyNamicAllServerEnemyNum = 0;
		forceDungeonID = -1;
		forceWorldMapIdInDungeon = -1;
		randomPropertySkills = null;
		isFromServerSync = false;
		isLocalDirectCreate = false;
	}
}
