using System;
using System.Collections.Generic;
using ProtoBuf;
using UnityEngine;

namespace Azur.Gameplay.Task;

[Serializable]
[ProtoContract]
[ProtoInclude(520600, typeof(TaskEnemiesOverrideData))]
[ProtoInclude(520500, typeof(TaskNpcOverrideData))]
[ProtoInclude(520700, typeof(TaskPlayableOverrideData))]
public class TaskBaseOverrideData
{
	public virtual ETaskEntityDataProto dataType { get; }

	[ProtoMember(520401)]
	public int npcId { get; set; }

	[ProtoMember(520402)]
	public int posX { get; set; }

	[ProtoMember(520403)]
	public int posY { get; set; }

	[ProtoMember(520404)]
	public int posZ { get; set; }

	public Vector3 vecPos => new Vector3((float)posX / 100f, (float)posY / 100f, (float)posZ / 100f);

	[ProtoMember(520405)]
	public bool isOverride { get; set; }

	[ProtoMember(520406)]
	public int sceneId { get; set; }

	[ProtoMember(520407)]
	public int[] overrideNodeIds { get; set; }

	[ProtoMember(520408)]
	public long createNpcId { get; set; }

	[ProtoMember(520409)]
	public int spawnerId { get; set; }

	[ProtoMember(520410)]
	public bool isFloor { get; set; }

	[ProtoMember(520411)]
	public bool isNowDelete { get; set; }

	[ProtoMember(520414)]
	public int entityType { get; set; }

	[ProtoMember(520415)]
	public int rotX { get; set; }

	[ProtoMember(520416)]
	public int rotY { get; set; }

	[ProtoMember(520417)]
	public int rotZ { get; set; }

	public Vector3 vecRot => new Vector3((float)rotX / 100f, (float)rotY / 100f, (float)rotZ / 100f);

	[ProtoMember(520418)]
	public int objType { get; set; }

	[ProtoMember(520419)]
	public int overrideBP { get; set; }

	[ProtoMember(520420)]
	public int overrideAI { get; set; }

	[ProtoMember(520421)]
	public int uniqueKey { get; set; }

	[ProtoMember(520422)]
	public int npcDeletType { get; set; }

	[ProtoMember(520423)]
	public bool isAllTask { get; set; }

	[ProtoMember(520424)]
	public bool isFront { get; set; }

	[ProtoMember(520425)]
	public bool hideInBattle { get; set; }

	[ProtoMember(520426)]
	public List<TaskStrValueTuple> interactList { get; set; }

	[ProtoMember(520427)]
	public string initAction { get; set; }

	[ProtoMember(520428)]
	public bool needGhostFade { get; set; }

	[ProtoMember(520429)]
	public string ghostPrefabID { get; set; }

	[ProtoMember(520430)]
	public bool ignoreAOI { get; set; }

	[ProtoMember(520431)]
	public int npcCreateType { get; set; }
}
