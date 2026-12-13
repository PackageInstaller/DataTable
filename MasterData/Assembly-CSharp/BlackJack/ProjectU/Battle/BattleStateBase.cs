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
			return battleInstance._0024gdd();
		}
	}

	public BattleStateMachine stateMachine => m_stateMachine;

	public BattleBase battleInstance => m_battleInstance;

	public virtual bool isBusy => isLoadingOrUnloading;

	public void Init(BattleStateMachine _1)
	{
		m_stateMachine = _1;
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

	public void Tick(float _1)
	{
		OnTick(_1);
	}

	public void Reset()
	{
		m_loader.Reset();
		OnReset();
	}

	public void SetBattle(BattleBase _1, BattleEventListener _1)
	{
		m_battleInstance = _1;
		OnSetBattle();
		m_listener = _1;
		if (m_listener != null)
		{
			OnSetListener();
		}
	}

	public void Enter(object[] _1, Action<BattleStateBase> _1)
	{
		m_actionOnLoadEnd = _1;
		OnEnter(_1);
		m_loader.StartLoad(_1, OnLoadEnd);
		OnPostEnter(_1);
	}

	public void Exit(object[] _1, Action<BattleStateBase> _1)
	{
		m_actionOnUnloadEnd = _1;
		OnExit(_1);
		if (needShowLoadViewOnExit && !BattleLocalManager.Instance.IsReplaying)
		{
			Action action = () =>
			{
				m_loader.StartUnload(_1, OnUnloadEnd);
			};
			LoadingUITask.StartLoadingUITask(LoadingType.Black, action);
		}
		else
		{
			m_loader.StartUnload(_1, OnUnloadEnd);
		}
		OnPostExit(_1);
	}

	protected virtual void OnLoadEnd()
	{
		if ((battleSceneConfig == null || !battleSceneConfig._0024Vub()) && !Singleton<BattleManager>.Instance.needResultAfterPostStart)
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

	protected virtual void OnEnter(object[] _1)
	{
	}

	protected virtual void OnPostEnter(object[] _1)
	{
	}

	protected virtual void OnExit(object[] _1)
	{
	}

	protected virtual void OnPostExit(object[] _1)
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

	protected virtual void OnTick(float _1)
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
