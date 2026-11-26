using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service;

public class SyncWorldCommonInfoBlock : IClass
{
	private bool m_DataValide;

	private List<IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener> m_Listeners = new List<IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener>();

	private List<IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener> m_TempListeners = new List<IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public WorldConst.EWorldSyncCommonInfoKey Key { get; private set; }

	public int IntValue { get; private set; }

	public float FloatValue { get; private set; }

	public bool BoolValue { get; private set; }

	public bool IsValide => m_DataValide;

	public void OnReset()
	{
		m_DataValide = false;
		Key = (WorldConst.EWorldSyncCommonInfoKey)0;
		IntValue = 0;
		FloatValue = 0f;
		BoolValue = false;
		m_Listeners.Clear();
		m_TempListeners.Clear();
	}

	public void Init(WorldConst.EWorldSyncCommonInfoKey key)
	{
		Key = key;
	}

	public void SyncInfo(WorldSyncCommonValue.Value value)
	{
		m_DataValide = true;
		IntValue = value.intValue;
		FloatValue = value.floatValue;
		BoolValue = value.boolValue;
		DispatchChangeEvent();
	}

	public void AddListener(IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener listener)
	{
		for (int num = m_Listeners.Count - 1; num >= 0; num--)
		{
			if (m_Listeners.get_Item(num) == listener)
			{
				return;
			}
		}
		m_Listeners.Add(listener);
	}

	public void RemoveListener(IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener listener)
	{
		for (int num = m_Listeners.Count - 1; num >= 0; num--)
		{
			if (m_Listeners.get_Item(num) == listener)
			{
				m_Listeners.RemoveAt(num);
				break;
			}
		}
	}

	private void DispatchChangeEvent()
	{
		m_TempListeners.Clear();
		m_TempListeners.AddRange(m_Listeners);
		for (int i = 0; i < m_TempListeners.Count; i++)
		{
			m_TempListeners.get_Item(i)?.Invoke(Key, VarList.Get() < this);
		}
		m_TempListeners.Clear();
	}
}
