using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Flows;

public class ClearSceneTask : FlowTask
{
	private sbyte m_UnloadWaitFrame;

	private bool m_Cleared;

	private float m_Progress;

	protected override void OnStart()
	{
		AzurWorld.SceneLayerMgr?.ClearCurrentScene();
		if (!string.IsNullOrEmpty(WorldSceneManager.currrentSceneName))
		{
			LoadSceneTaskArgs runningArgs = GetRunningArgs<LoadSceneTaskArgs>();
			if (runningArgs != null)
			{
				string str = ((!string.IsNullOrEmpty(runningArgs.sceneName)) ? runningArgs.sceneName : TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(runningArgs.worldId).artScene);
				if (str.MEquals(WorldSceneManager.currrentSceneName))
				{
					m_UnloadWaitFrame = -1;
					m_Cleared = true;
					return;
				}
			}
			m_Cleared = false;
			m_UnloadWaitFrame = (sbyte)((!Macro.isLoadingSceneBlockFrames || !Macro.isLoadingSceneBlockFrames_59) ? 1 : 0);
		}
		else
		{
			m_UnloadWaitFrame = -1;
			m_Cleared = true;
		}
	}

	protected override void OnUpdate()
	{
		if (m_UnloadWaitFrame > 0)
		{
			m_UnloadWaitFrame--;
		}
		else if (m_UnloadWaitFrame == 0)
		{
			m_UnloadWaitFrame = -1;
			WorldSceneManager.Clear(OnClear);
		}
	}

	private void OnClear(float progress)
	{
		m_Progress = progress;
		if (progress >= 1f)
		{
			m_Cleared = true;
		}
	}

	public override float GetTaskProgress()
	{
		return m_Progress;
	}

	public override bool IsTaskComplete()
	{
		return m_Cleared;
	}

	protected override void ResetTask()
	{
		m_Progress = 0f;
		m_Cleared = false;
		m_UnloadWaitFrame = 0;
	}

	protected override void OnEnd()
	{
	}
}
