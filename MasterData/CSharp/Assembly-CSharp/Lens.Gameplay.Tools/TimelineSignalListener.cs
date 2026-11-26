using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class TimelineSignalListener : MonoBehaviour
{
	private Action<string> m_handler;

	public void SetHandler(Action<string> handler)
	{
		m_handler = handler;
	}

	public void OnReceiveSignal(string msg)
	{
		m_handler?.Invoke(msg);
	}
}
