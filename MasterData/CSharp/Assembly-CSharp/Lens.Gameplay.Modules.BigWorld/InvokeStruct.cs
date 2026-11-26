using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class InvokeStruct
{
	public enum Status
	{
		start,
		delay,
		interval,
		end
	}

	private interface IInvokePool
	{
		void Update();

		Status GetStatus();

		void RunAction();

		void OnCancel();
	}

	private class InvokePool<T> : IClass, IInvokePool where T : struct
	{
		private Action<T> m_Invoke;

		private T m_Param;

		private Action<T> m_Cancel;

		private int m_Count;

		private float m_Delay;

		private float m_Interval;

		private float m_DelayTime;

		private float m_IntervalTime;

		private Status m_Status;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Create(Action<T> callback, Action<T> onCancel, T param, int delay, int interval = 0, int count = 0)
		{
			m_Invoke = callback;
			m_Cancel = onCancel;
			m_Param = param;
			Create(delay, interval, count);
		}

		private void Create(int delay, int interval, int count)
		{
			m_Delay = (float)delay * 0.001f;
			m_Interval = (float)interval * 0.001f;
			m_Count = count;
			m_DelayTime = TimeManager.globalTime.ToFloat();
			m_Status = Status.start;
		}

		public void RunAction()
		{
			if (m_Invoke != null)
			{
				m_Invoke(m_Param);
			}
			m_IntervalTime = TimeManager.globalTime.ToFloat();
		}

		public void OnCancel()
		{
			m_Cancel?.Invoke(m_Param);
		}

		public void Update()
		{
			if (m_Status == Status.end)
			{
				return;
			}
			if (m_Status == Status.start && TimeManager.globalTime - m_DelayTime >= m_Delay)
			{
				m_Status = Status.delay;
			}
			if (m_Status == Status.delay)
			{
				RunAction();
				m_Count--;
				m_Status = Status.interval;
			}
			if (m_Status != Status.interval)
			{
				return;
			}
			if (m_Interval == 0f)
			{
				m_Status = Status.end;
			}
			else
			{
				if (!(TimeManager.globalTime - m_IntervalTime >= m_Interval))
				{
					return;
				}
				if (m_Count > 0)
				{
					RunAction();
					if (--m_Count < 1)
					{
						m_Status = Status.end;
					}
				}
				else
				{
					RunAction();
				}
			}
		}

		public Status GetStatus()
		{
			return m_Status;
		}

		public void OnReset()
		{
			m_Invoke = null;
			m_Cancel = null;
			m_Param = default;
			m_Delay = 0f;
			m_Interval = 0f;
			m_DelayTime = 0f;
			m_IntervalTime = 0f;
			m_Status = Status.end;
		}
	}

	private Dictionary<uint, IInvokePool> m_InvokesMap = new Dictionary<uint, IInvokePool>();

	private uint m_Id;

	public void LateUpdate()
	{
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		foreach (KeyValuePair<uint, IInvokePool> item in m_InvokesMap)
		{
			if (item.Value.GetStatus() == Status.end)
			{
				list.Add(item.Key);
			}
			else
			{
				item.Value.Update();
			}
		}
		foreach (uint item2 in list)
		{
			if (m_InvokesMap.TryGetValue(item2, out var value))
			{
				if (value is IClass obj)
				{
					ClassManager.Free(obj);
				}
				m_InvokesMap.Remove(item2);
			}
		}
		AzurCollectionPool<List<uint>, uint>.Release(list);
	}

	private uint CallFunc<T>(Action<T> callback, T param, int delay, int interval = 0, int count = 0, Action<T> onCancel = null) where T : struct
	{
		InvokePool<T> invokePool = ClassManager.Get<InvokePool<T>>();
		invokePool.Create(callback, onCancel, param, delay, interval, count);
		uint num = ++m_Id;
		m_InvokesMap.Add(num, invokePool);
		return num;
	}

	public uint Call<T>(Action<T> callback, T param, int delay, Action<T> onCancel = null) where T : struct
	{
		return CallFunc(callback, param, delay, 0, 0, onCancel);
	}

	public uint Call<T>(Action<T> callback, T param, int delay, int interval, Action<T> onCancel = null) where T : struct
	{
		return CallFunc(callback, param, delay, interval, 0, onCancel);
	}

	public uint Call<T>(Action<T> callback, T param, int delay, int interval, int count, Action<T> onCancel = null) where T : struct
	{
		return CallFunc(callback, param, delay, interval, count, onCancel);
	}

	public void Cancel(uint id, bool executeImmediately)
	{
		if (m_InvokesMap.TryGetValue(id, out var value))
		{
			if (executeImmediately)
			{
				value.RunAction();
			}
			value.OnCancel();
			if (value is IClass obj)
			{
				ClassManager.Free(obj);
			}
			m_InvokesMap.Remove(id);
		}
	}

	public void CancelAll()
	{
		foreach (IInvokePool value in m_InvokesMap.Values)
		{
			if (value is IClass obj)
			{
				ClassManager.Free(obj);
			}
		}
		m_InvokesMap.Clear();
	}
}
