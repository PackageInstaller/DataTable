using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldBindModelContainer : IClass
{
	private Dictionary<int, BaseBindModelHandler> m_HandlerDict = new Dictionary<int, BaseBindModelHandler>();

	private int m_RandomHandlerID;

	private EntityHandle m_EntityHandle;

	private List<int> m_DisappearingHandlerList = new List<int>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		foreach (BaseBindModelHandler value in m_HandlerDict.Values)
		{
			ClassManager.Free(value);
		}
		m_HandlerDict.Clear();
		m_DisappearingHandlerList.Clear();
		m_RandomHandlerID = 0;
		m_EntityHandle = null;
	}

	public void Init(EntityHandle handle)
	{
		m_EntityHandle = handle;
	}

	public int Bind(int weaponID, bool followAnimation = false)
	{
		WeaponBindModelHandler weaponBindModelHandler = ClassManager.Get<WeaponBindModelHandler>();
		weaponBindModelHandler.Init(m_EntityHandle, ++m_RandomHandlerID);
		weaponBindModelHandler.Bind(weaponID, followAnimation);
		m_HandlerDict.set_Item(weaponBindModelHandler.ID, (BaseBindModelHandler)weaponBindModelHandler);
		return weaponBindModelHandler.ID;
	}

	public int Bind(string modelPath, string slotPath, bool followAnimation = false)
	{
		WorldBindModelHandler worldBindModelHandler = ClassManager.Get<WorldBindModelHandler>();
		worldBindModelHandler.Init(m_EntityHandle, ++m_RandomHandlerID);
		worldBindModelHandler.Bind(modelPath, slotPath, followAnimation);
		m_HandlerDict.set_Item(worldBindModelHandler.ID, (BaseBindModelHandler)worldBindModelHandler);
		return worldBindModelHandler.ID;
	}

	public void Unbind(int handlerID, float disappearTime = 0f)
	{
		if (m_HandlerDict.TryGetValue(handlerID, out var value))
		{
			if (disappearTime > 0f)
			{
				value.StartDisappear(disappearTime);
				m_DisappearingHandlerList.Add(handlerID);
			}
			else
			{
				ClassManager.Free(value);
				m_HandlerDict.Remove(handlerID);
			}
		}
	}

	public void Update(float deltaTime)
	{
		for (int num = m_DisappearingHandlerList.Count - 1; num >= 0; num--)
		{
			int key = m_DisappearingHandlerList.get_Item(num);
			if (m_HandlerDict.TryGetValue(key, out var value))
			{
				value.Update(deltaTime);
				if (value.IsDisappearEnd)
				{
					ClassManager.Free(value);
					m_HandlerDict.Remove(key);
					m_DisappearingHandlerList.RemoveAt(num);
				}
			}
		}
	}

	public void SetActive(bool active)
	{
		if (m_HandlerDict.Count == 0)
		{
			return;
		}
		foreach (BaseBindModelHandler value in m_HandlerDict.Values)
		{
			value.SetActive(active);
		}
	}

	public void Pause()
	{
		if (m_HandlerDict.Count == 0)
		{
			return;
		}
		foreach (BaseBindModelHandler value in m_HandlerDict.Values)
		{
			value.Pause();
		}
	}

	public void Resume()
	{
		if (m_HandlerDict.Count == 0)
		{
			return;
		}
		foreach (BaseBindModelHandler value in m_HandlerDict.Values)
		{
			value.Resume();
		}
	}
}
