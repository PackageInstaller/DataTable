using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemBindPoint : MonoBehaviour
{
	private List<IBindObjectHost> m_BindHostList = new List<IBindObjectHost>();

	[SerializeField]
	public string m_BindPointName;

	public void Attach(IBindObjectHost host)
	{
		if (!m_BindHostList.Contains(host) && !host.IsBinding())
		{
			m_BindHostList.Add(host);
			host.Attach(this);
		}
	}

	public void Detach(IBindObjectHost host)
	{
		if (m_BindHostList.Contains(host))
		{
			m_BindHostList.Remove(host);
			host.Detach();
		}
	}

	public void DetachAll()
	{
		for (int num = m_BindHostList.Count - 1; num >= 0; num--)
		{
			m_BindHostList.get_Item(num).Detach();
		}
		m_BindHostList.Clear();
	}

	public void OnDestroy()
	{
		DetachAll();
	}
}
