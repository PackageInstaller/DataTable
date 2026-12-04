using CSnap.Client;
using CSnap.Core;

namespace CSnap.UIFramework;

public abstract class ABattlePanelController : APanelController, IHUDUpdateWithWorld, IUIBattleWaitEntityActor
{
	private bool _isECSWorldInited;

	protected World m_UIBattleWorld;

	public uint WaitEntityID { get; set; }

	public bool IsECSWorldInited
	{
		get
		{
			return _isECSWorldInited;
		}
		set
		{
			_isECSWorldInited = value;
		}
	}

	protected virtual bool ExecuteWhenDisconnected => true;

	public string GetScreenID => ScreenId;

	public bool isOpenAndWaitECSInited { get; set; }

	public bool isCanUpdateAfterECSInited { get; set; }

	protected virtual bool ExecuteInOBMode => true;

	protected virtual bool ExecuteWaitECSOver => false;

	protected virtual bool CanOpenInOBMode => true;

	public void Add2ECSInited()
	{
		UiFrame.AddECSBattleUI(this);
	}

	public void Remove2ECSInited()
	{
		UiFrame.RemoveECSBattleUI(this);
	}

	public virtual void OnBattleUIShutDown()
	{
	}

	public virtual void OnBattleUIDisconnect()
	{
	}

	public virtual void OnBattleUIReconnectSuccess()
	{
	}

	public virtual void OnBattleUIConnected()
	{
	}

	public void OnECSWorldCompletedChanged(bool isInited)
	{
		IsECSWorldInited = isInited;
		CheckOrTriggerDelayOpen();
	}

	private void CheckOrTriggerDelayOpen()
	{
		if (IsECSWorldInited && isOpenAndWaitECSInited)
		{
			OnBattleDelayOpen();
			isCanUpdateAfterECSInited = true;
			isOpenAndWaitECSInited = false;
		}
	}

	protected virtual void OnBattleDelayOpen()
	{
	}

	protected override void OnInit()
	{
		base.OnInit();
		SetWorld(MonoSingleton<UIViewManager>.Instance.GetWorld());
	}

	protected override void OnOpen()
	{
		isOpenAndWaitECSInited = true;
		if (m_UIBattleWorld == null)
		{
			SetWorld(MonoSingleton<UIViewManager>.Instance.GetWorld());
		}
		OnBattleScreenRegister(this);
		CheckOrTriggerDelayOpen();
		base.OnOpen();
	}

	protected override void OnClose()
	{
		OnBattleScreenUnRegister(this);
		Remove2ECSInited();
		base.OnClose();
		WaitEntityID = 0u;
		isOpenAndWaitECSInited = false;
		isCanUpdateAfterECSInited = false;
		m_UIBattleWorld = null;
	}

	protected void SetWorld(World world)
	{
		if (world != null && m_UIBattleWorld == null)
		{
			m_UIBattleWorld = world;
		}
	}

	protected sealed override void OnUpdate()
	{
		if (CheckCanUpdate())
		{
			base.OnUpdate();
			OnBattleUpdate();
		}
	}

	protected sealed override void OnLateUpdate()
	{
		if (CheckCanUpdate())
		{
			base.OnLateUpdate();
			OnBattleLateUpdate();
		}
	}

	protected sealed override void OnFixedUpdate()
	{
		if (CheckCanUpdate())
		{
			base.OnFixedUpdate();
			OnBattleFixedUpdate();
		}
	}

	protected virtual void OnBattleUpdate()
	{
	}

	protected virtual void OnBattleLateUpdate()
	{
	}

	protected virtual void OnBattleFixedUpdate()
	{
	}

	internal bool CheckExecuteWhenDisconnected()
	{
		if (m_UIBattleWorld == null)
		{
			return false;
		}
		if (m_UIBattleWorld.IsRunningClient())
		{
			if (m_UIBattleWorld.GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState != EConnectionState.Connected)
			{
				return ExecuteWhenDisconnected;
			}
			return true;
		}
		return true;
	}

	protected override bool CheckCanOpen()
	{
		if (m_UIBattleWorld == null)
		{
			SetWorld(MonoSingleton<UIViewManager>.Instance.GetWorld());
		}
		if (m_UIBattleWorld == null)
		{
			return false;
		}
		if (!CanOpenInOBMode && m_UIBattleWorld.IsOBMode)
		{
			return false;
		}
		return true;
	}

	protected bool CheckCanUpdate()
	{
		if (m_UIBattleWorld == null)
		{
			return false;
		}
		if (!CheckExecuteWhenDisconnected())
		{
			return false;
		}
		if (!ExecuteInOBMode && m_UIBattleWorld.IsOBMode)
		{
			return false;
		}
		if (ExecuteWaitECSOver && !isCanUpdateAfterECSInited)
		{
			return false;
		}
		return true;
	}
}
