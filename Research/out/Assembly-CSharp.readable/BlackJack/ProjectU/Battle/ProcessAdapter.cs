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
		BattleResourcePlan p = new BattleResourcePlan(GetType().Name);
		BindResourcePlan(p);
		CollectStaticResources(p);
		Singleton<BattleResourceScheduler>.Instance.Prefetch(p);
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
				ProcessClip p = OnGetClip();
				sequenceProcessClip.Add(p);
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

	internal virtual void BindResourcePlan(BattleResourcePlan p1)
	{
		m_resourcePlan = p1;
	}

	internal virtual void CollectStaticResources(BattleResourcePlan p1)
	{
		OnCollectStaticResources(p1);
	}

	protected virtual void OnCollectStaticResources(BattleResourcePlan p1)
	{
	}

	protected virtual void OnCollectRuntimeResources(BattleResourcePlan p1)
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

	public ActionProcess GetProcessByTrigerByProcessId(List<ActionProcess> p1, int p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i).m_trigerByProcessId == p2)
			{
				return p1.get_Item(i);
			}
		}
		return null;
	}

	public bool HasParentOf(ProcessType p1)
	{
		return GetParentOf(p1) != null;
	}

	public WrapProcessAdapter GetParentOf(ProcessType p1)
	{
		for (WrapProcessAdapter wrapProcessAdapter = parent; wrapProcessAdapter != null; wrapProcessAdapter = wrapProcessAdapter.parent)
		{
			if (wrapProcessAdapter.openType == p1)
			{
				return wrapProcessAdapter;
			}
		}
		return null;
	}

	public virtual void SendAllProcessEnd()
	{
	}

	protected void SendProcessEnd(ActionProcess p1)
	{
		if (p1 is IActionProcessPretend actionProcessPretend)
		{
			p1 = actionProcessPretend.real;
		}
		battleInstance._0024YWA(p1);
	}

	protected ProcessClip GetCallbackClip(Action p1)
	{
		CallbackProcessClip callbackProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CallbackProcessClip>();
		callbackProcessClip.action = p1;
		return callbackProcessClip;
	}

	protected bool CheckProcessOwnerId(ActionProcess p1, int p2)
	{
		if (p1 != null && p1.m_owner != null)
		{
			return p1.m_owner._0024wgC() == p2;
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

	public virtual void TransferActionProcessByProcessType(ProcessType p1, List<ActionProcess> p2, bool p3 = false, bool p4 = false)
	{
	}

	public virtual ActionProcess FindActionProcessByProcessType(ProcessType p1)
	{
		return null;
	}

	public virtual ActionProcess FindActionProcess(ProcessType p1, int p2)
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
