using System;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

[AddComponentMenu("FlowCanvas/FlowScript Controller")]
public class FlowScriptController : GraphOwner<FlowScript>
{
	public void CallFunction(string name)
	{
		behaviour.CallFunction(name);
	}

	public object CallFunction(string name, params object[] args)
	{
		return behaviour.CallFunction(name, args);
	}

	public void CallFunctionAsync(string name, Action<object> callback, params object[] args)
	{
		behaviour.CallFunctionAsync(name, callback, args);
	}
}
