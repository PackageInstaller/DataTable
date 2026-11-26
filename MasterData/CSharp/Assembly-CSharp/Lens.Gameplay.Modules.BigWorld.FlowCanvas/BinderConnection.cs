using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

public class BinderConnection<T> : BinderConnection
{
	public override void Bind()
	{
		if (isActive)
		{
			(targetPort as ValueInput<T>).BindTo((ValueOutput)sourcePort);
			sourcePort.connections++;
			targetPort.connections++;
		}
	}

	public override void UnBind()
	{
		if (targetPort is ValueInput)
		{
			(targetPort as ValueInput).UnBind();
		}
	}
}
public class BinderConnection : Connection
{
	[fsSerializeAs("_sourcePortName")]
	private string _sourcePortID;

	[fsSerializeAs("_targetPortName")]
	private string _targetPortID;

	[NonSerialized]
	private Port _sourcePort;

	[NonSerialized]
	private Port _targetPort;

	public string sourcePortID
	{
		get
		{
			if (sourcePort == null)
			{
				return _sourcePortID;
			}
			return sourcePort.ID;
		}
		private set
		{
			_sourcePortID = value;
		}
	}

	public string targetPortID
	{
		get
		{
			if (targetPort == null)
			{
				return _targetPortID;
			}
			return targetPort.ID;
		}
		private set
		{
			_targetPortID = value;
		}
	}

	public Port sourcePort
	{
		get
		{
			if (_sourcePort == null && sourceNode is FlowNode)
			{
				_sourcePort = (sourceNode as FlowNode).GetOutputPort(_sourcePortID);
			}
			return _sourcePort;
		}
	}

	public Port targetPort
	{
		get
		{
			if (_targetPort == null && targetNode is FlowNode)
			{
				_targetPort = (targetNode as FlowNode).GetInputPort(_targetPortID);
			}
			return _targetPort;
		}
	}

	public Type bindingType
	{
		get
		{
			if (!GetType().RTIsGenericType())
			{
				return typeof(Flow);
			}
			return GetType().RTGetGenericArguments()[0];
		}
	}

	public static BinderConnection Create(Port source, Port target)
	{
		if (!CanBeBoundVerbosed(source, target, null, out var _))
		{
			return null;
		}
		BinderConnection binderConnection = null;
		if (source is FlowOutput && target is FlowInput)
		{
			binderConnection = new BinderConnection();
		}
		if (source is ValueOutput && target is ValueInput)
		{
			binderConnection = (BinderConnection)Activator.CreateInstance(typeof(BinderConnection<>).RTMakeGenericType(target.type));
		}
		if (binderConnection != null)
		{
			binderConnection.sourcePortID = source.ID;
			binderConnection.targetPortID = target.ID;
			binderConnection.SetSourceNode(source.parent);
			binderConnection.SetTargetNode(target.parent);
			binderConnection.sourcePort.connections++;
			binderConnection.targetPort.connections++;
			binderConnection.sourcePort.parent.OnPortConnected(binderConnection.sourcePort, binderConnection.targetPort);
			binderConnection.targetPort.parent.OnPortConnected(binderConnection.targetPort, binderConnection.sourcePort);
			if (Application.isPlaying)
			{
				binderConnection.Bind();
			}
		}
		return binderConnection;
	}

	public void SetSourcePort(Port newSourcePort)
	{
		if (newSourcePort == sourcePort || newSourcePort == null || !newSourcePort.IsOutputPort())
		{
			return;
		}
		if (sourcePort != null)
		{
			sourcePort.connections--;
			sourcePort.parent.OnPortDisconnected(sourcePort, targetPort);
			if (Application.isPlaying)
			{
				UnBind();
			}
		}
		_sourcePort = null;
		sourcePortID = newSourcePort.ID;
		SetSourceNode(newSourcePort.parent);
		GatherAndValidateSourcePort();
		newSourcePort.parent.OnPortConnected(newSourcePort, targetPort);
		if (Application.isPlaying)
		{
			Bind();
		}
	}

	public void SetTargetPort(Port newTargetPort)
	{
		if (newTargetPort == targetPort || newTargetPort == null || !newTargetPort.IsInputPort())
		{
			return;
		}
		if (targetPort != null)
		{
			targetPort.connections--;
			targetPort.parent.OnPortDisconnected(targetPort, sourcePort);
			if (Application.isPlaying)
			{
				UnBind();
			}
		}
		_targetPort = null;
		targetPortID = newTargetPort.ID;
		SetTargetNode(newTargetPort.parent);
		GatherAndValidateTargetPort();
		newTargetPort.parent.OnPortConnected(newTargetPort, sourcePort);
		if (Application.isPlaying)
		{
			Bind();
		}
	}

	public void GatherAndValidateSourcePort()
	{
		_sourcePort = null;
		if (sourcePort != null)
		{
			if (TypeConverter.HasConvertion(sourcePort.type, bindingType))
			{
				sourcePortID = sourcePort.ID;
				sourcePort.connections++;
			}
			else
			{
				sourcePort.FlagInvalidCast();
				sourcePortID = sourcePort.ID;
				sourcePort.connections++;
			}
		}
		else
		{
			FlowNode flowNode = sourceNode as FlowNode;
			Port port = null;
			port = ((!(bindingType == typeof(Flow))) ? ((Port)flowNode.AddValueOutput(sourcePortID, sourcePortID, typeof(object), () =>
			{
				throw new Exception("Port is missing");
			})) : ((Port)flowNode.AddFlowOutput(sourcePortID, sourcePortID)));
			port.FlagMissing();
			port.connections++;
		}
	}

	public void GatherAndValidateTargetPort()
	{
		_targetPort = null;
		if (targetPort != null)
		{
			if (targetPort.type == bindingType)
			{
				targetPortID = targetPort.ID;
				targetPort.connections++;
				return;
			}
			if (targetPort is ValueInput && sourcePort is ValueOutput)
			{
				if (TypeConverter.HasConvertion(sourcePort.type, targetPort.type))
				{
					graph.RemoveConnection(this);
					Create(sourcePort, targetPort);
					targetPortID = targetPort.ID;
					targetPort.connections++;
				}
				else
				{
					targetPort.FlagInvalidCast();
					targetPortID = targetPort.ID;
					targetPort.connections++;
				}
				return;
			}
		}
		FlowNode flowNode = targetNode as FlowNode;
		Port port = null;
		port = ((!(bindingType == typeof(Flow))) ? ((Port)flowNode.AddValueInput(targetPortID, targetPortID, typeof(object))) : ((Port)flowNode.AddFlowInput(targetPortID, targetPortID, (Flow f) =>
		{
			throw new Exception("Port is missing");
		})));
		port.FlagMissing();
		port.connections++;
	}

	public static bool CanBeBound(Port source, Port target, BinderConnection refConnection)
	{
		string verbose;
		return CanBeBoundVerbosed(source, target, refConnection, out verbose);
	}

	public static bool CanBeBoundVerbosed(Port source, Port target, BinderConnection refConnection, out string verbose)
	{
		verbose = CanBeBoundVerbosed_Internal(source, target, refConnection);
		return verbose == null;
	}

	private static string CanBeBoundVerbosed_Internal(Port source, Port target, BinderConnection refConnection)
	{
		if (source == null || target == null)
		{
			return "A port is null.";
		}
		if (source == target)
		{
			return string.Empty;
		}
		if (source.parent == target.parent)
		{
			return "Can't connect ports on the same node.";
		}
		if (source.parent == target.parent)
		{
			return "Can't connect ports on the same parent node.";
		}
		if (source.IsInputPort() && target.IsInputPort())
		{
			return "Can't connect input to input.";
		}
		if (source.IsOutputPort() && target.IsOutputPort())
		{
			return "Can't connect output to output.";
		}
		if (source.IsFlowPort() != target.IsFlowPort())
		{
			return "Flow ports can only be connected to other Flow ports.";
		}
		if ((refConnection == null || refConnection.sourcePort != source) && !source.CanAcceptConnections())
		{
			return "Source port can accept no more out connections.";
		}
		if ((refConnection == null || refConnection.targetPort != target) && !target.CanAcceptConnections())
		{
			return "Target port can accept no more in connections.";
		}
		if (!TypeConverter.HasConvertion(source.type, target.type))
		{
			return $"Can't connect ports. Type '{target.type.FriendlyName()}' is not assignable from Type '{source.type.FriendlyName()}' and there exists no automatic conversion for those types.";
		}
		return null;
	}

	public override void OnDestroy()
	{
		if (sourcePort != null)
		{
			sourcePort.connections--;
			sourcePort.parent.OnPortDisconnected(sourcePort, targetPort);
		}
		if (targetPort != null)
		{
			targetPort.connections--;
			targetPort.parent.OnPortDisconnected(targetPort, sourcePort);
		}
		if (Application.isPlaying)
		{
			UnBind();
		}
	}

	public virtual void Bind()
	{
		if (isActive && sourcePort is FlowOutput && targetPort is FlowInput)
		{
			(sourcePort as FlowOutput).BindTo((FlowInput)targetPort);
			sourcePort.connections++;
			targetPort.connections++;
		}
	}

	public virtual void UnBind()
	{
		if (sourcePort is FlowOutput)
		{
			(sourcePort as FlowOutput).UnBind();
		}
	}
}
