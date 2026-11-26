using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当自定义事件触发时", 0)]
[Category("Events")]
[Description("")]
public class CustomEvent : EventNode
{
	public enum ParamType
	{
		None,
		Int,
		Float,
		Bool,
		Vector2,
		Vector3,
		Entity
	}

	[Name("事件ID", 0)]
	public int eventID;

	[GatherPortsCallback]
	[Name("参数类型", 0)]
	public ParamType paramType;

	private FlowOutput output;

	private ValueOutput _valueOutput;

	private int _int;

	private float _float;

	private string _string;

	private bool _bool;

	private Vector2 _vector2;

	private Vector3 _vector3;

	private AliveEntity _aliveEntity;

	public override string name => $"当自定义事件[{eventID}]触发时";

	protected override void RegisterPorts()
	{
		output = AddFlowOutput(" ");
		switch (paramType)
		{
		case ParamType.Int:
			_valueOutput = AddValueOutput("Param", () => _int);
			break;
		case ParamType.Float:
			_valueOutput = AddValueOutput("Param", () => _float);
			break;
		case ParamType.Bool:
			_valueOutput = AddValueOutput("Param", () => _bool);
			break;
		case ParamType.Vector2:
			_valueOutput = AddValueOutput("Param", () => _vector2);
			break;
		case ParamType.Vector3:
			_valueOutput = AddValueOutput("Param", () => _vector3);
			break;
		case ParamType.Entity:
			_valueOutput = AddValueOutput("Param", () => _aliveEntity);
			break;
		}
	}

	public override void OnGraphStarted()
	{
		switch (paramType)
		{
		case ParamType.None:
			graph.entity.GetEntity<AliveEntity>().handler.customEventHandler.AddListener(eventID, () =>
			{
				output.Call(default);
			});
			break;
		case ParamType.Int:
			graph.entity.GetEntity<AliveEntity>().handler.customEventHandler.AddListenerWithParam(eventID, (int i) =>
			{
				_int = i;
				output.Call(default);
			});
			break;
		case ParamType.Float:
			graph.entity.GetEntity<AliveEntity>().handler.customEventHandler.AddListenerWithParam(eventID, (float f) =>
			{
				_float = f;
				output.Call(default);
			});
			break;
		case ParamType.Bool:
			graph.entity.GetEntity<AliveEntity>().handler.customEventHandler.AddListenerWithParam(eventID, (bool b) =>
			{
				_bool = b;
				output.Call(default);
			});
			break;
		case ParamType.Vector2:
			graph.entity.GetEntity<AliveEntity>().handler.customEventHandler.AddListenerWithParam(eventID, (Vector2 v2) =>
			{
				_vector2 = v2;
				output.Call(default);
			});
			break;
		case ParamType.Vector3:
			graph.entity.GetEntity<AliveEntity>().handler.customEventHandler.AddListenerWithParam(eventID, (Vector3 v3) =>
			{
				_vector3 = v3;
				output.Call(default);
			});
			break;
		case ParamType.Entity:
			graph.entity.GetEntity<AliveEntity>().handler.customEventHandler.AddListenerWithParam(eventID, (AliveEntity ae) =>
			{
				_aliveEntity = ae;
				output.Call(default);
			});
			break;
		}
	}
}
