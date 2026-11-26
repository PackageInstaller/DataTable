using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class HomeProxy : SceneProxy, IProxyPrepare
{
	private bool m_IsOver;

	private int m_loadCount;

	private int m_loadedCount;

	protected override void OnCreate()
	{
		base.OnCreate();
	}

	public void PrepareProxy()
	{
		m_loadedCount = 0;
		m_loadedCount = 0;
		m_loadCount = AzurWorld.HomeMgr.InitHome();
	}

	public float GetPrepareProgress()
	{
		if (m_loadedCount >= m_loadCount)
		{
			return 1f;
		}
		m_loadedCount = AzurWorld.HomeMgr.GetLoadCount();
		return (float)m_loadedCount / (float)m_loadCount;
	}

	public bool ProxyPrepared()
	{
		return m_loadedCount >= m_loadCount;
	}

	protected override void OnDispose(VarList varList)
	{
		base.OnDispose(varList);
		AzurWorld.HomeMgr.ExitHome();
		m_IsOver = false;
	}

	protected override void OnStart()
	{
		base.OnStart();
		AzurWorld.HomeMgr.EnterHome();
	}

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
	}
}
