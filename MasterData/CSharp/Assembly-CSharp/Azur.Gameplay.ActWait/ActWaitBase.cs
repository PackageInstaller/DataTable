using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.ActWait;

public abstract class ActWaitBase : IWait
{
	protected bool m_NeedShow;

	protected Action m_onCallBack;

	protected ActWaitGroupData m_GroupData;

	public void Create()
	{
		OnCreate();
	}

	public virtual void OnInit(ActWaitGroupData initData = null)
	{
		m_GroupData = initData;
	}

	public virtual void OnRefresh(ActWaitGroupData refData = null)
	{
		m_GroupData = refData;
	}

	public void Start()
	{
		OnStart();
	}

	public virtual void RegisterComplete(Action callback)
	{
		m_onCallBack = callback;
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void OnPause()
	{
	}

	public virtual void OnResume()
	{
		m_NeedShow = false;
	}

	public virtual bool IsComplete()
	{
		return false;
	}

	public void Clear()
	{
		OnClear();
	}

	public void Destroy()
	{
		AzurWorld.actWaitMgr.GetActWaitHandle<ActWaitCacheHandle>(this).OnCacheData(m_GroupData);
		m_NeedShow = false;
		OnDestroy();
	}

	public abstract void OnCreate();

	public abstract void OnClear();

	public abstract void OnDestroy();

	public bool NeedShowEnd()
	{
		return m_NeedShow;
	}

	protected virtual void OnStart()
	{
	}
}
