using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public abstract class ProcessAdapter : ClassPoolObj
{
	public WrapProcessAdapter parent;

	public Action<ProcessAdapter> actionOnFinished;

	public BattleBase battleInstance;

	protected BattleResourcePlan m_resourcePlan;

	public bool needForceInstant;

	public BattleResourcePlan resourcePlan => m_resourcePlan;

	public void PrefetchResources()
	{
		BattleResourcePlan battleResourcePlan = new BattleResourcePlan(GetType().Name);
		BindResourcePlan(battleResourcePlan);
		CollectStaticResources(battleResourcePlan);
		Singleton<BattleResourceScheduler>.Instance.Prefetch(battleResourcePlan);
	}

	public ProcessClip GetClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		if (needForceInstant)
		{
			sequenceProcessClip.needForceInstant = true;
		}
		if (!BattleStaticVar.onlySendProcess)
		{
			OnPrepareGetClip();
			if (CheckInit())
			{
				ProcessClip processClip = OnGetClip();
				sequenceProcessClip.Add(processClip);
				sequenceProcessClip.Add(ExecuteDeadActorProcessClip.Create());
			}
		}
		sequenceProcessClip.Add(GetCallbackClip(CallbackClipAction));
		return sequenceProcessClip;
	}

	private void CallbackClipAction()
	{
		SendAllProcessEnd();
		if (actionOnFinished != null)
		{
			Action<ProcessAdapter> action = actionOnFinished;
			actionOnFinished = null;
			action(this);
		}
	}

	protected virtual void OnPrepareGetClip()
	{
	}

	internal virtual void BindResourcePlan(BattleResourcePlan _1)
	{
		m_resourcePlan = _1;
	}

	internal virtual void CollectStaticResources(BattleResourcePlan _1)
	{
		OnCollectStaticResources(_1);
	}

	protected virtual void OnCollectStaticResources(BattleResourcePlan _1)
	{
	}

	protected virtual void OnCollectRuntimeResources(BattleResourcePlan _1)
	{
	}

	protected virtual bool CheckInit()
	{
		return true;
	}

	protected virtual ProcessClip OnGetClip()
	{
		return null;
	}

	public ActionProcess GetProcessByTrigerByProcessId(List<ActionProcess> _1, int _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i).m_trigerByProcessId == _1)
			{
				return _1.get_Item(i);
			}
		}
		return null;
	}

	public bool HasParentOf(ProcessType _1)
	{
		return GetParentOf(_1) != null;
	}

	public WrapProcessAdapter GetParentOf(ProcessType _1)
	{
		for (WrapProcessAdapter wrapProcessAdapter = parent; wrapProcessAdapter != null; wrapProcessAdapter = wrapProcessAdapter.parent)
		{
			if (wrapProcessAdapter.openType == _1)
			{
				return wrapProcessAdapter;
			}
		}
		return null;
	}

	public virtual void SendAllProcessEnd()
	{
	}

	protected void SendProcessEnd(ActionProcess _1)
	{
		if (_1 is IActionProcessPretend actionProcessPretend)
		{
			_1 = actionProcessPretend.real;
		}
		battleInstance._0024dWA(_1);
	}

	protected ProcessClip GetCallbackClip(Action _1)
	{
		CallbackProcessClip callbackProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CallbackProcessClip>();
		callbackProcessClip.action = _1;
		return callbackProcessClip;
	}

	protected bool CheckProcessOwnerId(ActionProcess _1, int _1)
	{
		if (_1 != null && _1.m_owner != null)
		{
			return _1.m_owner._0024EbC() == _1;
		}
		return false;
	}

	public ProcessAdapter GetRootParent()
	{
		ProcessAdapter processAdapter = this;
		while (processAdapter.parent != null)
		{
			processAdapter = processAdapter.parent;
		}
		return processAdapter;
	}

	public virtual void TransferActionProcessByProcessType(ProcessType _1, List<ActionProcess> _1, bool _1 = false, bool _1 = false)
	{
	}

	public virtual ActionProcess FindActionProcessByProcessType(ProcessType _1)
	{
		return null;
	}

	public virtual ActionProcess FindActionProcess(ProcessType _1, int _1)
	{
		return null;
	}

	public abstract T FindActionProcess<T>() where T : ActionProcess;

	public override void OnRelease()
	{
		needForceInstant = false;
		parent = null;
		m_resourcePlan = null;
		base.OnRelease();
	}
}
