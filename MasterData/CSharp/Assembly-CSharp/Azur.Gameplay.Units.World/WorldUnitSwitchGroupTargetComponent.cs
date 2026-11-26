using Azur.Gameplay.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class WorldUnitSwitchGroupTargetComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle
{
	private WorldUnit m_WorldUnit;

	private WorldUnitVirtualStateComponent m_VirtualStateComponent;

	private string m_SwitchGroupName;

	private string m_ControllerName = "1";

	private string m_OnStateName = "On";

	private string m_OffStateName = "Off";

	private bool m_LockAllSwitchAfterOn;

	private bool m_IsOn;

	private EWorldUnitSwitchGroupState m_GroupState;

	private bool m_HasPendingSwitchChange;

	public int WorldMapId => m_WorldUnit?.WorldMapId ?? 0;

	public ulong WorldUnitId => m_WorldUnit?.id ?? 0;

	public string SwitchGroupName => m_SwitchGroupName;

	public bool IsOn => m_IsOn;

	protected override void OnCreate()
	{
		m_WorldUnit = m_Target as WorldUnit;
		RegisterVirtualStateChangedListener();
	}

	protected override void OnDispose()
	{
		DeregisterVirtualStateChangedListener();
		m_WorldUnit = null;
		m_SwitchGroupName = string.Empty;
		m_ControllerName = "1";
		m_OnStateName = "On";
		m_OffStateName = "Off";
		m_LockAllSwitchAfterOn = false;
		m_IsOn = false;
		m_GroupState = EWorldUnitSwitchGroupState.Unknown;
		m_HasPendingSwitchChange = false;
	}

	public void Init(string switchGroupName)
	{
		Init(new WorldUnitSwitchTargetConfig(switchGroupName, isAnd: true, lockAllSwitchAfterOn: false, null, null, null));
	}

	public void Init(WorldUnitSwitchTargetConfig config)
	{
		m_SwitchGroupName = config.SwitchGroupName;
		m_ControllerName = config.ControllerName;
		m_OnStateName = config.OnStateName;
		m_OffStateName = config.OffStateName;
		m_LockAllSwitchAfterOn = config.LockAllSwitchAfterOn;
		RegisterVirtualStateChangedListener();
	}

	private void OnVirtualStateChanged(string controllerName, string previousState, string currentState, EWorldUnitVirtualStateChangeSource changeSource)
	{
		if (changeSource == EWorldUnitVirtualStateChangeSource.Gameplay && m_LockAllSwitchAfterOn && !(controllerName != m_ControllerName) && !(previousState != m_OnStateName) && !(currentState != m_OffStateName))
		{
			AzurWorld.WorldUnitGroupManager.ResetSwitchGroup(m_SwitchGroupName);
		}
	}

	public void SetSwitchState(EWorldUnitSwitchGroupState state, EWorldUnitSwitchGroupApplyReason reason)
	{
		if (state != EWorldUnitSwitchGroupState.Unknown)
		{
			bool flag = state != m_GroupState;
			m_GroupState = state;
			if (reason == EWorldUnitSwitchGroupApplyReason.SwitchChanged)
			{
				m_HasPendingSwitchChange = true;
			}
			if ((flag || reason == EWorldUnitSwitchGroupApplyReason.TargetRegistered) && TryApplySwitchState(reason, directly2End: false))
			{
				m_HasPendingSwitchChange = false;
			}
		}
	}

	public void OnServerDrivenVirtualStateApplied(bool isOn)
	{
		if (isOn != m_IsOn)
		{
			m_IsOn = isOn;
			NotifyEntitySwitchStateChange(m_IsOn);
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		RegisterVirtualStateChangedListener();
		EWorldUnitSwitchGroupApplyReason reason = (m_HasPendingSwitchChange ? EWorldUnitSwitchGroupApplyReason.SwitchChanged : EWorldUnitSwitchGroupApplyReason.InstanceRestore);
		if (TryApplySwitchState(reason, directly2End: true))
		{
			m_HasPendingSwitchChange = false;
		}
	}

	public void OnInstanceDestroy()
	{
	}

	private void RegisterVirtualStateChangedListener()
	{
		if (m_WorldUnit == null)
		{
			return;
		}
		WorldUnitVirtualStateComponent component = m_WorldUnit.GetComponent<WorldUnitVirtualStateComponent>();
		if (component != m_VirtualStateComponent)
		{
			DeregisterVirtualStateChangedListener();
			if (component != null)
			{
				m_VirtualStateComponent = component;
				m_VirtualStateComponent.EventOnVirtualStateChanged += OnVirtualStateChanged;
			}
		}
	}

	private void DeregisterVirtualStateChangedListener()
	{
		if (m_VirtualStateComponent != null)
		{
			m_VirtualStateComponent.EventOnVirtualStateChanged -= OnVirtualStateChanged;
			m_VirtualStateComponent = null;
		}
	}

	private bool TryApplySwitchState(EWorldUnitSwitchGroupApplyReason reason, bool directly2End)
	{
		if (m_WorldUnit == null)
		{
			return false;
		}
		WorldUnitVirtualStateComponent component = m_WorldUnit.GetComponent<WorldUnitVirtualStateComponent>();
		if (component == null || !component.HasVirtualStatesController(m_ControllerName))
		{
			return false;
		}
		string virtualState = component.GetVirtualState(m_ControllerName);
		if (string.IsNullOrEmpty(virtualState))
		{
			return false;
		}
		bool flag = virtualState == m_OnStateName;
		bool flag2 = virtualState == m_OffStateName;
		if (!flag && !flag2)
		{
			return true;
		}
		if (m_GroupState == EWorldUnitSwitchGroupState.Unknown)
		{
			m_IsOn = flag;
			NotifyEntitySwitchStateChange(m_IsOn);
			return true;
		}
		if (reason != EWorldUnitSwitchGroupApplyReason.SwitchChanged && component.TryGetServerVirtualState(m_ControllerName, out var virtualState2) && !string.IsNullOrEmpty(virtualState2))
		{
			m_IsOn = flag;
			NotifyEntitySwitchStateChange(m_IsOn);
			return true;
		}
		m_IsOn = m_GroupState == EWorldUnitSwitchGroupState.On;
		string virtualState3 = (m_IsOn ? m_OnStateName : m_OffStateName);
		component.SetVirtualStateFromSwitchGroup(virtualState3, m_ControllerName, directly2End || reason != EWorldUnitSwitchGroupApplyReason.SwitchChanged, reason == EWorldUnitSwitchGroupApplyReason.SwitchChanged);
		NotifyEntitySwitchStateChange(m_IsOn);
		return true;
	}

	private void NotifyEntitySwitchStateChange(bool isOn)
	{
		if (m_WorldUnit != null)
		{
			WorldEntity instance = m_WorldUnit.GetInstance<WorldEntity>();
			if (instance != null && instance.BindHandle.IsValid())
			{
				WorldItemSwitchGroupStateChangeArgs worldItemSwitchGroupStateChangeArgs = ClassManager.Get<WorldItemSwitchGroupStateChangeArgs>();
				worldItemSwitchGroupStateChangeArgs.isOn = isOn;
				instance.BindHandle.entity.OnEvent(EEventType.WorldItemSwitchGroupStateChange, worldItemSwitchGroupStateChangeArgs);
				worldItemSwitchGroupStateChangeArgs.Free();
			}
		}
	}
}
