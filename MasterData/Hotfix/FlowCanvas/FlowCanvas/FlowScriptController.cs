using System;
using CustomGamePlay;
using NodeCanvas.Framework;
using UnityEngine;

namespace FlowCanvas;

[AddComponentMenu("FlowCanvas/FlowScript Controller")]
public class FlowScriptController : GraphOwner<FlowScript>
{
	public EFlowScriptLifeState LifeState { get; set; }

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

	public bool CheckLifeState(EFlowScriptLifeState _checkState)
	{
		return _checkState == LifeState;
	}

	public void StartFlow()
	{
		StartBehaviour();
	}

	public void PauseFlow()
	{
		PauseBehaviour();
	}

	public void ResumeFlow()
	{
		StartBehaviour();
	}

	public void StopFlow()
	{
		StopBehaviour();
	}

	public void TickFlow(float _dt)
	{
		behaviour.UpdateGraph(_dt);
	}
}
