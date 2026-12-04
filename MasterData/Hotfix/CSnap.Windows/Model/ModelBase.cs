using System;
using System.Collections.Generic;
using CSnap.Client;
using Google.Protobuf;

namespace Model;

public abstract class ModelBase
{
	private Dictionary<Type, Action<IMessage>> _dicMessage = new Dictionary<Type, Action<IMessage>>();

	public ModelBase()
	{
		Ctor();
	}

	public virtual void OnInitialized()
	{
		Reset();
	}

	protected void BindServerMessage(Type type, Action<IMessage> callback)
	{
		_dicMessage.Add(type, callback);
		NetManager.Instance.RegisterMessage(type, callback);
	}

	protected void UnbindServerMessage(Type type, Action<IMessage> callback)
	{
		NetManager.Instance.RemoveMessage(type, callback);
		_dicMessage.Remove(type);
	}

	public void Reset()
	{
		OnReset();
	}

	public void Destroy()
	{
		foreach (KeyValuePair<Type, Action<IMessage>> item in _dicMessage)
		{
			NetManager.Instance.RemoveMessage(item.Key, item.Value);
		}
		_dicMessage.Clear();
		Dtor();
	}

	protected virtual void Ctor()
	{
	}

	protected virtual void Dtor()
	{
	}

	protected abstract void OnReset();

	public virtual bool OnCheckNavigateUI(int tbId)
	{
		return false;
	}
}
