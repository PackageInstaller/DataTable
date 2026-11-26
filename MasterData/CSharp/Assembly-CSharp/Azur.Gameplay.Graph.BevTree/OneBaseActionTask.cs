using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

public abstract class OneBaseActionTask : ActionTask
{
	private bool m_IsSuccessEnd;

	protected sealed override string OnInit()
	{
		return OnInitialization();
	}

	protected sealed override void OnExecute()
	{
		OnReset();
		try
		{
			bool success = OnPlay();
			EndAction(success);
		}
		catch (Exception arg)
		{
			MJLog.LogError("节点名字：{0}，初始化异常:{1}", name, arg, ELogModule.Graph);
			EndAction(success: false);
		}
	}

	protected sealed override void OnStop(bool interrupted)
	{
		if (interrupted)
		{
			OnEnd(isSuccess: false);
			OnDestroy();
		}
		else
		{
			OnEnd(interrupted);
		}
		OnReset();
	}

	protected sealed override void OnUpdate()
	{
	}

	protected abstract bool OnPlay();

	protected virtual string OnInitialization()
	{
		return null;
	}

	protected virtual void OnEnd(bool isSuccess)
	{
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void OnDestroy()
	{
	}
}
