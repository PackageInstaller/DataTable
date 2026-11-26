using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class AvatarModelRegistry
{
	private readonly List<IAvatarModel> m_orderedList = new List<IAvatarModel>();

	public BiologyAvatar avatar { get; private set; }

	public AvatarSerializeData data => avatar.data;

	public GameObject target => avatar.gameObject;

	public event AvatarUpdate OnUpdate;

	public event AvatarUpdate OnLateUpdate;

	public void RegisterOnUpdate(AvatarUpdate onUpdate)
	{
		OnUpdate += onUpdate;
	}

	public void UnregisterOnUpdate(AvatarUpdate onUpdate)
	{
		OnUpdate -= onUpdate;
	}

	public AvatarModelRegistry(BiologyAvatar avatar)
	{
		this.avatar = avatar;
	}

	public T Register<T>(bool isInit = false) where T : IAvatarModel, new()
	{
		T val = new T();
		InsertByOrder(val);
		val.registry = this;
		if (isInit)
		{
			val.Initialize(avatar.isActiveAndEnabled);
		}
		return val;
	}

	public bool UnRegister<T>() where T : IAvatarModel, new()
	{
		for (int num = m_orderedList.Count - 1; num >= 0; num--)
		{
			if (m_orderedList.get_Item(num) is T val)
			{
				val.Destroy();
				m_orderedList.RemoveAt(num);
				return true;
			}
		}
		return false;
	}

	public T GetModel<T>() where T : class, IAvatarModel
	{
		foreach (IAvatarModel ordered in m_orderedList)
		{
			if (ordered is T result)
			{
				return result;
			}
		}
		return null;
	}

	private void InsertByOrder(IAvatarModel system)
	{
		int index = m_orderedList.Count;
		for (int i = 0; i < m_orderedList.Count; i++)
		{
			if (system.order < m_orderedList.get_Item(i).order)
			{
				index = i;
				break;
			}
		}
		m_orderedList.Insert(index, system);
	}

	public void InitializeAll()
	{
		bool isActiveAndEnabled = avatar.isActiveAndEnabled;
		foreach (IAvatarModel ordered in m_orderedList)
		{
			ordered.Initialize(isActiveAndEnabled);
		}
	}

	public void EnableAll()
	{
		foreach (IAvatarModel ordered in m_orderedList)
		{
			ordered.Enable();
		}
	}

	public void DisableAll()
	{
		foreach (IAvatarModel ordered in m_orderedList)
		{
			ordered.Disable();
		}
	}

	public void UpdateAll()
	{
		OnUpdate?.Invoke();
	}

	public void LateUpdateAll()
	{
		OnLateUpdate?.Invoke();
	}

	public void SendMessage(EAvatarEvent eventType, AvatarMessage message = null)
	{
		foreach (IAvatarModel ordered in m_orderedList)
		{
			ordered.ResponseMessage(eventType, message);
		}
	}

	public void OnDestroy()
	{
		for (int num = m_orderedList.Count - 1; num >= 0; num--)
		{
			m_orderedList.get_Item(num).Destroy();
		}
	}
}
