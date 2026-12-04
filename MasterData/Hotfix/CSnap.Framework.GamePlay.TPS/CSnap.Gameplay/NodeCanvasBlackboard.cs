#define LOG_PUBLISH
using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion;

namespace CSnap.Gameplay;

public class NodeCanvasBlackboard : IBlackboardWrapper<IBlackboard, Variable>, IResetable
{
	private NodeCanvasBlackboard m_Parent;

	public IBlackboard Blackboard { get; private set; }

	public IBlackboardWrapper<IBlackboard, Variable> Parent
	{
		get
		{
			if (Blackboard != null && m_Parent == null && Blackboard.parent != null)
			{
				m_Parent = CommonObjectPool.Instance().GetOneObject<NodeCanvasBlackboard>();
				m_Parent.Init(Blackboard.parent);
			}
			return m_Parent;
		}
	}

	public void Init(IBlackboard inBlackboard)
	{
		Blackboard = inBlackboard;
	}

	public Variable GetVariable(string varName, Type ofType = null)
	{
		if (Blackboard.variables != null && varName != null && Blackboard.variables.TryGetValue(varName, out var value) && (ofType == null || ofType == typeof(object) || value.CanConvertTo(ofType)))
		{
			return value;
		}
		if (Blackboard.parent != null)
		{
			Variable variable = Blackboard.parent.GetVariable(varName, ofType);
			if (variable != null)
			{
				return variable;
			}
		}
		return null;
	}

	public Variable AddVariable(string varName, object value)
	{
		if (value == null)
		{
			Log.Error("【AI】You can't use AddVariable with a null value. Use AddVariable(string, Type) to add the new variable first");
			return null;
		}
		Variable variable = Blackboard.AddVariable(varName, value.GetType());
		if (variable != null)
		{
			variable.value = value;
		}
		return variable;
	}

	public Variable SetVariableValue(string varName, object value)
	{
		if (!Blackboard.variables.TryGetValue(varName, out var value2) && value != null)
		{
			value?.GetType().FriendlyName();
			return Blackboard.AddVariable(varName, value);
		}
		try
		{
			value2.value = value;
			return value2;
		}
		catch
		{
			value?.ToString();
			return null;
		}
	}

	public void Reset()
	{
		if (m_Parent != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref m_Parent);
			m_Parent = null;
		}
	}
}
