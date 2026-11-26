using System.Collections;
using UnityEngine;

namespace Azur.Gameplay.Core.GameCoroutine;

public sealed class CoroutineWrapper : IEnumerator
{
	private IEnumerator m_Original;

	private bool m_IsRunning;

	public long sId;

	public Coroutine coroutine { get; set; }

	public object Current => m_Original?.Current;

	public int originalHash => m_Original.GetHashCode();

	public void Init(IEnumerator original, long sid)
	{
		m_Original = original;
		m_IsRunning = true;
		sId = sid;
	}

	public void Reset()
	{
		m_Original = null;
		m_IsRunning = false;
	}

	public bool MoveNext()
	{
		if (m_Original == null)
		{
			return false;
		}
		bool flag = m_Original.MoveNext();
		if (!flag && m_IsRunning)
		{
			CoroutineManager.OnCoroutineComplete(this);
		}
		return flag;
	}
}
