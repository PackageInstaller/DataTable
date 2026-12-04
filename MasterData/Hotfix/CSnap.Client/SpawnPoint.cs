using CustomGamePlay;
using UnityEngine;

[ExecuteInEditMode]
public class SpawnPoint : MonoBehaviour
{
	[Header("怪物组ID")]
	public int monsterGroupID;

	[Header("怪物组类别ID")]
	public int monsterGroupTypeID;

	[Header("PVE怪物pveStage LevelType随机")]
	public EditLevelType monsterLevelType;

	[Header("刷怪范围，配置圆形半径")]
	public float spawnRange;

	[Header("怪物巡逻线ID")]
	public int patrolLineID;

	[Header("仇恨继承状态")]
	public bool bHatredInherit;

	[Header("是否是动态刷怪点")]
	public bool bStaticSpawnPoint;

	[Header("嘲讽倍率(怪物的基础仇恨值的比率) 更容易进入强锁状态")]
	public int TauntMultiplier = 1;

	private int segments = 360;

	private Color circleColor = Color.red;

	[HideInInspector]
	public int MonsSpawnPointID;

	[Header("怪物的感官类型")]
	[EnumMulti]
	public PerceptionSourceType PerceptionType = (PerceptionSourceType)14;

	[Header("怪物队伍")]
	public ETeam team;

	public ECamp camp;

	private string spawnType;

	private string enemyType;

	private string splineID;
}
