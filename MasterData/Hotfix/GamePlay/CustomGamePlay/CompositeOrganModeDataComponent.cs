using CSnap.Core;
using cfg;
using cfg.common;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class CompositeOrganModeDataComponent : BaseComponent
{
	public int InstanceId = -1;

	public CompositeOrganInstance InstanceXls;

	public void Init(World _world, int _instanceId)
	{
		InstanceId = _instanceId;
		Tables tables = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		InstanceXls = tables.TbCompositeOrganInstance.Get(_instanceId);
	}

	public override void OnReset()
	{
		InstanceId = -1;
		InstanceXls = null;
	}
}
