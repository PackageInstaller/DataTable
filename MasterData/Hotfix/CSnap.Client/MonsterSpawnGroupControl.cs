using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class MonsterSpawnGroupControl : MonoBehaviour
{
	public List<MonsterSpawnGroupData> StageSpawnPointList = new List<MonsterSpawnGroupData>();

	[Header("怪物刷新时间 每隔xx帧服务器帧会允许底下的重生点检测一遍是否可以创建怪物\n如果SpawnPoint配置了则走他们自己的帧率")]
	public uint refreshSecond;
}
