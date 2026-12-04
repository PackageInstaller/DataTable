using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public abstract class CNetHandler
{
	private readonly Dictionary<int, INetClientModule.Package2MessageWrapper> m_cache_function = new Dictionary<int, INetClientModule.Package2MessageWrapper>();

	private readonly ConcurrentQueue<MessageWrapper> m_responses = new ConcurrentQueue<MessageWrapper>();

	public virtual void Init()
	{
		FrameworkEntry.MonoDriver.updateEvent += ExecuteResponse;
	}

	public virtual void Shutdown()
	{
		FrameworkEntry.MonoDriver.updateEvent -= ExecuteResponse;
		m_cache_function.Clear();
		m_responses.Clear();
	}

	protected bool Add(INetClientModule mod)
	{
		foreach (KeyValuePair<int, INetClientModule.Package2MessageWrapper> item in mod.GetModuleFunction())
		{
			m_cache_function.Add(item.Key, item.Value);
		}
		return true;
	}

	private void ExecuteResponse(float deltaTime, float unScaledDeltaTime)
	{
		MessageWrapper result;
		while (m_responses.TryDequeue(out result))
		{
			if (!((result.session is NetSession netSession) ? netSession.IsCurrentSession(result.SessionGeneration) : (!result.session.IsClosed())))
			{
				result.Clear();
			}
			else
			{
				result.Call();
			}
		}
	}

	public bool ProcessPackage(ISession session, ReceivePackage package, long sessionGeneration = 0L)
	{
		if (m_cache_function.TryGetValue(package.Header.Messagid, out var value))
		{
			try
			{
				MessageWrapper messageWrapper = value(session, package);
				messageWrapper.SessionGeneration = sessionGeneration;
				m_responses.Enqueue(messageWrapper);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				throw;
			}
		}
		Debug.LogErrorFormat("CNetHandler not find module, msgId={0}", package.Header.Messagid);
		return false;
	}
}
