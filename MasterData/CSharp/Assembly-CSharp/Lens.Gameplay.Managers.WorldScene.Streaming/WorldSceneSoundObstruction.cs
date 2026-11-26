namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class WorldSceneSoundObstruction : BaseCacheData<WorldSceneSoundObstruction>
{
	private int m_referenceCount;

	private string m_sceneName;

	private string m_platformName;

	private SoundObstructionData m_obstructionData;

	private bool m_initialize;

	private long m_loadId;

	private SoundRuntimeContext m_context;

	public void SetData(string sceneName, string platformName, int hashId, SoundRuntimeContext context)
	{
		m_initialize = false;
		m_sceneName = sceneName;
		m_platformName = platformName;
		m_context = context;
		m_loadId = 0L;
		m_referenceCount = 1;
		if (m_context.TryGetObstructionByHash(hashId, out var obstruction))
		{
			m_loadId = WorldSceneManager.AddLayeredPosition(obstruction.position, obstruction.layerMask);
		}
	}

	public void AddReference()
	{
		m_referenceCount++;
	}

	public bool RemoveReference()
	{
		m_referenceCount--;
		if (m_referenceCount == 0)
		{
			Dispose();
			return true;
		}
		return false;
	}

	public void Dispose()
	{
		if (m_loadId > 0)
		{
			WorldSceneManager.RemoveLayeredPosition(m_loadId);
		}
		m_loadId = 0L;
		m_sceneName = string.Empty;
		m_platformName = string.Empty;
		m_initialize = false;
		m_referenceCount = 0;
		version++;
	}
}
