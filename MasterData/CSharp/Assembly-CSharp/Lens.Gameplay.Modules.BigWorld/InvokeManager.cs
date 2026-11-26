using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class InvokeManager
{
	private InvokeStruct m_invokeStruct;

	private static InvokeManager m_instance;

	public static InvokeManager GetInstance()
	{
		if (m_instance != null)
		{
			return null;
		}
		return m_instance = new InvokeManager();
	}

	private InvokeManager()
	{
		m_invokeStruct = new InvokeStruct();
	}

	~InvokeManager()
	{
	}

	public void Dispose()
	{
		m_invokeStruct.CancelAll();
		m_instance = null;
	}

	public void LateUpdate()
	{
		m_invokeStruct.LateUpdate();
	}

	public static uint Call<T>(Action<T> callback, T param, int delay, Action<T> onCancel = null) where T : struct
	{
		return m_instance.m_invokeStruct.Call(callback, param, delay, onCancel);
	}

	public static void Cancel(uint id, bool executeImmediately = false)
	{
		m_instance.m_invokeStruct.Cancel(id, executeImmediately);
	}
}
