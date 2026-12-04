namespace CustomGamePlay;

public class OriginalSceneConfigRecord_NavMeshLink : OriginalSceneConfigBase
{
	private NavMeshLinkConfig mNavMeshLinkConfig;

	public NavMeshLinkConfig NavMeshLinkConfig => mNavMeshLinkConfig;

	public void Init(NavMeshLinkConfig _config)
	{
		mNavMeshLinkConfig = _config;
	}

	public void Clear()
	{
		mNavMeshLinkConfig = null;
	}
}
