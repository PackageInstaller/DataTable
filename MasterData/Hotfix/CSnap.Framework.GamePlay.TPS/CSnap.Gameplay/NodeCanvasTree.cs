#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;

namespace CSnap.Gameplay;

public class NodeCanvasTree : IBehaviorTree<IBlackboard, Variable>, IBlackboardBrain<IBlackboard, Variable>, IBrain, IResetable
{
	private BehaviourTreeOwner m_BehaviorTree;

	private IBlackboardWrapper<IBlackboard, Variable> m_BlackboardWrapper;

	public uint OwnerEntityId;

	public bool IsActiveAndEnable => m_BehaviorTree.isActiveAndEnabled;

	public EBrainState State { get; private set; }

	public IBlackboardWrapper<IBlackboard, Variable> BlackboardWrapper => m_BlackboardWrapper;

	public event BrainEvent OnEventReceived;

	public void Init(BehaviourTreeOwner inBehaviorTree, uint entityId, Graph.UpdateMode updateMode = Graph.UpdateMode.Manual)
	{
		OwnerEntityId = entityId;
		m_BehaviorTree = inBehaviorTree;
		m_BehaviorTree.enableAction = GraphOwner.EnableAction.DoNothing;
		m_BehaviorTree.disableAction = GraphOwner.DisableAction.DisableBehaviour;
		m_BehaviorTree.updateMode = updateMode;
		NodeCanvasBlackboard oneObject = CommonObjectPool.Instance().GetOneObject<NodeCanvasBlackboard>();
		oneObject.Init(m_BehaviorTree.blackboard);
		m_BlackboardWrapper = oneObject;
		OnEventReceived = null;
	}

	public void Reset()
	{
		Stop();
	}

	public bool IsValid()
	{
		if (BlackboardWrapper != null)
		{
			return m_BehaviorTree != null;
		}
		return false;
	}

	public void Restart()
	{
		if (IsValid())
		{
			m_BehaviorTree.RestartBehaviour();
			State = EBrainState.Running;
		}
	}

	public void StartAction()
	{
		if (!IsValid())
		{
			Log.Error($"[AI][Monster] EntityId:{OwnerEntityId}");
			return;
		}
		m_BehaviorTree.StartBehaviour();
		State = EBrainState.Running;
	}

	public void Pause()
	{
		if (IsValid())
		{
			m_BehaviorTree.PauseBehaviour();
			State = EBrainState.NotRunning;
		}
	}

	public void Resume()
	{
		if (IsValid())
		{
			State = EBrainState.Running;
			m_BehaviorTree.StartBehaviour();
		}
	}

	public void Tick(float _dt)
	{
		if (m_BehaviorTree.isRunning && m_BehaviorTree.updateMode == Graph.UpdateMode.Manual && !m_BehaviorTree.isPaused)
		{
			m_BehaviorTree.graph.UpdateGraph(_dt);
		}
	}

	public void Stop()
	{
		if (IsValid())
		{
			State = EBrainState.NotRunning;
			m_BehaviorTree.StopBehaviour();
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
			m_BehaviorTree.SendEvent(name);
			OnEventReceived?.Invoke(name, null, null);
		}
	}

	public void SendEvent<T>(string name, T value, object sender)
	{
		if (IsValid())
		{
			m_BehaviorTree.SendEvent(name, value, sender);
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
}
