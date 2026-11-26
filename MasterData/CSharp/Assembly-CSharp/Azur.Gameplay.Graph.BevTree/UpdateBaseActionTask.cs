using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

public abstract class UpdateBaseActionTask : ActionTask
{
	public enum EStartStatus
	{
		Running,
		Success,
		Failure
	}

	[Name("最大等待时间", 999)]
	public float maxWaitTime = -1f;

	protected sealed override string OnInit()
	{
		return OnInitialization();
	}

	protected sealed override void OnExecute()
	{
		OnReset();
		try
		{
			EStartStatus eStartStatus = OnStart();
			switch (eStartStatus)
			{
			case EStartStatus.Failure:
				EndAction(success: false);
				break;
			case EStartStatus.Running:
				return;
			}
			if (eStartStatus == EStartStatus.Success)
			{
				EndAction(success: true);
			}
		}
		catch (Exception arg)
		{
			MJLog.LogError("节点名字：{0}，执行异常:{1}", name, arg, ELogModule.Graph);
			EndAction(success: false);
		}
	}

	protected sealed override void OnUpdate()
	{
		if (maxWaitTime > 0f && elapsedTime >= maxWaitTime)
		{
			EndAction(success: false);
			return;
		}
		try
		{
			if (!OnPlay())
			{
				EndAction(success: false);
			}
		}
		catch (Exception arg)
		{
			MJLog.LogError("节点名字：{0}，执行异常:{1}", name, arg, ELogModule.Graph);
			EndAction(success: false);
		}
	}

	protected sealed override void OnStop(bool interrupted)
	{
		OnEnd(interrupted);
		OnReset();
	}

	protected void OnEndPlay(bool success = true)
	{
		EndAction(success);
	}

	protected abstract bool OnPlay();

	protected virtual string OnInitialization()
	{
		return null;
	}

	protected virtual EStartStatus OnStart()
	{
		return EStartStatus.Running;
	}

	protected virtual void OnEnd(bool interrupted)
	{
	}

	protected virtual void OnReset()
	{
	}
}
