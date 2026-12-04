using CSnap.Core;

namespace CustomGamePlay;

public class TurretSpawnConfigInterface : IConfig
{
	private World _world;

	private TurretSpawnConfig turretSpawnConfig;

	public void Init(World world)
	{
		_world = world;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
		turretSpawnConfig = null;
	}

	public void SetTurretPointConfig(TurretSpawnConfig config)
	{
		turretSpawnConfig = config;
	}

	public TurretSpawnConfig GetTurretPointConfig()
	{
		return turretSpawnConfig;
	}
}
