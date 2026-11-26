using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using Pathfinding.RVO;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[DisallowMultipleComponent]
[RequireComponent(typeof(RVOSimulator))]
public class RVOSimulatorManualUpdateAdapter : MonoManualUpdate
{
	[SerializeField]
	private RVOSimulator simulator;

	private int _customUpdateInterval;

	private readonly LiteTimer _manualUpdateTimer = new LiteTimer();

	public override string ClassName => "RVOSimulator";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval
	{
		get
		{
			if (_customUpdateInterval <= 0)
			{
				return ResolveUpdateInterval();
			}
			return _customUpdateInterval;
		}
		set
		{
			_customUpdateInterval = value;
		}
	}

	protected override void OnEnable()
	{
		if (simulator == null)
		{
			simulator = GetComponent<RVOSimulator>();
		}
		SyncDriveState();
		_manualUpdateTimer.OnReset();
		RegisterToEveryFrameHost();
	}

	protected override void OnDisable()
	{
		if ((Object)(object)simulator != null)
		{
			simulator.SetExternalDriveEnabled(enabled: false);
		}
		UnregisterFromEveryFrameHost();
	}

	private new void RegisterToEveryFrameHost()
	{
		if (Application.isPlaying)
		{
			WorldManager.GetManualUpdateEveryFrameHost()?.RegisterManualUpdate(this);
			IsNeedUpdate = true;
		}
	}

	private new void UnregisterFromEveryFrameHost()
	{
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateEveryFrameHost()?.UnregisterManualUpdate(ManagedIndex);
			ManagedIndex = -1;
		}
		ClearDirty();
	}

	public override void ManualUpdate()
	{
		_manualUpdateTimer.Update(TimeManager.globalTimeAsDouble);
		float deltaTime = _manualUpdateTimer.deltaTime;
		if ((Object)(object)simulator != null && ((Behaviour)(object)simulator).enabled && ((Component)(object)simulator).gameObject.activeInHierarchy && !simulator.IsStop && Macro._OPEN_MANUALUPDATE && Application.isPlaying)
		{
			SimulatorBurst simulatorBurst = simulator.GetSimulator();
			if (simulatorBurst == null || !simulatorBurst.anyAgentsInSimulation)
			{
				ClearDirty();
				return;
			}
			simulator.ExternalManualTick(deltaTime);
		}
		ClearDirty();
	}

	protected override bool CheckDirty()
	{
		SyncDriveState();
		if ((Object)(object)simulator != null && ((Behaviour)(object)simulator).enabled && ((Component)(object)simulator).gameObject.activeInHierarchy && !simulator.IsStop && Macro._OPEN_MANUALUPDATE)
		{
			return Application.isPlaying;
		}
		return false;
	}

	private void SyncDriveState()
	{
		if (!((Object)(object)simulator == null))
		{
			simulator.SetExternalDriveEnabled(Macro._OPEN_MANUALUPDATE && Application.isPlaying);
		}
	}

	private int ResolveUpdateInterval()
	{
		if ((Object)(object)simulator == null)
		{
			return 1;
		}
		if (simulator._updateInterval > 0)
		{
			return simulator._updateInterval;
		}
		return 1;
	}
}
