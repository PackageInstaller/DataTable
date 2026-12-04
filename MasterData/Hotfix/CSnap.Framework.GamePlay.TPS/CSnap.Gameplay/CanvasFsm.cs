using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using NodeCanvas.Framework;
using NodeCanvas.StateMachines;

namespace CSnap.Gameplay;

public class CanvasFsm : IBlackboardFsm<IBlackboard, Variable>, IBlackboardBrain<IBlackboard, Variable>, IBrain, IResetable
{
	private AIBattleFsmComponent m_BattleFsmComponent;

	private World _mWorld;

	private IMessageSystem m_MessageSystem;

	private FSMOwner m_FsmOwner;

	private NodeCanvasBlackboard m_BlackboardWrapper;

	public World m_OwnerWorld
	{
		get
		{
			return _mWorld;
		}
		set
		{
			_mWorld = value;
		}
	}

	public bool IsActiveAndEnable => m_FsmOwner.isActiveAndEnabled;

	public EBrainState State { get; private set; }

	public IBlackboardWrapper<IBlackboard, Variable> BlackboardWrapper => m_BlackboardWrapper;

	public event BrainEvent OnEventReceived;

	public void Init(World world, FSMOwner inFsmOwner, AIBattleFsmComponent battleFsmComponent = null)
	{
		m_FsmOwner = inFsmOwner;
		m_FsmOwner.enableAction = GraphOwner.EnableAction.DoNothing;
		m_FsmOwner.disableAction = GraphOwner.DisableAction.DisableBehaviour;
		m_FsmOwner.updateMode = Graph.UpdateMode.Manual;
		NodeCanvasBlackboard oneObject = CommonObjectPool.Instance().GetOneObject<NodeCanvasBlackboard>();
		oneObject.Init(m_FsmOwner.blackboard);
		m_BlackboardWrapper = oneObject;
		OnEventReceived = null;
		m_BattleFsmComponent = battleFsmComponent;
		m_OwnerWorld = world;
		m_MessageSystem = m_OwnerWorld.GetService<IMessageSystem>("MessageService");
	}

	public void Reset()
	{
		Stop();
		if (m_BlackboardWrapper != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref m_BlackboardWrapper);
			m_BlackboardWrapper = null;
		}
	}

	private void OnStateEnter(IState obj)
	{
		SendEvent(obj.name);
	}

	private void OnStateExit(IState obj)
	{
	}

	public void Restart()
	{
		if (IsValid())
		{
			Stop();
			StartAction();
		}
	}

	public void StartAction()
	{
		if (IsValid())
		{
			m_FsmOwner.StartBehaviour();
			State = EBrainState.Running;
			if (m_BattleFsmComponent != null)
			{
				m_FsmOwner.behaviour.onStateEnter += OnStateEnter;
				m_FsmOwner.behaviour.onStateExit += OnStateExit;
			}
		}
	}

	public void Tick(float _dt)
	{
		m_FsmOwner.graph.UpdateGraph(_dt);
	}

	public void Pause()
	{
		if (IsValid())
		{
			m_FsmOwner.PauseBehaviour();
			State = EBrainState.NotRunning;
		}
	}

	public void Resume()
	{
		if (IsValid())
		{
			State = EBrainState.Running;
			m_FsmOwner.StartBehaviour();
		}
	}

	public void Stop()
	{
		if (IsValid())
		{
			State = EBrainState.NotRunning;
			m_FsmOwner.StopBehaviour(success: false);
			if (m_BattleFsmComponent != null)
			{
				m_FsmOwner.behaviour.onStateEnter -= OnStateEnter;
				m_FsmOwner.behaviour.onStateExit -= OnStateExit;
			}
		}
	}

	public void ResetBrain()
	{
		SetBlackboardVariableValue("CurrentTargetId", 0);
		SetBlackboardVariableValue("CurrentTarget", null);
		SetBlackboardVariableValue("LastSenseLocation", AIUtility.InvalidLocation.ToVector3());
		SetBlackboardVariableValue("BossPhase", 1);
		SetBlackboardVariableValue("MonsterForm", 1);
	}

	public void SendEvent(string name)
	{
		if (IsValid())
		{
			m_FsmOwner.SendEvent(name);
			OnEventReceived?.Invoke(name, null, null);
		}
	}

	public void SendEvent<T>(string name, T value, object sender)
	{
		if (IsValid())
		{
			m_FsmOwner.SendEvent(name, value, sender);
			OnEventReceived?.Invoke(name, value, sender);
		}
	}

	public void SetBlackboardVariableAsTargeID(string name, uint entityId, bool resursiveParent = false)
	{
	}

	public void SetBlackboardVariableAsFloat3(string name, float3 value, bool resursiveParent = false)
	{
	}

	public virtual void SetBlackboardVariableValue(string name, object value, bool recursiveParent = false)
	{
		if (!IsValid())
		{
			return;
		}
		if (!recursiveParent)
		{
			BlackboardWrapper.SetVariableValue(name, value);
		}
		else if (BlackboardWrapper.Parent != null)
		{
			if (BlackboardWrapper.Parent.Parent != null)
			{
				BlackboardWrapper.Parent.Parent.SetVariableValue(name, value);
			}
			else
			{
				BlackboardWrapper.Parent.SetVariableValue(name, value);
			}
		}
		else
		{
			BlackboardWrapper.SetVariableValue(name, value);
		}
	}

	public virtual void AddBlackboardVariable(string name, object value)
	{
		if (IsValid())
		{
			BlackboardWrapper.AddVariable(name, value);
		}
	}

	public W GetVariable<W>(string name) where W : class
	{
		if (!IsValid())
		{
			return null;
		}
		return BlackboardWrapper.GetVariable(name) as W;
	}

	public bool IsValid()
	{
		if (m_BlackboardWrapper != null)
		{
			return m_FsmOwner != null;
		}
		return false;
	}
}
