using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public abstract class BattleStateBase
{
	protected BattleStateMachine m_stateMachine;

	protected BattleStateLoader m_loader;

	protected BattleBase m_battleInstance;

	protected BattleEventListener m_listener;

	private Action<BattleStateBase> m_actionOnLoadEnd;

	private Action<BattleStateBase> m_actionOnUnloadEnd;

	public abstract EBattleStateType battleStateType { get; }

	public bool IsStateMachinePaused => m_stateMachine.IsPaused;

	public bool isStarted => m_loader.loadState != BattleStateLoader.ELoadState.None;

	public bool isRunning => m_loader.loadState == BattleStateLoader.ELoadState.LoadEnd;

	public bool isLoadingOrUnloading
	{
		get
		{
			if (m_loader.loadState != BattleStateLoader.ELoadState.LoadStart)
			{
				return m_loader.loadState == BattleStateLoader.ELoadState.UnloadStart;
			}
			return true;
		}
	}

	protected virtual bool needShowLoadViewOnExit => true;

	public ConfigDataBattleSceneInfo battleSceneConfig
	{
		get
		{
			if (battleInstance == null)
			{
				return null;
			}
			return battleInstance._0024ied();
		}
	}

	public BattleStateMachine stateMachine => m_stateMachine;

	public BattleBase battleInstance => m_battleInstance;

	public virtual bool isBusy => isLoadingOrUnloading;

	public void Init(BattleStateMachine p1)
	{
		m_stateMachine = p1;
		m_loader = CreateLoader();
		m_loader.Init(this);
		OnInit();
		RegisterListener();
	}

	public void Uninit()
	{
		m_listener = null;
		m_loader.Uninit();
		UnregisterListener();
		OnUninit();
	}

	public void Tick(float p1)
	{
		OnTick(p1);
	}

	public void Reset()
	{
		m_loader.Reset();
		OnReset();
	}

	public void SetBattle(BattleBase p1, BattleEventListener p2)
	{
		m_battleInstance = p1;
		OnSetBattle();
		m_listener = p2;
		if (m_listener != null)
		{
			OnSetListener();
		}
	}

	public void Enter(object[] p1, Action<BattleStateBase> p2)
	{
		m_actionOnLoadEnd = p2;
		OnEnter(p1);
		m_loader.StartLoad(p1, OnLoadEnd);
		OnPostEnter(p1);
	}

	public void Exit(object[] p1, Action<BattleStateBase> p2)
	{
		m_actionOnUnloadEnd = p2;
		OnExit(p1);
		if (needShowLoadViewOnExit && !BattleLocalManager.Instance.IsReplaying)
		{
			Action p3 = () =>
			{
				m_loader.StartUnload(p1, OnUnloadEnd);
			};
			LoadingUITask.StartLoadingUITask(LoadingType.Black, p3);
		}
		else
		{
			m_loader.StartUnload(p1, OnUnloadEnd);
		}
		OnPostExit(p1);
	}

	protected virtual void OnLoadEnd()
	{
		if ((battleSceneConfig == null || !battleSceneConfig._0024dvb()) && !Singleton<BattleManager>.Instance.needResultAfterPostStart)
		{
			LoadingUITask.StopLoadingUITask(OnLoadingViewCloseEnd);
		}
		else
		{
			OnLoadingViewCloseEnd();
		}
		NotifyOnLoadEnd();
	}

	protected virtual void OnUnloadEnd()
	{
		NotifyOnUnoadEnd();
	}

	protected void NotifyOnLoadEnd()
	{
		if (m_actionOnLoadEnd != null)
		{
			m_actionOnLoadEnd(this);
		}
	}

	protected void NotifyOnUnoadEnd()
	{
		if (m_actionOnUnloadEnd != null)
		{
			m_actionOnUnloadEnd(this);
		}
	}

	protected abstract BattleStateLoader CreateLoader();

	protected virtual void OnEnter(object[] p1)
	{
	}

	protected virtual void OnPostEnter(object[] p1)
	{
	}

	protected virtual void OnExit(object[] p1)
	{
	}

	protected virtual void OnPostExit(object[] p1)
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnUninit()
	{
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void OnSetListener()
	{
	}

	protected virtual void OnSetBattle()
	{
	}

	protected virtual void OnTick(float p1)
	{
	}

	protected virtual void RegisterListener()
	{
	}

	protected virtual void UnregisterListener()
	{
	}

	protected virtual void OnLoadingViewCloseEnd()
	{
	}
}
