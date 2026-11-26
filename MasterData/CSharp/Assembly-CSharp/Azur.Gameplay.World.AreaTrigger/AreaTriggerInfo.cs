using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.AreaTrigger;

public class AreaTriggerInfo
{
	public int worldMapId;

	public int targetEntityId;

	public int ownerEntityId;

	public int areaTriggerCfgId;

	private CommonActionExecutor m_actionExecutor;

	public void CheckUpdate(float dt)
	{
		if (m_actionExecutor != null && m_actionExecutor.IsRunning())
		{
			m_actionExecutor.Update(dt);
		}
	}

	public void CreateExecutor(int targetEntityId, List<CommonActionDataBase> actionList, AreaUnitDiffState diffState, bool isPlayerChangeFire, IAreaTriggerSoundRef soundRef = null)
	{
		if (actionList == null || actionList.Count <= 0)
		{
			return;
		}
		if (m_actionExecutor == null)
		{
			m_actionExecutor = PoolManager.Instance.FastGet<CommonActionExecutor>();
		}
		else
		{
			m_actionExecutor.Stop();
		}
		foreach (CommonActionDataBase action in actionList)
		{
			m_actionExecutor.Init(action);
		}
		m_actionExecutor.SetBlackBoard("entityIdTarget", targetEntityId);
		m_actionExecutor.SetBlackBoard("entityIdTrigger", ownerEntityId);
		m_actionExecutor.SetBlackBoard("worldMapId", worldMapId);
		m_actionExecutor.SetBlackBoard("areaTriggerDiffState", (int)diffState);
		if (soundRef != null)
		{
			m_actionExecutor.SetBlackBoard("areaTriggerSoundRef", soundRef);
		}
		this.targetEntityId = ((diffState == AreaUnitDiffState.In) ? targetEntityId : (-1));
		m_actionExecutor.Start();
	}

	private void ReleaseExecutor()
	{
		if (m_actionExecutor != null)
		{
			m_actionExecutor.Dispose();
			PoolManager.Instance.FastRecycle(m_actionExecutor);
			m_actionExecutor = null;
		}
	}

	public void OnReset()
	{
		worldMapId = -1;
		targetEntityId = -1;
		ownerEntityId = -1;
		ReleaseExecutor();
	}
}
