using System.Collections.Generic;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Framework.Avatar;

public class EnableBevAgent : IBevAgent, IAvatarAgent, IClass
{
	private HashSet<Behaviour> m_enabledMap = new HashSet<Behaviour>();

	public IAvatar avatar { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
	}

	public void ApplyEnabled(Behaviour b, bool enabled, ERenderLayer layer = ERenderLayer.Default)
	{
		m_enabledMap.Add(b);
		b.AZSetEnable(enabled, layer, layer.GetPriority());
	}

	public void CleanAllSetter()
	{
		foreach (Behaviour item in m_enabledMap)
		{
			item.AZCancelAll(EBehaviourId.Enable);
		}
		m_enabledMap.Clear();
	}

	public void OnReset()
	{
		avatar = null;
		CleanAllSetter();
	}
}
