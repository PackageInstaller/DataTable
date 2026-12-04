using CSnap.Core;
using CustomGamePlay;
using cfg;
using cfg.common;

namespace com.csnap.framework.Vehicle;

[Game]
[DontSerialize]
public class VehicleModeDataComponent : BaseComponent
{
	public int InstanceId = -1;

	public VehicleInstace InstanceXls;

	public void Init(World world, int _instanceId)
	{
		InstanceId = _instanceId;
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		InstanceXls = tables.TbVehicleInstance.Get(_instanceId);
	}

	public override void OnReset()
	{
		InstanceId = -1;
		InstanceXls = null;
	}
}
