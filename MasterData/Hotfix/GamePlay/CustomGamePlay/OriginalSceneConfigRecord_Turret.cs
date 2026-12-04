namespace CustomGamePlay;

public class OriginalSceneConfigRecord_Turret : OriginalSceneConfigBase
{
	private TurretSpawnConfig mConfig;

	public TurretSpawnConfig Config => mConfig;

	public void Init(TurretSpawnConfig _cfg)
	{
		mConfig = _cfg;
	}

	public void Clear()
	{
		mConfig = null;
	}
}
