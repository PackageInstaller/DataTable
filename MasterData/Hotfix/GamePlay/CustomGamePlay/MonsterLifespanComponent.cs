using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class MonsterLifespanComponent : BaseComponent
{
	public Queue<MonsterSpawnInfo> WaitingSpawnStandaloneEntity = new Queue<MonsterSpawnInfo>();

	public Queue<uint> WaitingDeSpawnStandaloneEntity = new Queue<uint>();

	public Queue<MonsterSpawnInfo> WaitingSpawnEntity = new Queue<MonsterSpawnInfo>();

	public Queue<MonsterSpawnInfo> WaitingSpawnAtFrameEntity = new Queue<MonsterSpawnInfo>();

	public Queue<uint> WaitingDeSpawnEntity = new Queue<uint>();

	public Dictionary<string, List<int>> MonsterExtraPassiveSkillList = new Dictionary<string, List<int>>();

	public override void OnReset()
	{
		WaitingSpawnEntity.Clear();
		WaitingDeSpawnEntity.Clear();
		WaitingSpawnAtFrameEntity.Clear();
		WaitingSpawnStandaloneEntity.Clear();
		WaitingDeSpawnStandaloneEntity.Clear();
		MonsterExtraPassiveSkillList.Clear();
	}
}
