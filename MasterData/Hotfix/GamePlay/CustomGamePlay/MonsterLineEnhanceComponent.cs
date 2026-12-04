using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class MonsterLineEnhanceComponent : BaseComponent
{
	[DontSerialize]
	private MonsterLineEnhanceComponent_monsterLineNextEnhanceBuff_OnRepNotify _OnRep_monsterLineNextEnhanceBuff;

	[ValueChangeNotify]
	public VersionList<MonsterLineNextEnhanceBuff> monsterLineNextEnhanceBuff = new VersionList<MonsterLineNextEnhanceBuff>();

	[DontSerialize]
	public Dictionary<ETeam, Dictionary<int, int>> monsterLineNextEnhanceAttr = new Dictionary<ETeam, Dictionary<int, int>>();

	[DontSerialize]
	public Dictionary<ETeam, Dictionary<int, MonsterLineEnhanceBuffData>> SortedData = new Dictionary<ETeam, Dictionary<int, MonsterLineEnhanceBuffData>>();

	[DontSerialize]
	public Dictionary<ETeam, uint> enhanceInterval = new Dictionary<ETeam, uint>();

	public MonsterLineEnhanceComponent_monsterLineNextEnhanceBuff_OnRepNotify OnRep_monsterLineNextEnhanceBuff
	{
		get
		{
			if (_OnRep_monsterLineNextEnhanceBuff == null)
			{
				_OnRep_monsterLineNextEnhanceBuff = new MonsterLineEnhanceComponent_monsterLineNextEnhanceBuff_OnRepNotify();
			}
			return _OnRep_monsterLineNextEnhanceBuff;
		}
	}

	public bool Has_OnRep_monsterLineNextEnhanceBuff => _OnRep_monsterLineNextEnhanceBuff != null;

	public void SetAndSimulateOnRepmonsterLineNextEnhanceBuff(World world, VersionList<MonsterLineNextEnhanceBuff> newValue)
	{
		OnRep_monsterLineNextEnhanceBuff.SaveOldValueParam(monsterLineNextEnhanceBuff);
		OnRep_monsterLineNextEnhanceBuff.SaveNewValueParam(newValue);
		monsterLineNextEnhanceBuff = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_monsterLineNextEnhanceBuff);
	}

	protected override void OnPartialReset()
	{
		_OnRep_monsterLineNextEnhanceBuff?.Reset();
	}

	public override void OnReset()
	{
		monsterLineNextEnhanceBuff.Clear();
		monsterLineNextEnhanceAttr.Clear();
		SortedData.Clear();
		enhanceInterval.Clear();
	}
}
