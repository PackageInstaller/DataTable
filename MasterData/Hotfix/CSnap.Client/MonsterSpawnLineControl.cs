using System.Collections.Generic;
using CustomGamePlay;
using UnityEngine;

[ExecuteInEditMode]
public class MonsterSpawnLineControl : MonoBehaviour
{
	[Header("所属阵营 用于查询分数")]
	public ETeam BelongTeam;

	[Header("兵线刷新间隔 单位是秒")]
	public int RespawnInterval;

	[Header("每隔多久 增强一次兵线")]
	public int EnhanceMonsterInterval;

	[Header("增强一次兵线的属性")]
	public List<MonsterSpawnLineEnhanceAttrData> EnhanceAttrList = new List<MonsterSpawnLineEnhanceAttrData>();

	[Header("兵线数据")]
	public List<MonsterSpawnLineData> SpawnLinePointList = new List<MonsterSpawnLineData>();
}
