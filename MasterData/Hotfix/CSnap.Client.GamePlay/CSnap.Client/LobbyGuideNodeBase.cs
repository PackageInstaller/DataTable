#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

public abstract class LobbyGuideNodeBase : IRecycle
{
	protected const string DEFAULT_INPUT = "In";

	protected const string DEFAULT_OUTPUT = "Out";

	protected string _typeName;

	protected Dictionary<string, int> _dcOutputPorts = new Dictionary<string, int>();

	protected int _invokeCount;

	protected bool _listenersAdded;

	public int ID { get; protected set; }

	public bool IsLeafNode => _dcOutputPorts.Count == 0;

	protected virtual int MaxOutputInvokeCount => 1;

	public void Initialize(GuideNode tbData)
	{
		ID = tbData.ID;
		_Deseirialize(tbData);
	}

	public void DoStart()
	{
		Log("DoStart");
		_invokeCount = 0;
		MonoSingleton<GuideManager>.Instance.AddRunnningNode(this);
		AddListeners();
		OnStart();
	}

	protected void DoOutput(string portName)
	{
		_invokeCount++;
		OnOutput(portName);
		bool listenersAdded = _listenersAdded;
		if (_invokeCount >= MaxOutputInvokeCount)
		{
			RemoveListeners();
		}
		int value;
		if (IsLeafNode)
		{
			Log("叶子节点的DoOutput");
		}
		else if (_dcOutputPorts.TryGetValue(portName, out value))
		{
			MonoSingleton<GuideManager>.Instance.ContinueLobbyGuide(value);
		}
		else
		{
			Log("DoOutput error: 非叶子节点但找不到输出no such port[" + portName + "]");
		}
		if (listenersAdded != _listenersAdded)
		{
			MonoSingleton<GuideManager>.Instance.RemoveRunningNode(this);
		}
	}

	protected void AddListeners()
	{
		if (!_listenersAdded)
		{
			OnAddListeners();
			_listenersAdded = true;
		}
	}

	protected void RemoveListeners()
	{
		if (_listenersAdded)
		{
			OnRemoveListeners();
			_listenersAdded = false;
		}
	}

	private void _Deseirialize(GuideNode tbData)
	{
		ID = tbData.ID;
		_typeName = tbData.Type;
		foreach (KeyValuePair<string, int> postNode in tbData.PostNodes)
		{
			_dcOutputPorts.set_Item(postNode.Key, postNode.Value);
		}
		OnDeserialize(tbData);
	}

	protected virtual void OnDeserialize(GuideNode tbData)
	{
	}

	protected virtual void OnAddListeners()
	{
	}

	protected virtual void OnRemoveListeners()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnJumped()
	{
	}

	protected virtual void OnReset()
	{
		_dcOutputPorts.Clear();
		_invokeCount = 0;
		RemoveListeners();
	}

	protected virtual void OnOutput(string portName)
	{
	}

	protected void Log(string message)
	{
	}

	protected void Error(string message)
	{
		CSnapLogInstance.Error($"[LobbyGuideNode][{_typeName}:{ID}]{message}");
	}

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		OnReset();
	}

	public void OnDestroy()
	{
		OnReset();
	}
}
