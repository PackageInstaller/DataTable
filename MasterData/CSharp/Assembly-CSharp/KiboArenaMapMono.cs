using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using UnityEngine;

public class KiboArenaMapMono : MonoBehaviour
{
	[Rename("蓝方阵营玩家出生点")]
	[SerializeField]
	public Transform bluePlayerPos;

	[Rename("蓝方阵营奇波出生点")]
	[SerializeField]
	public Transform blueKiboPos;

	[Rename("红方阵营玩家出生点")]
	[SerializeField]
	public Transform redPlayerPos;

	[Rename("红方阵营奇波出生点")]
	[SerializeField]
	public Transform redKiboPos;

	[Rename("召唤区域中心分隔线1")]
	[SerializeField]
	public Transform middleLinePos1;

	[Rename("召唤区域中心分隔线2")]
	[SerializeField]
	public Transform middleLinePos2;

	[Rename("召唤区域根节点")]
	[SerializeField]
	public Transform summonArea;

	[Rename("召唤区域地形")]
	public KiBoSimpleTerrainMono kiboSimpleTerrain;
}
