using System;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Lens;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

public class GameMgrsInitTask : FlowTask
{
	private bool _inited;

	protected override void OnStart()
	{
		try
		{
			GameStartNew.Instance.InitWhenEnterAzurWorld();
			WorldProxy.GetInstance().Initialize();
			AzurWorld.Instance.CreateWorld();
			_inited = true;
		}
		catch (Exception ex)
		{
			ErrorCode(EClientErrorCode.GameMgrsInitFailed, TDWordsTable.Get("tasks_game_manager_init_error", ex.Message), _pause: true);
			throw;
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return 0f;
	}

	public override bool IsTaskComplete()
	{
		return _inited;
	}

	protected override void ResetTask()
	{
		_inited = false;
	}
}
