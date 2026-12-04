using CSnap.Core;
using cfg;
using cfg.common;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class DriftPlatformModeDataComponent : BaseComponent
{
	public int InstanceId = -1;

	public DriftPlatformInstance InsranceXls;

	public void Init(World _world, int _insranceId)
	{
		InstanceId = _insranceId;
		Tables tables = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		InsranceXls = tables.TbDriftPlatformInstance.Get(_insranceId);
	}

	public override void OnReset()
	{
		InstanceId = -1;
		InsranceXls = null;
	}
}
