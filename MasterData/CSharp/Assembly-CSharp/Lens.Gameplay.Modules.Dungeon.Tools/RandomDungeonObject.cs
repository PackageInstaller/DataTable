using UnityEngine;

namespace Lens.Gameplay.Modules.Dungeon.Tools;

public class RandomDungeonObject : MonoBehaviour
{
	public GameObject prefab;

	public int selectIndex;

	public int configId;

	public int dungeonId;

	public bool isRoad = true;

	public int roadIndex;

	public int road;

	public int bossRoomDir;

	public int end;
}
