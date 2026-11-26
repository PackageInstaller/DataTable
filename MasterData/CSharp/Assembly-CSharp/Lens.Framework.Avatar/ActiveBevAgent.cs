using System.Collections.Generic;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Framework.Avatar;

public class ActiveBevAgent : IBevAgent, IAvatarAgent, IClass
{
	private HashSet<GameObject> m_goSet = new HashSet<GameObject>();

	public IAvatar avatar { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
	}

	public void OnReset()
	{
		avatar = null;
		CleanAll();
	}

	public void ApplyActive(GameObject go, bool active, ERenderLayer layer = ERenderLayer.Default)
	{
		m_goSet.Add(go);
		go.AZSetActive(active, layer, layer.GetPriority());
	}

	public void ApplyActive(Component c, bool active, ERenderLayer layer)
	{
		ApplyActive(c.gameObject, active, layer);
	}

	public void CleanAll()
	{
		foreach (GameObject item in m_goSet)
		{
			item.AZCancelAllActive();
		}
	}
}
