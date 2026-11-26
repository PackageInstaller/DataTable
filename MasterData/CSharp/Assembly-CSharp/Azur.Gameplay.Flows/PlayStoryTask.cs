using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class PlayStoryTask : FlowTask
{
	private float _progress;

	protected override void OnStart()
	{
		_progress = 0f;
		_ = Time.realtimeSinceStartup;
		if (AzurWorld.TaskMgr.IsWaitPlayStory())
		{
			AzurWorld.TaskMgr.PlayStoryToStack();
		}
		else
		{
			_progress = 1f;
		}
	}

	protected override void OnUpdate()
	{
		if (_progress == 0f && !AzurWorld.TaskMgr.IsWaitPlayStory())
		{
			_progress = 1f;
		}
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return _progress;
	}

	public override bool IsTaskComplete()
	{
		return _progress >= 1f;
	}

	protected override void ResetTask()
	{
		_progress = 0f;
	}
}
