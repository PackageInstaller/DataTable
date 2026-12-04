namespace CustomGamePlay;

public sealed class LevelModuleDataImpl_NavMesh : LevelModuleDataImplBase
{
	public NavMeshLinkConfig NavMeshLinkConfig;

	protected override void OnInit()
	{
		base.OnInit();
		NavMeshLinkConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_NavMeshLink>(mWorld, mModuleType).NavMeshLinkConfig;
	}

	protected override void OnReset()
	{
		if (NavMeshLinkConfig != null)
		{
			if (NavMeshLinkConfig.m_NavMeshLinkConfig != null)
			{
				NavMeshLinkConfig.m_NavMeshLinkConfig.Clear();
			}
			NavMeshLinkConfig = null;
		}
		base.OnReset();
	}
}
