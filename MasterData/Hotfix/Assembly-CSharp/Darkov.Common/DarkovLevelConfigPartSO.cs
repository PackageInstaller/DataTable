using UnityEngine;

namespace Darkov.Common;

[CreateAssetMenu(fileName = "DarkovLevelConfigPart", menuName = "Darkov/Level Config Part")]
public class DarkovLevelConfigPartSO : ScriptableObject
{
	public string partName;

	public string owner;

	[TextArea(2, 5)]
	public string description;

	public DarkovIdRange idRange = new DarkovIdRange();

	public DarkovMonsterSpawnConfig monsterSpawn = new DarkovMonsterSpawnConfig();

	public DarkovInteractiveObjectConfig interactiveObjects = new DarkovInteractiveObjectConfig();

	public DarkovNpcConfig npcs = new DarkovNpcConfig();

	public DarkovInterestPointManagerConfig interestPointManagers = new DarkovInterestPointManagerConfig();
}
