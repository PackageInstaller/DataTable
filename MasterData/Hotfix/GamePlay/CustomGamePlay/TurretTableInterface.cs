using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class TurretTableInterface : IConfig
{
	private World _world;

	private IPbConfigService PbConfigService;

	private TbTurret _turretXlsl;

	public void Init(World world)
	{
		_world = world;
		PbConfigService = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		_turretXlsl = PbConfigService.GetTables().TbTurret;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
		_world = null;
		PbConfigService = null;
	}

	public Turret GetTurretConfig(int uniqueID)
	{
		return _turretXlsl.Get(uniqueID);
	}
}
