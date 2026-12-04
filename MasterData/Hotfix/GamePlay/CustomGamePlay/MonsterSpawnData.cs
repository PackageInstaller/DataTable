using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace CustomGamePlay;

[Serializable]
public class MonsterSpawnData : CommonData
{
	[Header("这组怪物的总生成时间(每只怪物平分时间)")]
	public float allSpawnTime;

	[Header("生成怪物与预警特效的间隔时间")]
	public float effectDelayTime = 3f;

	[Header("是否指定队伍")]
	public bool bSpecificTeam;

	[FormerlySerializedAs("spcificTeam")]
	[Header("指定的队伍")]
	public ECamp spcificFactionTeam = ECamp.Monster;
}
