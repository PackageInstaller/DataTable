using CSnap.Core;
using cfg;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class InteractModelDataComponent : BaseComponent
{
	public int InstanceId = -1;

	public InteractInstance InstanceXls;

	public MonsterProperty PropXls;

	public StrongHoldInstance StrongHoldInstanceXls;

	public void Init(World _world, int _instanceId, int _subInstanceId)
	{
		InstanceId = _instanceId;
		Tables tables = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		InstanceXls = tables.TbInteractInstance.Get(_instanceId);
		PropXls = tables.TbMonsterProperty.Get(InstanceXls.PropId);
		if (10 == InstanceXls.SubType)
		{
			StrongHoldInstanceXls = tables.TbStrongHoldInstance.Get(_subInstanceId);
		}
	}

	public override void OnReset()
	{
		InstanceId = -1;
		InstanceXls = null;
		PropXls = null;
		StrongHoldInstanceXls = null;
	}
}
