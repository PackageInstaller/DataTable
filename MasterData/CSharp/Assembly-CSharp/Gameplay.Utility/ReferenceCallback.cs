using System;
using Lens.Framework;

namespace Gameplay.Utility;

public class ReferenceCallback : IClass
{
	private int m_ref;

	public Action onCallback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int Ref => m_ref;

	public void OnReset()
	{
		m_ref = 0;
		onCallback = null;
	}

	public ReferenceCallback()
	{
	}

	public ReferenceCallback(Action _onCallback)
	{
		onCallback = _onCallback;
	}

	public int AddRef()
	{
		m_ref++;
		return m_ref;
	}

	public int DecRef()
	{
		m_ref--;
		if (m_ref <= 0)
		{
			onCallback?.Invoke();
			ClassManager.Free(this);
		}
		return m_ref;
	}
}
