using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public class AzurUnitStateDriverComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private WorldUnitStateComponent m_StateComponent;

	private IAzurUnitStateDriverImpl m_DriverImpl;

	private IAzurUnitStateBehavior m_CurrentBehavior;

	private bool m_LastStateComplete;

	private int m_LastStateStep = -1;

	private bool m_IsInstanceCreated;

	public WorldUnit TargetUnit { get; private set; }

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
		if (TargetUnit != null)
		{
			m_StateComponent = TargetUnit.GetComponent<WorldUnitStateComponent>();
			if (m_StateComponent != null)
			{
				m_StateComponent.EventOnStateCompleteChange += OnStateCompleteChanged;
				m_StateComponent.EventOnStateStepChange += OnStateStepChanged;
			}
			m_DriverImpl = AzurUnitStateDriverRegistry.Instance.Get(TargetUnit.ObjectType, TargetUnit) ?? DefaultAzurUnitStateDriverImpl.Instance;
			m_DriverImpl.SetWorldUnit(TargetUnit);
			m_LastStateComplete = m_StateComponent?.StateComplete ?? false;
			m_LastStateStep = m_StateComponent?.StateStep ?? 0;
			m_IsInstanceCreated = TargetUnit.WorldInstance != null;
			if (m_IsInstanceCreated)
			{
				SyncAndSwitch(m_LastStateComplete, m_LastStateStep);
			}
		}
	}

	protected override void OnDispose()
	{
		if (m_StateComponent != null)
		{
			m_StateComponent.EventOnStateCompleteChange -= OnStateCompleteChanged;
			m_StateComponent.EventOnStateStepChange -= OnStateStepChanged;
			m_StateComponent = null;
		}
		ExitCurrentBehavior();
		m_CurrentBehavior = null;
		if (m_DriverImpl != null)
		{
			AzurUnitStateDriverRegistry.Instance.Recycle(m_DriverImpl);
		}
		m_DriverImpl = null;
		m_IsInstanceCreated = false;
		TargetUnit = null;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		m_CurrentBehavior?.OnUpdateState(deltaTime);
	}

	private void OnStateCompleteChanged(bool complete, int worldBlood, int step)
	{
		if (m_LastStateComplete != complete || m_LastStateStep != step)
		{
			m_LastStateComplete = complete;
			m_LastStateStep = step;
			if (m_IsInstanceCreated)
			{
				SyncAndSwitch(complete, step);
			}
		}
	}

	private void OnStateStepChanged(int step)
	{
		bool flag = m_StateComponent != null && m_StateComponent.StateComplete;
		if (m_LastStateComplete != flag || m_LastStateStep != step)
		{
			m_LastStateComplete = flag;
			m_LastStateStep = step;
			if (m_IsInstanceCreated)
			{
				SyncAndSwitch(flag, step);
			}
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		m_IsInstanceCreated = true;
		if (m_StateComponent != null)
		{
			m_LastStateComplete = m_StateComponent.StateComplete;
			m_LastStateStep = m_StateComponent.StateStep;
		}
		SyncAndSwitch(m_LastStateComplete, m_LastStateStep);
	}

	public void OnInstanceDestroy()
	{
		m_IsInstanceCreated = false;
		ExitCurrentBehavior();
	}

	private void SyncAndSwitch(bool stateComplete, int stateStep)
	{
		ExitCurrentBehavior();
		m_CurrentBehavior = m_DriverImpl?.GetBehaviorForStep(stateComplete, stateStep);
		m_CurrentBehavior?.OnEnterState();
	}

	private void ExitCurrentBehavior()
	{
		if (m_CurrentBehavior != null)
		{
			m_CurrentBehavior.OnExitState();
			ClassManager.Free(m_CurrentBehavior);
			m_CurrentBehavior = null;
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
